# Commands to Run

**Note**: The sandbox VM was unavailable during this session. The following commands must be run manually to complete validation.

## 1. Branch Creation

```bash
cd C:\Users\renault\Documents\AI\WILLAPP
git checkout recovery/gate-5b1a-demo-readiness
git checkout -b recovery/gate-5b1a1-customer-submit-repair
```

## 2. Build Verification

```bash
cd Will-Server-master
dotnet build WillApp.Server/WillApp.Server.csproj

cd ../willapp-client-master
dotnet build WillApp.Client/WillApp.Client.csproj /p:DefineConstants=RECOVERY_LOCAL
```

## 3. Test Execution

```bash
cd Will-Server-master
dotnet test WillApp.Server.RecoveryTests --filter "FullyQualifiedName~RecoveryGate5B1A1"
dotnet test WillApp.Server.RecoveryTests
```

## 4. Docker Rebuild

```bash
cd C:\Users\renault\Documents\AI\WILLAPP
docker compose -f docker-compose.recovery.yml --env-file .env.recovery.local build api frontend
docker compose -f docker-compose.recovery.yml --env-file .env.recovery.local up -d
```

## 5. Health Checks

```bash
docker compose -f docker-compose.recovery.yml ps
curl -fsS http://localhost:5081/readyz
```

## 6. Smoke Test

After Docker containers are healthy, submit a customer via the form at `http://localhost:5080/customer/add`.

## 7. Commit

```bash
git add -A
git commit -m "fix: repair local wills customer creation"
```
