#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
CLIENT_ROOT="$ROOT/willapp-client-master"
CLIENT_PROJECT="$CLIENT_ROOT/WillApp.Client"
SERVER_ROOT="$ROOT/Will-Server-master"

export DOTNET_CLI_HOME="$ROOT/.dotnet-home"
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
export DOTNET_CLI_TELEMETRY_OPTOUT=1

run_logged() {
  local name="$1"
  local cwd="$2"
  shift 2
  echo
  echo "==> $name"
  echo "Working directory: $cwd"
  echo "Command: $*"
  (cd "$cwd" && "$@")
}

dotnet_version_for() {
  local cwd="$1"
  (cd "$cwd" && dotnet --version)
}

echo "Elevate Wills Gate 1 recovery build"
echo "Repository root: $ROOT"

CLIENT_SDK="$(dotnet_version_for "$CLIENT_ROOT")"
SERVER_SDK="$(dotnet_version_for "$SERVER_ROOT")"
echo "Client selected .NET SDK: $CLIENT_SDK"
echo "Server selected .NET SDK: $SERVER_SDK"

[[ "$CLIENT_SDK" == 8.* ]] || { echo "Client SDK must be 8.x"; exit 1; }
[[ "$SERVER_SDK" == 8.* ]] || { echo "Server SDK must be 8.x"; exit 1; }

echo "Node version: $(node --version)"
echo "npm version: $(npm --version)"

run_logged "Restore client" "$CLIENT_ROOT" dotnet restore ./WillApp.Client.sln --locked-mode
run_logged "Restore server" "$SERVER_ROOT" dotnet restore ./WillApp.Server.sln --locked-mode
run_logged "npm ci frontend" "$CLIENT_PROJECT" npm ci --cache ./.npm-cache
run_logged "Build frontend CSS release" "$CLIENT_PROJECT" npm run buildcss:release
run_logged "Build client Release" "$CLIENT_ROOT" dotnet build ./WillApp.Client.sln -c Release --no-restore
run_logged "Build server Release" "$SERVER_ROOT" dotnet build ./WillApp.Server.sln -c Release --no-restore

CLIENT_TEST_COUNT="$(find "$CLIENT_ROOT" -name '*.csproj' | grep -Eiq '(test|tests)' && find "$CLIENT_ROOT" -name '*.csproj' | grep -Ei '(test|tests)' | wc -l || true)"
SERVER_TEST_COUNT="$(find "$SERVER_ROOT" -name '*.csproj' | grep -Eiq '(test|tests)' && find "$SERVER_ROOT" -name '*.csproj' | grep -Ei '(test|tests)' | wc -l || true)"
echo
echo "Test project discovery:"
echo "Client test projects: ${CLIENT_TEST_COUNT:-0}"
echo "Server test projects: ${SERVER_TEST_COUNT:-0}"

run_logged "Test client solution" "$CLIENT_ROOT" dotnet test ./WillApp.Client.sln --no-restore
run_logged "Test server solution" "$SERVER_ROOT" dotnet test ./WillApp.Server.sln --no-restore

echo
echo "==> Vulnerability reports (non-mutating)"
(cd "$CLIENT_ROOT" && dotnet list ./WillApp.Client.sln package --vulnerable --include-transitive || true)
(cd "$SERVER_ROOT" && dotnet list ./WillApp.Server.sln package --vulnerable --include-transitive || true)
(cd "$CLIENT_PROJECT" && npm audit --audit-level=low || true)

echo
echo "SUCCESS: Gate 1 recovery build completed with .NET SDK 8.x."
