# Commands Run

Representative commands run during Gate 2.5:

```powershell
git status --short --branch
git rev-parse recovery/gate-2-local-infrastructure
git switch -c recovery/gate-2-5-legacy-assets recovery/gate-2-local-infrastructure
docker version --format '{{json .}}'
docker compose version --short
Get-PSDrive -Name C
Get-FileHash -Algorithm SHA256 "C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\keycloak\elevate-protector-realm-export.json"
docker pull juanpaulvdmerwe/elevate-protector-web:prod
docker pull juanpaulvdmerwe/elevate-protector-coreapi:prod
docker pull juanpaulvdmerwe/identity-manager:prod
docker save -o "C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\docker\elevate-protector-web-prod.tar" juanpaulvdmerwe/elevate-protector-web:prod
docker save -o "C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\docker\elevate-protector-coreapi-prod.tar" juanpaulvdmerwe/elevate-protector-coreapi:prod
docker save -o "C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\docker\identity-manager-prod.tar" juanpaulvdmerwe/identity-manager:prod
docker image inspect juanpaulvdmerwe/elevate-protector-web:prod juanpaulvdmerwe/elevate-protector-coreapi:prod juanpaulvdmerwe/identity-manager:prod
docker images --digests --no-trunc juanpaulvdmerwe/elevate-protector-web
docker images --digests --no-trunc juanpaulvdmerwe/elevate-protector-coreapi
docker images --digests --no-trunc juanpaulvdmerwe/identity-manager
docker create --name gate25_web_static juanpaulvdmerwe/elevate-protector-web:prod
docker create --name gate25_api_static juanpaulvdmerwe/elevate-protector-coreapi:prod
docker create --name gate25_identity_static juanpaulvdmerwe/identity-manager:prod
docker cp gate25_web_static:/usr/share/nginx/html/. "C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\metadata\image-files\web-html"
docker cp gate25_api_static:/app/. "C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\metadata\image-files\coreapi-app"
docker cp gate25_identity_static:/usr/share/nginx/html/. "C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\metadata\image-files\identity-html"
docker rm gate25_web_static
docker rm gate25_api_static
docker rm gate25_identity_static
rg -n -i "https?://|keycloak|identity-manager|identity|realm|api" "C:\Users\renault\Documents\AI\WILLAPP-RECOVERY-ASSETS\metadata\image-files"
```

Commands intentionally not run:

```powershell
docker run juanpaulvdmerwe/identity-manager:prod
docker push
docker tag
psql
pg_dump
pg_restore
dotnet ef database update
```

`psql`, `pg_dump`, and `pg_restore` were not available in PATH during this session, and the historical password must remain outside prompts, command arguments, Git, and reports.
