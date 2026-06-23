using Application.Features.Shifts.DTOs;
using WebUI.Services.Interfaces;

namespace WebUI.Services;

public class ShiftService : IShiftService
{
    private readonly HttpClient _client;

    public ShiftService(IHttpClientFactory factory)
    {
        _client = factory.CreateClient();
        _client.BaseAddress = new Uri("https://localhost:7231/api/");
    }

    public async Task<GetShiftListDto> GetAllAsync()
    {
        return await _client.GetFromJsonAsync<GetShiftListDto>("shifts/getall");
    }

}
