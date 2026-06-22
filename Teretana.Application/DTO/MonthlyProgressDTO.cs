namespace Teretana.Application.DTO;

public class MonthlyProgressDto
{
    public int Year { get; set; }

    public int Month { get; set; }

    public IReadOnlyList<WeeklyProgressDto> Weeks { get; set; }
        = Array.Empty<WeeklyProgressDto>();
}
