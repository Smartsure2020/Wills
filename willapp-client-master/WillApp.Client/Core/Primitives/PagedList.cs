namespace WillApp.Client.Core.Primitives;

public class PagedList<T>
{
    public List<T> Items { get; } = [];

    public int PageIndex { get; } = 1;

    public int TotalPages { get; }

    public int TotalCount { get; }
}
