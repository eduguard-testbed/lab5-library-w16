namespace Library.Models;

public class Reader
{
    public int CardNumber { get; set; }
    public string FullName { get; set; } = "";
    public DateTime RegisteredAt { get; set; }
    public string Phone { get; set; } = "";

    /// <summary>
    /// Returns a short formatted description of the reader.
    /// </summary>
    public override string ToString()
    {
        return $"Квиток #{CardNumber}: {FullName}, тел.: {Phone}, зареєстровано: {RegisteredAt:yyyy-MM-dd}";
    }
}
