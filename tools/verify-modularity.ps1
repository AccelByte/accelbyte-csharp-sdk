<#
.SYNOPSIS
    Proves that Core and each service ship individually.

.DESCRIPTION
    1. Builds the whole solution (both target frameworks).
    2. Static checks: Core csproj has no ProjectReference and src/ has no service code;
       every service csproj references only AccelByte.SDK.Core.
    3. Builds Core alone, then one small and one large service alone.
    4. Packs Core + the two services into a temp local NuGet feed (isolated package cache).
    5. Consumer A references Core + Iam packages only: must compile and run.
    6. Consumer B references the same packages but uses a Platform type: must FAIL to compile.
    7. Builds and runs the unit tests.

.EXAMPLE
    .\tools\verify-modularity.ps1 -Small iam -Large platform
#>
param(
    [string]$Small = "iam",
    [string]$Large = "platform",
    [string]$Config = "Debug",
    [string]$Work = (Join-Path ([IO.Path]::GetTempPath()) "ab-cs-modularity")
)

$ErrorActionPreference = "Stop"
$root = (Resolve-Path "$PSScriptRoot\..").Path
$core = "$root\src\AccelByte.SDK.Core.csproj"
$failures = New-Object System.Collections.Generic.List[string]

function Pascal($s) { $s.Substring(0, 1).ToUpper() + $s.Substring(1) }
function Step($m) { Write-Host "`n== $m" -ForegroundColor Cyan }
function Ok($m) { Write-Host "   ok: $m" -ForegroundColor Green }
function Fail($m) { Write-Host "   FAIL: $m" -ForegroundColor Red; $script:failures.Add($m) }
function Invoke-Dotnet { & dotnet @args; if ($LASTEXITCODE -ne 0) { throw "dotnet $($args -join ' ') failed ($LASTEXITCODE)" } }

if (Test-Path $Work) { Remove-Item $Work -Recurse -Force }
New-Item -ItemType Directory $Work | Out-Null
$feed = "$Work\feed"; New-Item -ItemType Directory $feed | Out-Null
$env:NUGET_PACKAGES = "$Work\pkgcache"   # never reuse a cached copy of these packages

Step "1. build solution (netstandard2.1 + net8.0)"
Invoke-Dotnet build "$root\AccelByte.SDK.sln" -c $Config -v q -nologo
Ok "solution builds"

Step "2. static dependency checks"
[xml]$coreXml = Get-Content $core
if (@($coreXml.Project.ItemGroup.ProjectReference).Count -gt 0 -and $coreXml.Project.ItemGroup.ProjectReference) { Fail "Core has a ProjectReference" } else { Ok "Core has no ProjectReference" }
$svcLeak = Get-ChildItem "$root\src" -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch '\\(obj|bin)\\' } |
    Select-String -Pattern '^\s*namespace\s+AccelByte\.SDK\.Services' | Select-Object -First 1
if ($svcLeak) { Fail "Core declares a service namespace: $($svcLeak.Path)" } else { Ok "src/ declares no AccelByte.SDK.Services namespace" }

$svcProjects = Get-ChildItem "$root\services" -Recurse -Filter *.csproj
foreach ($p in $svcProjects) {
    [xml]$x = Get-Content $p.FullName
    $refs = @($x.Project.ItemGroup.ProjectReference | Where-Object { $_ } | ForEach-Object { $_.Include })
    $bad = @($refs | Where-Object { $_ -notmatch 'AccelByte\.SDK\.Core\.csproj$' })
    if ($bad.Count -gt 0 -or $refs.Count -ne 1) { Fail "$($p.Name) references: $($refs -join ', ')" }
}
if ($failures.Count -eq 0) { Ok "$($svcProjects.Count) service projects reference only Core" }

