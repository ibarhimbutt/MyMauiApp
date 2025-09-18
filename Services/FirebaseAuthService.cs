using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyMauiApp.Services;

public class FirebaseAuthService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _baseUrl = "https://identitytoolkit.googleapis.com/v1/accounts";

    public FirebaseAuthService()
    {
        _httpClient = new HttpClient();
        _apiKey = "AIzaSyC_cTu_kIYGrYr7ctzzAn_7spj8ZHWFS2g"; // From google-services.json
    }

    public async Task<FirebaseAuthResult> RegisterAsync(string email, string password)
    {
        try
        {
            var request = new
            {
                email = email,
                password = password,
                returnSecureToken = true
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}:signUp?key={_apiKey}", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var authResponse = JsonSerializer.Deserialize<FirebaseAuthResponse>(responseContent);
                return new FirebaseAuthResult
                {
                    Success = true,
                    IdToken = authResponse?.IdToken,
                    LocalId = authResponse?.LocalId,
                    Email = authResponse?.Email
                };
            }
            else
            {
                var errorResponse = JsonSerializer.Deserialize<FirebaseErrorResponse>(responseContent);
                return new FirebaseAuthResult
                {
                    Success = false,
                    ErrorMessage = errorResponse?.Error?.Message ?? "Registration failed"
                };
            }
        }
        catch (Exception ex)
        {
            return new FirebaseAuthResult
            {
                Success = false,
                ErrorMessage = $"Registration error: {ex.Message}"
            };
        }
    }

    public async Task<FirebaseAuthResult> LoginAsync(string email, string password)
    {
        try
        {
            var request = new
            {
                email = email,
                password = password,
                returnSecureToken = true
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}:signInWithPassword?key={_apiKey}", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var authResponse = JsonSerializer.Deserialize<FirebaseAuthResponse>(responseContent);
                return new FirebaseAuthResult
                {
                    Success = true,
                    IdToken = authResponse?.IdToken,
                    LocalId = authResponse?.LocalId,
                    Email = authResponse?.Email
                };
            }
            else
            {
                var errorResponse = JsonSerializer.Deserialize<FirebaseErrorResponse>(responseContent);
                return new FirebaseAuthResult
                {
                    Success = false,
                    ErrorMessage = errorResponse?.Error?.Message ?? "Login failed"
                };
            }
        }
        catch (Exception ex)
        {
            return new FirebaseAuthResult
            {
                Success = false,
                ErrorMessage = $"Login error: {ex.Message}"
            };
        }
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
    }
}

public class FirebaseAuthResult
{
    public bool Success { get; set; }
    public string? IdToken { get; set; }
    public string? LocalId { get; set; }
    public string? Email { get; set; }
    public string? ErrorMessage { get; set; }
}

public class FirebaseAuthResponse
{
    [JsonPropertyName("idToken")]
    public string? IdToken { get; set; }

    [JsonPropertyName("localId")]
    public string? LocalId { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    [JsonPropertyName("refreshToken")]
    public string? RefreshToken { get; set; }

    [JsonPropertyName("expiresIn")]
    public string? ExpiresIn { get; set; }
}

public class FirebaseErrorResponse
{
    [JsonPropertyName("error")]
    public FirebaseError? Error { get; set; }
}

public class FirebaseError
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("errors")]
    public List<FirebaseErrorDetail>? Errors { get; set; }
}

public class FirebaseErrorDetail
{
    [JsonPropertyName("domain")]
    public string? Domain { get; set; }

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }
}