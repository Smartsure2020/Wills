namespace WillApp.Server.Shared.Mail;

public interface IMailTemplator
{
    string BuildTableHeader(IEnumerable<string> headerNames);
    string BuildTableBody(IEnumerable<IEnumerable<string>> tableData);
    string BuildFromTemplate(Dictionary<string, string> templateVariables, string templateNameNoExt);
}