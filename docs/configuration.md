# Configuration

`base_url` and `service_urls` must be `https` (`wss` for WebSocket). A plain `http`/`ws` URL is a `ConfigException` on any host, `localhost` included. The one plain-`ws` URL is the AMS watchdog target (default `ws://localhost:5555/watchdog`, `AMS_WATCHDOG_URL`, `WithUrl`).
