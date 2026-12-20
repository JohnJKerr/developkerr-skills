# Hosting the MCP server

The server runs on Coolify at `https://mcp.developkerr.com/mcp`. It is public, stores nothing and needs no database, secrets or environment variables.

## Coolify application

| Setting | Value |
| --- | --- |
| Repository and branch | `JohnJKerr/developkerr-skills`, `main` |
| Build pack | Dockerfile |
| Base directory | `/` (the image needs the skill folders as well as `src`) |
| Dockerfile location | `/Dockerfile` |
| Exposed port | `8080` |
| Domain | `https://mcp.developkerr.com` |
| Persistent storage | None |
| Auto deploy | Off, so that deployments wait for the GitHub workflow |
| HTTP health check | Off; `/mcp` only answers MCP requests |

Point a DNS record for `mcp.developkerr.com` at the Coolify server.

## Deployments

Every push to `main` runs `.github/workflows/test-and-deploy.yml`. It runs the tests, checks that the built image serves every skill, then calls the Coolify deploy webhook. Skills are part of the image, so a merged skill edit reaches clients once that deployment finishes.

The workflow needs two GitHub Actions secrets:

- `COOLIFY_WEBHOOK`: the application's deploy webhook URL.
- `COOLIFY_TOKEN`: a Coolify API token with deploy permission.
