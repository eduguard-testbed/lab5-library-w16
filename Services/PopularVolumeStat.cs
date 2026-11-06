using Library.Models;

namespace Library.Services;

public class PopularVolumeStat
{
    public string Title { get; set; } = "";
    public string Isbn { get; set; } = "";
    public string Author { get; set; } = "";
    public int RentalTotal { get; set; }
}
