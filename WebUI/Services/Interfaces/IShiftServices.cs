using Application.Features.Shifts.DTOs;

namespace WebUI.Services.Interfaces;

public interface IShiftService
{
    Task<GetShiftListDto> GetAllAsync();
}
