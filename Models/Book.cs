namespace Library.Models;

public class Book
{
    public string Author { get; set; } = "";
    public string Genre { get; set; } = "";
    public int Year { get; set; }
    public string Isbn { get; set; } = "";

    /// <summary>
    /// Returns a short formatted description of the book.
    /// </summary>
    public override string ToString()
    {
        return $"[{Isbn}] \"{Title}\" - {Author} ({Year}, {Genre}), примірників: {Copies}";
    }
    public string Title { get; set; } = "";
    public int Copies { get; set; }
}
