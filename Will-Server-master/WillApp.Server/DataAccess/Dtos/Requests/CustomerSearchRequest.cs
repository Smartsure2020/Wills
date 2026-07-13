namespace WillApp.Server.DataAccess.Dtos.Requests;

public struct CustomerSearchRequest
{
    public CustomerSearchRequest(int countryId, int maritalStatusId, int wishesId, decimal monthlyIncomeMin, decimal monthlyIncomeMax, string searchText, bool? isSmoker, int pageNumber, int qtyPerPage)
    {
        this.countryId = countryId;
        this.maritalStatusId = maritalStatusId;
        this.wishesId = wishesId;
        this.monthlyIncomeMin = monthlyIncomeMin;
        this.monthlyIncomeMax = monthlyIncomeMax;
        this.searchText = searchText;
        this.isSmoker = isSmoker;
        this.pageNumber = pageNumber;
        this.qtyPerPage = qtyPerPage;
    }

    public int countryId;
    public int maritalStatusId;
    public int wishesId;
    public decimal monthlyIncomeMin;
    public decimal monthlyIncomeMax;
    public string searchText;
    public bool? isSmoker;
    public int pageNumber;
    public int qtyPerPage;
}