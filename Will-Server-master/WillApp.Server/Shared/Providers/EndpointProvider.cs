namespace WillApp.Server.Shared.Providers;

public static class EndpointProvider
{
    public sealed class Account
    {
        public const string GetList = nameof(GetList);
    }

    public sealed class Customer
    {
        public const string Add = nameof(Add);
        public const string AdvancedSearch = nameof(AdvancedSearch);
        public const string Documents = nameof(Documents);
        public const string Get = nameof(Get);
        public const string AssignBroker = nameof(AssignBroker);
    }

    public sealed class Data
    {
        public const string Countries = nameof(Countries);
        public const string FlowTypes = nameof(FlowTypes);
        public const string MaritalStatuses = nameof(MaritalStatuses);
        public const string RelationTypes = nameof(RelationTypes);
        public const string Wishes = nameof(Wishes);
    }

    public sealed class Document
    {
        public const string AddTemplateItem = nameof(AddTemplateItem);
        public const string Download = nameof(Download);
        public const string FlowItemDocuments = nameof(FlowItemDocuments);
        public const string RemoveTemplateItem = nameof(RemoveTemplateItem);
        public const string Templates = nameof(Templates);
        public const string Upload = nameof(Upload);
    }

    public sealed class Flow
    {
        public const string Create = nameof(Create);
        public const string CreateControl = nameof(CreateControl);
        public const string Get = nameof(Get);
        public const string OpenFlows = nameof(OpenFlows);
        public const string OneFlow = nameof(OneFlow);
        public const string GetByCustomer = nameof(GetByCustomer);
        public const string UpdateStage = nameof(UpdateStage);
    }

    public sealed class WillIntake
    {
        public const string CreateDraft = nameof(CreateDraft);
        public const string Get = nameof(Get);
        public const string List = nameof(List);
        public const string UpdateDraft = nameof(UpdateDraft);
        public const string ValidateForReview = nameof(ValidateForReview);
        public const string Submit = nameof(Submit);
        public const string Reopen = nameof(Reopen);
        public const string History = nameof(History);
    }

    public sealed class EstateMatter
    {
        public const string Create = nameof(Create);
        public const string Get = nameof(Get);
        public const string List = nameof(List);
        public const string AssignOwner = nameof(AssignOwner);
        public const string Close = nameof(Close);
        public const string Reopen = nameof(Reopen);
        public const string TransitionItem = nameof(TransitionItem);
        public const string ItemHistory = nameof(ItemHistory);
        public const string LinkDocument = nameof(LinkDocument);
    }

    public sealed class EstateCalculator
    {
        public const string Calculate = nameof(Calculate);
        public const string Save = nameof(Save);
        public const string Get = nameof(Get);
        public const string List = nameof(List);
    }
}