using Library.Models;

namespace Library.Strategies;

public interface IVolumeOrderStrategy
{
    string Label { get; }

    /// <summary>
    /// Sorts the given sequence of books according to the strategy.
    /// </summary>
    IReadOnlyList<Book> Order(IEnumerable<Book> volumes);
}
