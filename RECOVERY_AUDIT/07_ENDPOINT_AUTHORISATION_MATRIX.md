# Endpoint Authorisation Matrix

All observed controllers use `[Authorize]`. No controller-level role, policy, or record-ownership checks were found during static review. Risk is therefore based on sensitive parameters and visible controller behavior; each query/command still needs dynamic role testing.

| Method | Route | Endpoint | Sensitive params | Current enforcement | Ownership check | Risk |
| --- | --- | --- | --- | --- | --- | --- |
| GET | `/api/Customer/search` | Search customers | Search text | `[Authorize]` | Not visible | High |
| GET | `/api/Customer/AdvancedSearch` | Customer list | filters, income, smoker | `[Authorize]` | Not visible | High |
| GET | `/api/Customer/Get` | Get customer | `customerId` | `[Authorize]` | Not visible | Critical |
| GET | `/api/Customer/Documents` | Customer documents | `customerId` | `[Authorize]` | Not visible | Critical |
| POST | `/api/Customer/Add` | Add customer | PII and assigned broker | `[Authorize]` | Not visible | High |
| POST | `/api/Customer/AssignBroker` | Assign broker | customer/user IDs | `[Authorize]` | Not visible | High |
| GET | `/api/Customer/calculations` | Customer calculations | customer ID | `[Authorize]` | Not visible | High |
| POST | `/api/Customer/addcalculations` | Update calculations | customer/income data | `[Authorize]` | Not visible | High |
| GET | `/api/Account/current` | Current account | token claim | `[Authorize]` | Claim lookup only | Medium |
| GET | `/api/Account/GetList` | Brokers list | search/filter | `[Authorize]` | Not visible | Medium |
| POST | `/api/Account/create` | Create account | account type, user IDs | `[Authorize]` | Not visible | Critical |
| POST | `/api/Account/update` | Update account | account ID/type/status | `[Authorize]` | Not visible | Critical |
| GET | `/api/Data/Countries` | Countries | none | `[Authorize]` | N/A | Low |
| GET | `/api/Data/FlowTypes` | Flow types | none | `[Authorize]` | N/A | Low |
| GET | `/api/Data/MaritalStatuses` | Marital statuses | none | `[Authorize]` | N/A | Low |
| GET | `/api/Data/RelationTypes` | Relation types | none | `[Authorize]` | N/A | Low |
| GET | `/api/Data/Wishes` | Wishes | none | `[Authorize]` | N/A | Low |
| GET | `/api/Document/Templates` | Templates | none | `[Authorize]` | Not visible | Medium |
| POST | `/api/Document/AddTemplateItem` | Add template item | parent/document data | `[Authorize]` | Not visible | High |
| DELETE | `/api/Document/RemoveTemplateItem` | Remove template | ID | `[Authorize]` | Not visible | High |
| POST | `/api/Document/Upload` | Upload document | `customerId`, parent, password, file | `[Authorize]` | Not visible | Critical |
| GET | `/api/Document/Download` | Download document | `documentId` | `[Authorize]` | Not visible | Critical |
| POST | `/api/Document/Move` | Move document | parent/document IDs | `[Authorize]` | Not visible | Critical |
| DELETE | `/api/Document/delete` | Delete document | document ID | `[Authorize]` | Not visible | Critical |
| GET | `/api/Document/FlowItemDocuments` | Flow item docs | flow item ID | `[Authorize]` | Not visible | High |
| GET | `/api/Flow/OpenFlows` | Open flows | filters | `[Authorize]` | Not visible | High |
| GET | `/api/Flow/OneFlow` | One flow | flow ID | `[Authorize]` | Not visible | High |
| GET | `/api/Flow/GetByCustomer` | Customer flow | customer ID | `[Authorize]` | Not visible | Critical |
| GET | `/api/Flow/OpenFlows` | Flows list | filters | `[Authorize]` | Not visible | High |
| POST | `/api/Flow/Create` | Create flow | customer ID/type | `[Authorize]` | Not visible | High |
| POST | `/api/Flow/CreateControl` | Create control | flow/customer IDs | `[Authorize]` | Not visible | High |
| POST | `/api/Flow/UpdateStage` | Update stage | flow/customer/user IDs | `[Authorize]` | Not visible | Critical |

## Gap

A valid token alone appears sufficient at the controller layer. The recovery repair must add role/policy and record-level checks before production use.