# Umbrella must reference Core + Wrappers + every service, each path must exist (a missing path is only a build warning).
[xml]$umbXml = Get-Content "$root\src-umbrella\AccelByte.SDK.csproj"
$umbRefs = @($umbXml.Project.ItemGroup.ProjectReference | Where-Object { $_ } | ForEach-Object { $_.Include })
$umbMissing = @($umbRefs | Where-Object { -not (Test-Path (Join-Path "$root\src-umbrella" $_.Replace('\', '/'))) })
if ($umbMissing.Count -gt 0) { Fail "umbrella references missing projects: $($umbMissing -join ', ')" }
elseif ($umbRefs.Count -ne $svcProjects.Count + 2) { Fail "umbrella has $($umbRefs.Count) references, expected $($svcProjects.Count + 2)" }
else { Ok "umbrella references Core, Wrappers and all $($svcProjects.Count) services" }

Step "3. build Core alone, then $Small and $Large alone"
Invoke-Dotnet build $core -c $Config -v q -nologo
Ok "Core builds alone"
foreach ($s in @($Small, $Large)) {
    Invoke-Dotnet build "$root\services\$s\AccelByte.SDK.$(Pascal $s).csproj" -c $Config -v q -nologo
    Ok "$s builds with Core only"
}

Step "4. pack Core, $Small, $Large into a local feed"
$ver = "0.0.0-verify"
foreach ($proj in @($core, "$root\services\$Small\AccelByte.SDK.$(Pascal $Small).csproj", "$root\services\$Large\AccelByte.SDK.$(Pascal $Large).csproj")) {
    Invoke-Dotnet pack $proj -c $Config -o $feed -p:Version=$ver -v q -nologo
}
$nupkgs = Get-ChildItem $feed -Filter *.nupkg | ForEach-Object Name
Ok ("packages: " + ($nupkgs -join ", "))

function New-Consumer($name, $packages, $code) {
    $dir = "$Work\$name"; New-Item -ItemType Directory $dir | Out-Null
    $refs = ($packages | ForEach-Object { "<PackageReference Include=`"$_`" Version=`"$ver`" />" }) -join "`n    "
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><Nullable>enable</Nullable></PropertyGroup>
  <ItemGroup>
    $refs
  </ItemGroup>
</Project>
"@ | Set-Content "$dir\$name.csproj"
    @"
<configuration><packageSources><clear />
  <add key="local" value="$feed" />
  <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
</packageSources></configuration>
"@ | Set-Content "$dir\nuget.config"
    $code | Set-Content "$dir\Program.cs"
    return $dir
}

Step "5. consumer A: Core + $Small packages only (must compile and run)"
$pascalSmall = Pascal $Small
$a = New-Consumer "ConsumerA" @("AccelByte.SDK.Core", "AccelByte.SDK.$pascalSmall") @"
using System;
var core = typeof(AccelByte.SDK.AccelByteInstance).Assembly.GetName().Name;
var svc = typeof(AccelByte.SDK.Services.Iam.UsersResource).Assembly.GetName().Name;
Console.WriteLine(core + " + " + svc);
"@
Invoke-Dotnet run --project "$a\ConsumerA.csproj" -c $Config -v q -nologo
Ok "consumer A compiled and ran"

Step "6. consumer B: same packages, uses $Large type (must fail to compile)"
$b = New-Consumer "ConsumerB" @("AccelByte.SDK.Core", "AccelByte.SDK.$pascalSmall") @"
Console.WriteLine(typeof(AccelByte.SDK.Services.Platform.StoresResource).Name);
"@
$out = & dotnet build "$b\ConsumerB.csproj" -c $Config -nologo 2>&1 | Out-String
if ($LASTEXITCODE -ne 0 -and $out -match 'CS0234|CS0246') { Ok "consumer B failed as expected (CS0234/CS0246: service not referenced)" }
else { Fail "consumer B should not compile without the Platform package" }

Step "7. unit tests"
Invoke-Dotnet test "$root\tests\AccelByte.SDK.Tests.csproj" -c $Config -nologo -v q
Ok "unit tests pass"

Write-Host ""
if ($failures.Count -gt 0) { Write-Host "FAILED:" -ForegroundColor Red; $failures | ForEach-Object { Write-Host " - $_" }; exit 1 }
Write-Host "Modularity verified." -ForegroundColor Green
