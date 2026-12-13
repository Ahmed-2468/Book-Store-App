using BookStoreApp.Dtos.Admin;

namespace BookStoreApp.Services.Interfaces;

public interface IStatsService
{
    Task<AdminStatsDto> GetAdminStatsAsync(string lang);
}