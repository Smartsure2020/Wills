# Authorization Matrix

Status key:

- Hardened: Gate 4A added or confirmed server-side record checks.
- Existing filter: server-side list filter already constrained by current user/manage-all.
- Shared reference: lookup or template data, authenticated but not record-owned.
- Follow-up: safe for Gate 4A boundary but needs a deeper role model before staging.

| Route | Method | Auth | Expected role/account | Identifier accepted | Current ownership validation | Required ownership validation | Manage-all exception | Status |
|---|---|---|---|---|---|---|---|---|
| `/api/Account/current` | GET | Required | Any account | Current token subject | Current account lookup | Current token subject only | Not needed | Existing |
| `/api/Account/GetList` | GET | Required | Admin/manage-all preferred | `AccountTypeId` | None beyond auth | Restrict account management before staging | Yes | Follow-up |
| `/api/Account/create` | POST | Required | Admin/manage-all | Keycloak/account fields | None beyond auth | Replacement provisioning design required | Yes | Follow-up |
| `/api/Account/update` | POST | Required | Admin/manage-all or self | Account id | None beyond auth | Self or manage-all | Yes | Follow-up |
| `/api/Customer/AdvancedSearch` | GET | Required | Any account | Filter fields | Filters by `AssignedTo` unless manage-all | Current user assignment or manage-all | Yes | Existing filter |
| `/api/Customer/Get` | GET | Required | Owner/assigned/manage-all | `customerId` | Gate 4A service check | Customer assigned, created, or manage-all | Yes | Hardened |
| `/api/Customer/Documents` | GET | Required | Owner/assigned/manage-all | `CustomerId`, `ParentId` | Gate 4A customer check | Customer assigned, created, or manage-all | Yes | Hardened |
| `/api/Customer/Add` | POST | Required | Any account | Customer payload | Created/assigned to current user | Current user becomes owner | Not needed | Existing |
| `/api/Customer/AssignBroker` | POST | Required | Manage-all | `CustomerId`, `UserId` | Gate 4A manage-all check | Manage-all only | Yes | Hardened |
| `/api/Customer/search` | GET | Required | Any account | Search text | Query behavior not fully reviewed | Must filter to owned/assigned customers | Yes | Follow-up |
| `/api/Customer/calculations` | GET | Required | Owner/assigned/manage-all | `customerId` | Gate 4A customer check | Customer assigned, created, or manage-all | Yes | Hardened |
| `/api/Customer/addcalculations` | POST | Required | Owner/assigned/manage-all | Calculation item customer ids | Gate 4A customer and item consistency check | Customer assigned, created, or manage-all | Yes | Hardened |
| `/api/Document/Templates` | GET | Required | Any account | Template parent/customer id | Template data only | Authenticated access | Not needed | Shared reference |
| `/api/Document/AddTemplateItem` | POST | Required | Admin/manage-all preferred | Template fields | None beyond auth | Manage-all before staging | Yes | Follow-up |
| `/api/Document/RemoveTemplateItem` | DELETE | Required | Admin/manage-all preferred | `templateId` | None beyond auth | Manage-all before staging | Yes | Follow-up |
| `/api/Document/FlowItemDocuments` | GET | Required | Owner/assigned/manage-all | `flowItemId` | None added in Gate 4A | Flow item ownership check | Yes | Follow-up |
| `/api/Document/Download` | GET | Required | Owner/assigned/manage-all | `documentId` | Gate 4A document check | Document creator, customer owner, or manage-all | Yes | Hardened |
| `/api/Document/Upload` | POST | Required | Owner/assigned/manage-all | `CustomerId`, `FlowItemId` | Gate 4A customer check | Customer assigned, created, or manage-all | Yes | Hardened |
| `/api/Document/delete` | DELETE | Required | Owner/assigned/manage-all | `documentId` | Gate 4A document check | Document creator, customer owner, or manage-all | Yes | Hardened |
| `/api/Document/Move` | POST | Required | Owner/assigned/manage-all | Parent/document ids | Gate 4A document checks | All moved documents and parent authorized | Yes | Hardened |
| `/api/Flow/OpenFlows` | GET | Required | Any account | Flow filters | `FlowControl` list path filters by assigned/manage-all; legacy `Flow` list path is follow-up | Assigned/created/customer ownership | Yes | Partial |
| `/api/Flow/OneFlow` | GET | Required | Owner/assigned/manage-all | `flowId` | Gate 4A flow-control check | Flow assigned, created, customer owner, or manage-all | Yes | Hardened |
| `/api/Flow/GetByCustomer` | GET | Required | Owner/assigned/manage-all | `CustomerId`, `FlowTypeId` | Gate 4A customer check | Customer assigned, created, or manage-all | Yes | Hardened |
| `/api/Flow/Create` | POST | Required | Owner/assigned/manage-all | `CustomerId`, `FlowTypeId` | Gate 4A customer check | Customer assigned, created, or manage-all | Yes | Hardened |
| `/api/Flow/CreateControl` | POST | Required | Owner/assigned/manage-all | `CustomerId`, assigned user, flow type | Gate 4A customer check | Customer assigned, created, or manage-all | Yes | Hardened |
| `/api/Flow/UpdateStage` | POST | Required | Owner/assigned/manage-all | Flow item id/control id | Gate 4A flow item check | Flow assigned, created, customer owner, or manage-all | Yes | Hardened |
| Data manager routes | GET | Required | Any account | Lookup filters | Reference data only | Authenticated access | Not needed | Shared reference |

Before staging, the remaining follow-up items should be resolved or explicitly risk-accepted: account create/update/list role checks, customer search ownership, template management role checks, flow-item document ownership, and the legacy `Flow` list path.
