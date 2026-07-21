# Integration Tests

## File

`WillApp.Server.RecoveryTests/RecoveryGate5B1A1Tests.cs`

## Test Coverage

| Test | Asserts |
|------|---------|
| `FlowTypeSeedIsIdempotentAndPrecedesCustomerCreation` | Bootstrap checks for FlowType ID 1, seeds if absent, saves changes |
| `CustomerCommandTransactionRollsBackOnFailure` | Command uses BeginTransaction, Commit, Rollback, catches exceptions, logs errors |
| `CustomerControllerValidatesAllLookupIdsBeforePersistence` | Controller checks Country, MaritalStatus, Wishes, and RelationType; returns BadRequest |
| `CustomerControllerReturnsRequestIdOnServerError` | Controller includes TraceIdentifier in ServerError response |
| `CustomerControllerDoesNotExposeExceptionDetails` | No e.Message, e.StackTrace, InnerException, or e.ToString() in controller |
| `CustomerCommandDoesNotExposeExceptionToResponse` | Command logs error but returns DomainErrors.DbInsert, not exception text |
| `CustomerFormRetainsValuesOnFailureAndPreventsDoubleSubmit` | IsSubmitting guard, SubmitError state, GoToCustomerProfile on success |
| `CustomerFormShowsSafeErrorMessagesWithoutExceptionText` | Error banner with role="alert", no Exception/StackTrace/InnerException in code-behind |
| `CustomerFormDistinguishesBadRequestFromServerError` | Handles BadRequest vs OK, uses Warning/Error/Success toast levels |
| `CustomerCreationSavesAtomicallyWithRelationsAndFlow` | Customer, Relation, CustomerRelation, FlowControl, FlowItem all within transaction |
| `AdminAccountSeedSupportsRecoveryConfiguration` | Bootstrap reads Recovery:AdminAccountId and WILLAPP_RECOVERY_ADMIN_ACCOUNT_ID config keys |

## Run Command

```bash
dotnet test Will-Server-master/WillApp.Server.RecoveryTests --filter "FullyQualifiedName~RecoveryGate5B1A1"
```
