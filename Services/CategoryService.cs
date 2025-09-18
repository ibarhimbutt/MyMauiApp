using System.Text;
using System.Text.Json;
using MyMauiApp.Models;

namespace MyMauiApp.Services;

public class CategoryService
{
    private readonly HttpClient _httpClient;
    private readonly string _databaseUrl = "https://mobileshop-bd618-default-rtdb.firebaseio.com/";

    public CategoryService()
    {
        _httpClient = new HttpClient();
    }

    // Create Category with Base64 image
    public async Task<string> CreateCategoryAsync(Category category)
    {
        try
        {
            category.Id = Guid.NewGuid().ToString();
            category.CreatedAt = DateTime.UtcNow;
            category.UpdatedAt = DateTime.UtcNow;

            var json = JsonSerializer.Serialize(category);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{_databaseUrl}/categories/{category.Id}.json", content);
            
            if (response.IsSuccessStatusCode)
            {
                return category.Id;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to create category: {response.StatusCode} - {errorContent}");
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error creating category: {ex.Message}");
        }
    }

    // Read All Categories
    public async Task<List<Category>> GetCategoriesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_databaseUrl}/categories.json");
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                
                if (string.IsNullOrEmpty(json) || json == "null")
                {
                    return new List<Category>();
                }

                var categoriesDict = JsonSerializer.Deserialize<Dictionary<string, Category>>(json);
                
                if (categoriesDict == null)
                {
                    return new List<Category>();
                }

                var categories = categoriesDict.Values.ToList();
                return categories.Where(c => c.IsActive).OrderBy(c => c.Name).ToList();
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to fetch categories: {response.StatusCode} - {errorContent}");
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error fetching categories: {ex.Message}");
        }
    }

    // Read Single Category
    public async Task<Category?> GetCategoryAsync(string id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_databaseUrl}/categories/{id}.json");
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                
                if (string.IsNullOrEmpty(json) || json == "null")
                {
                    return null;
                }

                return JsonSerializer.Deserialize<Category>(json);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to fetch category: {response.StatusCode} - {errorContent}");
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Error fetching category: {ex.Message}");
        }
    }

    // Update Category
    public async Task<bool> UpdateCategoryAsync(Category category)
    {
        try
        {
            category.UpdatedAt = DateTime.UtcNow;
            var json = JsonSerializer.Serialize(category);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{_databaseUrl}/categories/{category.Id}.json", content);
            
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error updating category: {ex.Message}");
        }
    }

    // Delete Category (Soft delete by setting IsActive to false)
    public async Task<bool> DeleteCategoryAsync(string id)
    {
        try
        {
            var category = await GetCategoryAsync(id);
            if (category == null)
            {
                return false;
            }

            category.IsActive = false;
            category.UpdatedAt = DateTime.UtcNow;
            
            return await UpdateCategoryAsync(category);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error deleting category: {ex.Message}");
        }
    }

    // Hard Delete Category (permanently remove from database)
    public async Task<bool> HardDeleteCategoryAsync(string id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"{_databaseUrl}/categories/{id}.json");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error hard deleting category: {ex.Message}");
        }
    }

    // Convert image file to Base64 string
    public async Task<string> ConvertImageToBase64Async(FileResult fileResult)
    {
        try
        {
            using var stream = await fileResult.OpenReadAsync();
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);
            var bytes = memoryStream.ToArray();
            return Convert.ToBase64String(bytes);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error converting image to Base64: {ex.Message}");
        }
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
    }
}
