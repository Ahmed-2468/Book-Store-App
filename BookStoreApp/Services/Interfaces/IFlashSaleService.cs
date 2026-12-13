using BookStoreApp.Dtos.FlashSales;

namespace BookStoreApp.Services.Interfaces;

public interface IFlashSaleService
{
    Task<ActiveFlashSalesDto> GetActiveAsync(string lang);

    // Admin
    Task<IReadOnlyList<FlashSaleAdminDto>> GetAllAsync(string lang);
    Task<FlashSaleAdminDto> CreateAsync(FlashSaleUpsertDto dto, string lang);
    Task<FlashSaleAdminDto> UpdateAsync(int id, FlashSaleUpsertDto dto, string lang);
    Task DeleteAsync(int id);
}