# Flow Item Document Authorization

Implemented:

- flow-item document list requires `CanAccessFlowItemAsync`;
- returned flow-item documents must belong to the same customer as the flow item;
- upload with `FlowItemId` now requires the requested `CustomerId` to match the flow item's customer chain;
- central service methods added for flow-item attachment and flow-item-document chain checks.

This prevents authorizing solely because the caller knows a document ID or flow-item ID.
