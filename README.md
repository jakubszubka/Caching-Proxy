# Caching Proxy (ASP.NET Core)

A simple caching HTTP proxy built with ASP.NET Core. It forwards requests to an origin server, caches responses in memory, and serves cached responses on repeat requests.

This project is based on the roadmap challenge: https://roadmap.sh/projects/caching-server

## Features

- In-memory response caching
- Cache hit/miss tracking via `X-Cache` header
- Proxies HTTP requests to a configurable origin server
- Preserves response body and `Content-Type`
- Simple cache clearing via CLI command

## Usage

### Start the proxy

./publish/'caching proxy'.exe --port <port> --origin <url>

Example:

./publish/'caching proxy'.exe --port 3000 --origin https://dummyjson.com

### Clear cache

./publish/'caching proxy'.exe --clear-cache

This command sends a request to the running proxy instance and clears its in-memory cache.

Note: The server must be running on localhost:3000 for this command to work in the current implementation.

## How it works

Incoming requests are received by the proxy server. On cache miss, the request is forwarded to the origin server and the response is stored in memory. On cache hit, the cached response is returned immediately.

Responses include an X-Cache header with either MISS or HIT.

Cache key format:

GET:/path?query

## Cache clearing

The proxy exposes an internal endpoint:

GET /clear-cache

The CLI command caching-proxy --clear-cache internally sends an HTTP request to this endpoint.

## Build & Run

### Run in development

dotnet run -- --port 3000 --origin https://dummyjson.com

### Publish

dotnet publish -c Release -o ./publish

Run the executable:

./publish/caching-proxy.exe --port 3000 --origin https://dummyjson.com

## Notes

- Cache is stored in memory and resets when the process stops
- This is a learning project, not production-ready
- Each cache entry is based on path + query string
- No persistence layer is used

## Project structure

Program.cs        - entry point, routing, CLI handling
CachingProxy.cs   - caching + proxy logic

## License

MIT
