using Library.Models;

namespace Library.Strategies;

public class HeadingOrderStrategy : IVolumeOrderStrategy
{
    public string Label => "title";

    /// <summary>
    /// Sorts books alphabetically by title, then by author.
    /// </summary>
    public IReadOnlyList<Book> Order(IEnumerable<Book> volumes)
    {
        return volumes
            .OrderBy(bx => bx.Title, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(bx => bx.Author, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }
}
