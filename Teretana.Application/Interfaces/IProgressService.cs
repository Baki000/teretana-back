using Teretana.Application.DTO;

namespace Teretana.Application.Interfaces;

public interface IProgressService
{
    Task<MonthlyProgressDto> GetMonthlyProgressAsync(
        int userId, int year, int month);
}
