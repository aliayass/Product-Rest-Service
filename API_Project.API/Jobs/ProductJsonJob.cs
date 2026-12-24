using API_Project.API.Dto;
using Newtonsoft.Json;
using System.Globalization;
namespace API_Project.API.Jobs;
public class ProductJsonJob
{
    private readonly HttpClient _httpClient;
    private const string ApiUrl = "https://localhost:7274/api/products"; // REST API endpoint'in

    private readonly string _jsonFolder;

    public ProductJsonJob(HttpClient httpClient, IWebHostEnvironment environment)
    {
        _httpClient = httpClient;
        _jsonFolder = Path.Combine(environment.ContentRootPath, "Json");
    }

    public async Task ExecuteAsync()
    {
        // 1. Veriyi çek
        var response = await _httpClient.GetAsync(ApiUrl);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var productList = JsonConvert.DeserializeObject<List<ProductDto>>(content);

        // 2. JSON dosyasının kaydedileceği klasör
        Directory.CreateDirectory(_jsonFolder); // klasör yoksa oluştur

        // 3. Yeni dosya adını oluştur
        var now = DateTime.Now;
        var timestamp = now.ToString("yyyyMMdd_HHmm", CultureInfo.InvariantCulture);
        var fileName = $"products_{timestamp}.json";
        var filePath = Path.Combine(_jsonFolder, fileName);

        // 4. JSON olarak kaydet
        var json = JsonConvert.SerializeObject(productList, Formatting.Indented);
        await File.WriteAllTextAsync(filePath, json);

        // 5. Yeni dosya yazıldıktan sonra eskileri sil
        foreach (var file in Directory.GetFiles(_jsonFolder, "*.json").Where(f => f != filePath))
            File.Delete(file);

        Console.WriteLine($"[✓] Ürün listesi kaydedildi: {fileName}");
    }
}
