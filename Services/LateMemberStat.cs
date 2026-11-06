using Library.Models;

namespace Library.Services;

public class LateMemberStat
{
    public string FullName { get; set; } = "";
    public int CardNumber { get; set; }
    public decimal SumPenalty { get; set; }
    public int LateVolumesTotal { get; set; }
}
