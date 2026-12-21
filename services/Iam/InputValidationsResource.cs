// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using AccelByte.SDK;
using IamModels = AccelByte.SDK.Services.Iam.Models;

namespace AccelByte.SDK.Services.Iam
{




    // InputValidationsListByNamespaceRequest — Public Get Input Validations
    // GET /iam/v3/public/namespaces/{namespace}/inputValidations
    public class InputValidationsListByNamespaceRequest
    {
        // Optional
        public string Namespace { get; set; }
        public bool? DefaultOnEmpty { get; set; }
        public string LanguageCode { get; set; }

        public InputValidationsListByNamespaceRequest()
        {
        }
    }

    // InputValidationsGetByFieldRequest — Public Get Input Validation by field
    // GET /iam/v3/public/namespaces/{namespace}/inputValidations/{field}
    public class InputValidationsGetByFieldRequest
    {
        // Required
        public string Field { get; }

        // Optional
        public string Namespace { get; set; }

        public InputValidationsGetByFieldRequest(string field)
        {
            Field = field;
        }
    }


    // InputValidationsResource — public-scoped input-validations operations.
    public class InputValidationsResource
    {
        private readonly IAccelByteInstance _sdk;

        public InputValidationsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Public Get Input Validations</summary>
        /// <remarks>
        /// <para>Supported namespace:</para>
        /// <para>- publisher namespace</para>
        /// <para>- studio namespace</para>
        /// <para>Returns the list of input validation configuration.</para>
        /// <para>&amp;lt;code&amp;gt;regex&amp;lt;/code&amp;gt; parameter will be returned if &amp;lt;code&amp;gt;isCustomRegex&amp;lt;/code&amp;gt; is true. Otherwise, it will be empty.</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// <item><description>defaultOnEmpty: default true, will return default language if languageCode is empty or language not available</description></item>
        /// <item><description>languageCode: Language Code for description</description></item>
        /// </list>
        /// </remarks>
        // ListByNamespace — Public Get Input Validations
        // GET /iam/v3/public/namespaces/{namespace}/inputValidations
        public async Task<IamModels.ModelInputValidationsPublicResponse> ListByNamespaceAsync(
            InputValidationsListByNamespaceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/inputValidations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithQueryParamOptional("defaultOnEmpty", req.DefaultOnEmpty?.ToString().ToLower())
                .WithQueryParamOptional("languageCode", req.LanguageCode)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelInputValidationsPublicResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Public Get Input Validation by field</summary>
        /// <remarks>
        /// <para>Returns input validation configuration by field.</para>
        /// <para>Supported namespace:</para>
        /// <para>- publisher namespace</para>
        /// <para>- studio namespace</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>field: Name of the input validation field to get: email, username, displayName, password or avatar</description></item>
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// </list>
        /// </remarks>
        // GetByField — Public Get Input Validation by field
        // GET /iam/v3/public/namespaces/{namespace}/inputValidations/{field}
        public async Task<IamModels.ModelInputValidationConfigVersion> GetByFieldAsync(
            InputValidationsGetByFieldRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/public/namespaces/{namespace}/inputValidations/{field}")
                .WithPathParam("field", req.Field)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelInputValidationConfigVersion>(
    Encoding.UTF8.GetString(resp.Body));
        }

    }

    // AdminInputValidationsListByNamespaceRequest — Admin Get Input Validations
    // GET /iam/v3/admin/namespaces/{namespace}/inputValidations
    public class AdminInputValidationsListByNamespaceRequest
    {
        // Optional
        public string Namespace { get; set; }

        public AdminInputValidationsListByNamespaceRequest()
        {
        }
    }

    // AdminInputValidationsUpdateByNamespaceRequest — Admin Update Input Validations
    // PUT /iam/v3/admin/namespaces/{namespace}/inputValidations
    public class AdminInputValidationsUpdateByNamespaceRequest
    {
        // Required
        public List<IamModels.ModelInputValidationUpdatePayload> Body { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInputValidationsUpdateByNamespaceRequest(List<IamModels.ModelInputValidationUpdatePayload> body)
        {
            Body = body;
        }
    }

    // AdminInputValidationsResetByNamespaceRequest — Admin Reset Input Validations
    // DELETE /iam/v3/admin/namespaces/{namespace}/inputValidations/{field}
    public class AdminInputValidationsResetByNamespaceRequest
    {
        // Required
        public string Field { get; }

        // Optional
        public string Namespace { get; set; }

        public AdminInputValidationsResetByNamespaceRequest(string field)
        {
            Field = field;
        }
    }


    // AdminInputValidationsResource — admin-scoped input-validations operations.
    public class AdminInputValidationsResource
    {
        private readonly IAccelByteInstance _sdk;

