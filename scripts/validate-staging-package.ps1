param(
    [switch]$SkipDocker
)

$ErrorActionPreference = "Stop"
$root = Resolve-Path (Join-Path $PSScriptRoot "..")
$compose = Join-Path $root "docker-compose.staging.yml"
$template = Join-Path $root ".env.staging.example"
$tempEnv = Join-Path ([System.IO.Path]::GetTempPath()) ("willapp-staging-validation-" + [guid]::NewGuid().ToString("N") + ".env")

try {
    $requiredFiles = @(
        $compose,
        $template,
        (Join-Path $root "RECOVERY_GATE5A\staging\nginx.conf"),
        (Join-Path $root "RECOVERY_GATE5A\staging\keycloak-realm.template.json")
    )
    foreach ($file in $requiredFiles) {
        if (-not (Test-Path -LiteralPath $file -PathType Leaf)) {
            throw "Missing required staging package file: $file"
        }
    }

    $templateText = Get-Content -LiteralPath $template -Raw
    if ($templateText -match "recovery-admin-password|recovery_password|AWSAccessKey|AWSSecretKey") {
        throw "Environment template contains a prohibited recovery or AWS credential value."
    }

    $syntheticEnv = @(
        "STAGING_DOMAIN=wills-staging.invalid",
        "STAGING_AUTH_DOMAIN=auth-wills-staging.invalid",
        "STAGING_ADMIN_CIDR=10.0.0.0/8",
        "STAGING_TLS_DIR=$([System.IO.Path]::GetTempPath().TrimEnd('\'))",
        "STAGING_HTTP_BIND=127.0.0.1:18080",
        "STAGING_HTTPS_BIND=127.0.0.1:18443",
        "WILLAPP_APP_DB_NAME=willapp_staging_validation",
        "WILLAPP_APP_DB_USER=willapp_staging_validation",
        "WILLAPP_APP_DB_PASSWORD=synthetic-validation-password",
        "WILLAPP_KEYCLOAK_DB_NAME=keycloak_staging_validation",
        "WILLAPP_KEYCLOAK_DB_USER=keycloak_staging_validation",
        "WILLAPP_KEYCLOAK_DB_PASSWORD=synthetic-validation-password",
        "WILLAPP_KEYCLOAK_ADMIN_USER=synthetic-admin",
        "WILLAPP_KEYCLOAK_ADMIN_PASSWORD=synthetic-validation-password",
        "WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID=00000000-0000-0000-0000-000000000001",
        "WILLAPP_CORS_ALLOWED_ORIGINS=https://wills-staging.invalid",
        "WILLAPP_KEYCLOAK_PUBLIC_AUTHORITY=https://auth-wills-staging.invalid/realms/wills-staging",
        "WILLAPP_KEYCLOAK_INTERNAL_AUTHORITY=http://keycloak:8080/realms/wills-staging",
        "WILLAPP_KEYCLOAK_METADATA_ADDRESS=http://keycloak:8080/realms/wills-staging/.well-known/openid-configuration",
        "WILLAPP_OIDC_CLIENT_ID=wills-web-staging",
        "WILLAPP_MAIL_FROM=wills-staging@staging.invalid",
        "ASPNETCORE_ENVIRONMENT=Recovery"
    )
    Set-Content -LiteralPath $tempEnv -Value $syntheticEnv -Encoding ascii

    if (-not $SkipDocker) {
        & docker compose --env-file $tempEnv -f $compose config --quiet
        if ($LASTEXITCODE -ne 0) { throw "Staging Compose render failed." }
    }

    $forbidden = @("amazonaws.com", "identity-manager", "ses.amazonaws.com")
    foreach ($needle in $forbidden) {
        if (rg --fixed-strings --quiet $needle (Join-Path $root "RECOVERY_GATE5A") $compose $template) {
            throw "Forbidden external integration reference found: $needle"
        }
    }

    Write-Host "PASS: staging package files, secret-free template, external isolation, and Compose rendering validated."
}
finally {
    Remove-Item -LiteralPath $tempEnv -Force -ErrorAction SilentlyContinue
}
