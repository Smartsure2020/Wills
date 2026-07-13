using System.Text;

namespace WillApp.Server.Shared.Mail;

public sealed class MailTemplator : IMailTemplator
{
    public string BuildTableHeader(IEnumerable<string> headerNames)
    {
        StringBuilder builder = new();

        builder.Append("<tr>");

        foreach (var item in headerNames)
        {
            var th = $"""
                      <th>{item}</th>
                      """;

            builder.Append(th);
        }

        builder.Append("</tr>");

        return builder.ToString();
    }

    public string BuildTableBody(IEnumerable<IEnumerable<string>> tableData)
    {
        StringBuilder builder = new();

        foreach (var data in tableData)
        {
            builder.Append("<tr>");

            foreach (var item in data)
            {
                var th = $"""
                          <td>{item}</td>
                          """;

                builder.Append(th);
            }

            builder.Append("</tr>");
        }

        return builder.ToString();
    }

    public string BuildFromTemplate(Dictionary<string, string> templateVariables, string templateNameNoExt)
    {
        StringBuilder builder = new();

        string path = Path.Combine(Directory.GetCurrentDirectory(), $@"MailTemplates/{templateNameNoExt}.htm");

        builder.Append(System.IO.File.ReadAllText(path));

        foreach (var item in templateVariables)
        {
            builder.Replace($"##{item.Key}##", item.Value);
        }

        return builder.ToString();
    }
}