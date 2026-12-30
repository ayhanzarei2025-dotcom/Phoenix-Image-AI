using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PhoenixImage.Services;

public class BackendApiClient
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public BackendApiClient(string baseUrl = "http://127.0.0.1:8000")
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromMinutes(10) // generation can take time
        };
    }

    public async Task<HealthDto?> GetHealthAsync(CancellationToken ct = default)
    {
        try
        {
            return await _http.GetFromJsonAsync<HealthDto>("/health", JsonOptions, ct);
        }
        catch
        {
            return null;
        }
    }

    public async Task<ModelsDto?> GetModelsAsync(CancellationToken ct = default)
    {
        try
        {
            return await _http.GetFromJsonAsync<ModelsDto>("/models", JsonOptions, ct);
        }
        catch
        {
            return null;
        }
    }

    public async Task<GenerateResultDto?> GenerateAsync(GenerateRequestDto request, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("/generate", request, JsonOptions, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<GenerateResultDto>(JsonOptions, ct);
    }

    public async Task LoadModelAsync(string engine, CancellationToken ct = default)
    {
        var body = new { engine };
        var response = await _http.PostAsJsonAsync("/models/load", body, JsonOptions, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task UnloadModelAsync(CancellationToken ct = default)
    {
        var response = await _http.PostAsync("/models/unload", null, ct);
        response.EnsureSuccessStatusCode();
    }
}

// DTOs matching backend schemas (snake_case)
public record HealthDto(
    string Status,
    string Device,
    bool CudaAvailable,
    string? GpuName,
    string? LoadedEngine,
    string? TorchVersion,
    string? DiffusersVersion,
    double UptimeSeconds
);

public record ModelInfoDto(
    string Engine,
    string DisplayName,
    string BaseModel,
    string Path,
    bool Exists,
    bool Valid,
    string ValidationMessage,
    bool Loaded
);

public record ModelsDto(List<ModelInfoDto> Models);

public record GenerateRequestDto(
    string Prompt,
    string NegativePrompt,
    string Engine,
    int Width,
    int Height,
    int Steps,
    double GuidanceScale,
    int? Seed
);

public record GenerateResultDto(
    bool Success,
    string RequestId,
    string? ImagePath,
    int? Seed,
    string? Engine,
    int? Width,
    int? Height,
    int? Steps,
    double? GuidanceScale,
    double? ElapsedSeconds,
    string? Error
);
