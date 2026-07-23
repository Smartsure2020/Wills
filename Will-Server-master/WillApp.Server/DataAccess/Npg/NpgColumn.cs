namespace WillApp.Server.DataAccess.Npg;

public static class NpgColumn
{
    public const string Id = "id";
    public const string AccountId = "account_id";
    public const string AccountTypeId = "account_type_id";
    public const string BayId = "bay_id";
    public const string CompanyId = "company_id";
    public const string CountryId = "country_id";
    public const string CreditNoteId = "creditnote_id";
    public const string CustomerId = "customer_id";
    public const string DayOfWeekId = "day_of_week_id";
    public const string DebtorId = "debtor_id";
    public const string DesignationId = "designation_id";
    public const string DocumentId = "document_id";
    public const string DriverId = "driver_id";
    public const string EmployeeId = "employee_id";
    public const string FlowId = "flow_id";
    public const string FlowControlId = "flow_control_id";
    public const string FlowControlItemId = "flow_control_item_id";
    public const string FlowItemId = "flow_item_id";
    public const string FlowTypeId = "flow_type_id";
    public const string InvoiceId = "invoice_id";
    public const string KeyCloakUserId = "keycloak_user_id";
    public const string MartialStatusId = "marital_status_id";
    public const string OrderId = "order_id";
    public const string OldPaymentTermId = "old_payment_term_id";
    public const string NewPaymentTermId = "new_payment_term_id";
    public const string ParentId = "parent_id";
    public const string RelationId = "relation_id";
    public const string RelationTypeId = "relation_type_id";
    public const string VersionId = "version_id";
    public const string WishesId = "wishes_id";

    public const string Abbreviation = "abbreviation";
    public const string Applicable = "applicable";
    public const string AssignedTo = "assigned_to";
    public const string AccountNo = "account_number";
    public const string VersionNumber = "version_number";
    public const string Active = "active";
    public const string AddressOne = "address_one";
    public const string AddressTwo = "address_two";
    public const string AddressThree = "address_three";
    public const string Alias = "store_alias";
    public const string DateOfBirth = "date_of_birth";
    public const string DeliveryAddressOne = "delivery_address_one";
    public const string DeliveryAddressTwo = "delivery_address_two";
    public const string DeliveryDate = "delivery_date";
    public const string Amount = "amount";
    public const string CheckedBy = "checked_by";
    public const string CheckedDate = "checked_date";
    public const string Completed = "completed";
    public const string ContactNumber = "contact_number";
    public const string ContactPerson = "contact_person";
    public const string ContentType = "content_type";
    public const string CreatedBy = "created_by";
    public const string Descriptor = "descriptor";
    public const string DateCreated = "date_created";
    public const string DocumentName = "document_name";
    public const string Email = "email";
    public const string FirstName = "first_name";
    public const string FilePath = "path";
    public const string FullCredit = "full_credit";
    public const string IDNumber = "id_number";
    public const string IsFolder = "is_folder";
    public const string LastName = "last_name";
    public const string LastModifiedBy = "last_modified_by";
    public const string LasModifiedDate = "last_modified_date";
    public const string Locked = "locked";
    public const string NetRetailAtTime = "net_retail_at_time";
    public const string NetRetailInclAtTime = "net_retail_incl_at_time";
    public const string OrderBy = "order_by";
    public const string OrderNumber = "order_number";
    public const string Qty = "quantity";
    public const string Paid = "paid";
    public const string PaidInFull = "paid_in_full";
    public const string PartPayment = "part_payment";
    public const string PostalCode = "postal_code";
    public const string Picked = "picked";
    public const string Price = "price";
    public const string PriceAtTime = "price_at_time";
    public const string Profit = "profit";
    public const string ReferenceNumber = "reference_number";
    public const string RetailAtTime = "retail_at_time";
    public const string StartTime = "start_time";
    public const string EndTime = "end_time";
    public const string SearchTerm = "search_term";
    public const string ShowInStore = "show_in_store";
    public const string ReportedBy = "reported_by";
    public const string Retail = "retail";
    public const string Title = "title";
    public const string TotalCostPrice = "total_cost_price";
    public const string TransactionDate = "transaction_date";
    public const string Vat = "vat";
    public const string Vatable = "vatable";
    public const string VatNumber = "vat_number";
    public const string Username = "username";

    public const string Initial = "initial";
    public const string MaidenName = "maiden_name";
    public const string Language = "language";
    public const string IntakeStatus = "intake_status";
    public const string SubmittedAt = "submitted_at";
    public const string SubmittedBy = "submitted_by";
    public const string UpdatedAt = "updated_at";
    public const string RowVersion = "row_version";
    public const string ElevateExecutorNominated = "elevate_executor_nominated";
    public const string OtherExecutorNominated = "other_executor_nominated";
    public const string OtherExecutorName = "other_executor_name";
    public const string OtherExecutorRelationship = "other_executor_relationship";

    public sealed class Customer
    {
        public const string IsSmoker = "is_smoker";
        public const string HighestEducation = "highest_education";
        public const string MonthlyIncome = "monthly_income";
        public const string Occupation = "occupation";
        public const string RegisteredDonor = "registered_donor";
        public const string WillDonate = "will_donate";
    }

