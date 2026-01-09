using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Sellers.Blazor.Services;

public class SellersApiClient
{
    private readonly HttpClient _http;

    public SellersApiClient(HttpClient http)
    {
        _http = http;
    }

    // GET /api/sellers?search=&page=1&pageSize=10
    public async Task<PagedResult<SellerDto>> GetAllAsync(string? search = null, int page = 1, int pageSize = 10)
    {
        var url =
            $"/api/sellers?search={Uri.EscapeDataString(search ?? "")}&page={page}&pageSize={pageSize}";

        return await _http.GetFromJsonAsync<PagedResult<SellerDto>>(url)
               ?? new PagedResult<SellerDto>();
    }

    // GET /api/sellers/{id}
    public async Task<SellerDto?> GetByIdAsync(Guid id)
        => await _http.GetFromJsonAsync<SellerDto>($"/api/sellers/{id}");

    // POST /api/sellers
    public async Task<SellerDto?> CreateAsync(CreateSellerDto dto)
    {
        var res = await _http.PostAsJsonAsync("/api/sellers", dto);
        await EnsureSuccess(res);

        // si tu API devuelve el seller creado lo leemos
        return await ReadJsonOrNull<SellerDto>(res);
    }

    // PUT /api/sellers/{id}
    public async Task UpdateAsync(Guid id, UpdateSellerDto dto)
    {
        var res = await _http.PutAsJsonAsync($"/api/sellers/{id}", dto);
        await EnsureSuccess(res);
    }

    // DELETE /api/sellers/{id}
    public async Task DeleteAsync(Guid id)
    {
        var res = await _http.DeleteAsync($"/api/sellers/{id}");
        await EnsureSuccess(res);
    }

    public async Task UploadExcelAsync(IBrowserFile file)
    {
        using var content = new MultipartFormDataContent();

        await using var stream = file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
        var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

        content.Add(fileContent, "file", file.Name);

        var res = await _http.PostAsync("/api/sellers/bulk", content);
        await EnsureSuccess(res);
    }

    private static async Task EnsureSuccess(HttpResponseMessage res)
    {
        if (res.IsSuccessStatusCode) return;

        var body = await res.Content.ReadAsStringAsync();
        throw new HttpRequestException(
            string.IsNullOrWhiteSpace(body)
                ? $"Request failed: {(int)res.StatusCode} {res.ReasonPhrase}"
                : body);
    }

    private static async Task<T?> ReadJsonOrNull<T>(HttpResponseMessage res)
    {
        if (res.Content.Headers.ContentLength == 0) return default;

        try { return await res.Content.ReadFromJsonAsync<T>(); }
        catch { return default; }
    }
}


// DTOs (si ya los tenés en otro archivo, borrá estos y usá los tuyos)
public sealed class CreateSellerDto
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}

public sealed class UpdateSellerDto
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}
