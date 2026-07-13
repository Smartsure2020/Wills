namespace WillApp.Client.Core.Services;

public interface INavigatorService
{
    void GoHome();
    void GoToCalculator();
    void GoToUsers();
    void GoToCustomers();
    void GoToCustomerProfile(int id);
    void GoToCustomerCreate();
    void GoToFlows();
    void GoToExecutorFlow();
    void GoToExecutorFlowItem(int flowId);
    void GoToTemplate();
}