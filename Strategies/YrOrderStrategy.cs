using Library.Models;

namespace Library.Strategies;

public class YrOrderStrategy : IVolumeOrderStrategy
{
    public string Label => "year";

    /// <summary>
    /// Sorts books by publication year ascending, then by title.
    /// </summary>
    public IReadOnlyList<Book> Order(IEnumerable<Book> volumes)
    {
        return volumes
            .OrderBy(bx => bx.Year)
            .ThenBy(bx => bx.Title, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }
}
