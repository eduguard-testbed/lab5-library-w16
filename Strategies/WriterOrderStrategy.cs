using Library.Models;

namespace Library.Strategies;

public class WriterOrderStrategy : IVolumeOrderStrategy
{

    /// <summary>
    /// Sorts books alphabetically by author, then by title.
    /// </summary>
    public IReadOnlyList<Book> Order(IEnumerable<Book> volumes)
    {
        return volumes
            .OrderBy(bx => bx.Author, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(bx => bx.Title, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }
    public string Label => "author";
}