    public sealed class NextOfKin
    {
        public const string Name = "name";
        public const string CellNumber = "cell_number";
        public const string EmailAddress = "email_address";
        public const string Relationship = "relationship";
    }

    public sealed class CustomerWishes
    {
        public const string FuneralMethod = "funeral_method";
        public const string LivingWill = "living_will";
        public const string Memorial = "memorial";
    }

    public sealed class EstateMatter
    {
        public const string MatterReference = "matter_reference";
        public const string Status = "status";
        public const string OpenedDate = "opened_date";
        public const string ClosedDate = "closed_date";
        public const string AssignedOwner = "assigned_owner";
        public const string EstateMatterId = "estate_matter_id";
    }

    public sealed class ChecklistTemplate
    {
        public const string Code = "code";
        public const string Version = "version";
        public const string EffectiveFrom = "effective_from";
        public const string RetiredAt = "retired_at";
        public const string ApprovalStatus = "approval_status";
        public const string TemplateId = "template_id";
    }

    public sealed class ChecklistTemplateItem
    {
        public const string SequenceNumber = "sequence_number";
        public const string ActionVerb = "action_verb";
        public const string Note = "note";
        public const string LegalReviewStatus = "legal_review_status";
        public const string RuleMetadataJson = "rule_metadata_json";
        public const string TemplateItemId = "template_item_id";
    }

    public sealed class ChecklistInstance
    {
        public const string ChecklistInstanceId = "checklist_instance_id";
    }

    public sealed class ChecklistInstanceItem
    {
        public const string Status = "status";
        public const string StatusDate = "status_date";
        public const string ActorAccountId = "actor_account_id";
        public const string NotApplicableReason = "na_reason";
        public const string CompletedAt = "completed_at";
        public const string ChecklistInstanceItemId = "checklist_instance_item_id";
    }

    public sealed class ChecklistItemHistory
    {
        public const string PreviousStatus = "previous_status";
        public const string NewStatus = "new_status";
        public const string OccurredAt = "occurred_at";
        public const string CorrelationId = "correlation_id";
    }

    public sealed class CustomerIntakeHistory
    {
        public const string CustomerId = "customer_id";
        public const string PreviousStatus = "previous_status";
        public const string NewStatus = "new_status";
        public const string ActorAccountId = "actor_account_id";
        public const string OccurredAt = "occurred_at";
        public const string ChangeSummary = "change_summary";
    }

    public sealed class EstateCalculatorRuleset
    {
        public const string Code = "code";
        public const string Version = "version";
        public const string Title = "title";
        public const string WorkbookFilename = "workbook_filename";
        public const string WorkbookSha256 = "workbook_sha256";
        public const string TrustAdminFeePercent = "trust_admin_fee_percent";
        public const string TrustDiscountRate = "trust_discount_rate";
        public const string ApprovalStatus = "approval_status";
        public const string EffectiveFrom = "effective_from";
        public const string RetiredAt = "retired_at";
        public const string RulesetId = "ruleset_id";
    }

    public sealed class EstateCalculatorRulesetTariff
    {
        public const string Code = "code";
        public const string Label = "label";
        public const string SourceCell = "source_cell";
        public const string Amount = "amount";
    }

    public sealed class EstateCalculatorRulesetPlan
    {
        public const string PlanCode = "plan_code";
        public const string Mib = "mib";
        public const string Ilb = "ilb";
        public const string Eop = "eop";
        public const string Gap = "gap";
        public const string SourceRow = "source_row";
    }

    public sealed class EstateCalculatorRulesetConveyanceBand
    {
        public const string BandIndex = "band_index";
        public const string LowerBound = "lower_bound";
        public const string BaseFee = "base_fee";
        public const string IncrementFee = "increment_fee";
        public const string IncrementValue = "increment_value";
    }

    public sealed class EstateCalculationSnapshot
    {
        public const string Label = "label";
        public const string InputJson = "input_payload_json";
        public const string OutputJson = "output_payload_json";
        public const string WorkbookSha256 = "workbook_sha256";
    }

    public sealed class Flow
    {
        public const string ClientRequestId = "client_request_id";
        public const string ClientRequestDate = "client_request_date";

        public const string ClientConfirmId = "client_confirm_id";
        public const string ClientConfirmDate = "client_confirm_date";

        public const string ReceivedId = "received_date_id";
        public const string ReceivedDate = "received_date";

        public const string DraftSentId = "draft_sent_id";
        public const string DraftSentDate = "draft_sent_date";

        public const string DraftConfirmId = "draft_confirm_id";
        public const string DraftConfirmDate = "draft_confirm_date";

        public const string FinalSentId = "final_sent_id";
        public const string FinalSentDate = "final_sent_date";

        public const string FinalConfirmId = "final_confirm_id";
        public const string FinalConfirmDate = "final_confirm_date";

        public const string SignedId = "signed_id";
        public const string SignedDate = "signed_date";

        public const string VerifiedId = "verified_id";
        public const string VerifiedDate = "verified_date";

        public const string FinalVerifiedId = "final_verified_id";
        public const string FinalVerifiedDate = "final_verified_date";
    }
}