        public AdminInputValidationsResource(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        /// <summary>Admin Get Input Validations</summary>
        /// <remarks>
        /// <para>Returns the list of input validation configuration.</para>
        /// <para>Supported namespace:</para>
        /// <para>- publisher namespace</para>
        /// <para>- studio namespace</para>
        /// <para>&amp;lt;code&amp;gt;regex&amp;lt;/code&amp;gt; parameter will be returned if &amp;lt;code&amp;gt;isCustomRegex&amp;lt;/code&amp;gt; is true. Otherwise, it will be empty.</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INPUTVALIDATION [READ]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// </list>
        /// </remarks>
        // ListByNamespace — Admin Get Input Validations
        // GET /iam/v3/admin/namespaces/{namespace}/inputValidations
        public async Task<IamModels.ModelInputValidationsResponse> ListByNamespaceAsync(
            AdminInputValidationsListByNamespaceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Get(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/inputValidations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            return JsonConvert.DeserializeObject<IamModels.ModelInputValidationsResponse>(
    Encoding.UTF8.GetString(resp.Body));
        }

        /// <summary>Admin Update Input Validations</summary>
        /// <remarks>
        /// <para>Updates input validation configuration.</para>
        /// <para>Supported namespace:</para>
        /// <para>- publisher namespace</para>
        /// <para>- studio namespace</para>
        /// <para>Supported &amp;lt;code&amp;gt;field&amp;lt;/code&amp;gt;:</para>
        /// <para>- displayName</para>
        /// <para>- password</para>
        /// <para>- username</para>
        /// <para>- email</para>
        /// <para>- avatar</para>
        /// <para>If &amp;lt;code&amp;gt;isCustomRegex&amp;lt;/code&amp;gt; is set to true, &amp;lt;code&amp;gt;regex&amp;lt;/code&amp;gt; parameter will be used as input validation and the other parameters will be ignored. Otherwise, &amp;lt;code&amp;gt;regex&amp;lt;/code&amp;gt; parameter will be ignored and regex for input validation will be generated based on the combination of the other parameters. </para>
        /// <para>If &amp;lt;code&amp;gt;allowUnicode&amp;lt;/code&amp;gt; is set to true, unicode regex pattern will be use as the input validation and the other parameters will be ignored.</para>
        /// <para>Supported &amp;lt;code&amp;gt;letterCase&amp;lt;/code&amp;gt;:</para>
        /// <para>- lowercase</para>
        /// <para>- uppercase</para>
        /// <para>- mixed: uppercase and lowercase</para>
        /// <para>- any: uppercase and/or lowercase</para>
        /// <para>To allow flexible non-word special characters, use &amp;lt;code&amp;gt;allowAllSpecialCharacters&amp;lt;/code&amp;gt;.</para>
        /// <para>If &amp;lt;code&amp;gt;allowAllSpecialCharacters&amp;lt;/code&amp;gt; is set to true, &amp;lt;code&amp;gt;specialCharacters&amp;lt;/code&amp;gt; will be forced to empty.</para>
        /// <para>Supported &amp;lt;code&amp;gt;specialCharacterLocation&amp;lt;/code&amp;gt;:</para>
        /// <para>- anywhere</para>
        /// <para>- middle</para>
        /// <para>If &amp;lt;code&amp;gt;specialCharacters&amp;lt;/code&amp;gt; is empty, &amp;lt;code&amp;gt;specialCharacterLocation&amp;lt;/code&amp;gt; and &amp;lt;code&amp;gt;maxRepeatingSpecialCharacter&amp;lt;/code&amp;gt; will be ignored.</para>
        /// <para>&amp;lt;code&amp;gt;minCharType&amp;lt;/code&amp;gt; is used to identify how many required criteria in the regex. The supported criteria are number, letter, special character, and letter case. If set to 0 or 1, all criteria are optional. It can be set as much as the number of criteria enabled.</para>
        /// <para>If &amp;lt;code&amp;gt;blockedWord&amp;lt;/code&amp;gt; is set by an admin, any user input containing a blocked word will be rejected during account creation, upgrade, or update.</para>
        /// <para>If &amp;lt;code&amp;gt;avatarConfig&amp;lt;/code&amp;gt; is set, will use this config and skip all the other validation conditions.</para>
        /// <para>These are the boundary values for string length:</para>
        /// <para>minLength: 1,</para>
        /// <para>maxLength: 256</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INPUTVALIDATION [UPDATE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// </list>
        /// </remarks>
        // UpdateByNamespace — Admin Update Input Validations
        // PUT /iam/v3/admin/namespaces/{namespace}/inputValidations
        public async Task UpdateByNamespaceAsync(
            AdminInputValidationsUpdateByNamespaceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Put(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/inputValidations")
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .WithJSONBody(req.Body)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

        /// <summary>Admin Reset Input Validations</summary>
        /// <remarks>
        /// <para>Resets input validation to the default input validation configurations.</para>
        /// <para>Supported namespace:</para>
        /// <para>- publisher namespace</para>
        /// <para>- studio namespace</para>
        /// <para>Required permission: ADMIN:NAMESPACE:{namespace}:INPUTVALIDATION [DELETE]</para>
        /// <para>Request fields:</para>
        /// <list type="bullet">
        /// <item><description>field: Name of the input validation field to reset: email, username, displayName, password, avatar</description></item>
        /// <item><description>namespace: Accepts alphanumeric, with hyphens allowed between segments</description></item>
        /// </list>
        /// </remarks>
        // ResetByNamespace — Admin Reset Input Validations
        // DELETE /iam/v3/admin/namespaces/{namespace}/inputValidations/{field}
        public async Task ResetByNamespaceAsync(
            AdminInputValidationsResetByNamespaceRequest req,
            CancellationToken ct = default)
        {
            var resp = await _sdk.Raw()
                .Delete(_sdk.Config.BaseURL() + "/iam/v3/admin/namespaces/{namespace}/inputValidations/{field}")
                .WithPathParam("field", req.Field)
                .WithPathParam("namespace", req.Namespace ?? _sdk.Config.Namespace())
                .WithBearerToken(ct)
                .Accepts("application/json")
                .ExecuteAsync(ct);

            if (resp.StatusCode >= 400)
            {
                throw new AccelByteServiceException(resp);
            }

            
        }

    }
}