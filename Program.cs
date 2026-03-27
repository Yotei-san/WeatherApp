using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class WeatherApp
{
    // API gratuita: Open-Meteo (sem necessidade de API key)
    private const string WEATHER_API = "https://api.open-meteo.com/v1/forecast";
    
    // Coordenadas de exemplo (São Paulo, Brasil)
    private const double DEFAULT_LATITUDE = -23.5505;
    private const double DEFAULT_LONGITUDE = -46.6333;

    static async Task Main()
    {
        Console.WriteLine("╔════════════════════════════════════╗");
        Console.WriteLine("║      APLICATIVO DE CLIMA          ║");
        Console.WriteLine("╚════════════════════════════════════╝\n");

        try
        {
            Console.Write("Digite a cidade (ou pressione Enter para São Paulo): ");
            string cidade = Console.ReadLine() ?? "";

            // Para simplificar, usamos coordenadas fixas
            // Em uma versão real, você faria geocoding
            double latitude = DEFAULT_LATITUDE;
            double longitude = DEFAULT_LONGITUDE;
            string nomeCidade = string.IsNullOrWhiteSpace(cidade) ? "São Paulo" : cidade;

            Console.WriteLine($"\n🔍 Buscando informações de clima para {nomeCidade}...\n");

            await ObterClima(latitude, longitude, nomeCidade);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erro: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém informações de clima da API Open-Meteo
    /// </summary>
    static async Task ObterClima(double latitude, double longitude, string cidade)
    {
        using var client = new HttpClient();

        try
        {
            // Montando a URL da requisição
            string url = $"{WEATHER_API}?latitude={latitude}&longitude={longitude}&daily=temperature_2m_max,temperature_2m_min,precipitation&timezone=auto";

            Console.WriteLine($"📡 Consultando API: {url}\n");

            // Realizando requisição HTTP GET
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"❌ Erro na API: {response.StatusCode}");
                return;
            }

            // Lendo conteúdo da resposta
            string json = await response.Content.ReadAsStringAsync();

            // Parse do JSON
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;

            // Extraindo dados
            JsonElement daily = root.GetProperty("daily");
            var temperatures = daily.GetProperty("temperature_2m_max").EnumerateArray().ToList();
            var minTemps = daily.GetProperty("temperature_2m_min").EnumerateArray().ToList();
            var precipitations = daily.GetProperty("precipitation").EnumerateArray().ToList();

            // Exibindo dados
            ExibirClima(cidade, temperatures, minTemps, precipitations);
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"❌ Erro de conexão: {ex.Message}");
        }
    }

    /// <summary>
    /// Exibe as informações de clima formatadas
    /// </summary>
    static void ExibirClima(string cidade, List<JsonElement> maxTemps, 
                            List<JsonElement> minTemps, List<JsonElement> precips)
    {
        Console.WriteLine($"╔════════════════════════════════════╗");
        Console.WriteLine($"║  PREVISÃO DE CLIMA - {cidade, -18}║");
        Console.WriteLine($"╚════════════════════════════════════╝\n");

        DateTime dataAtual = DateTime.Now;

        // Mostrando próximos 5 dias
        for (int i = 0; i < Math.Min(5, maxTemps.Count); i++)
        {
            DateTime data = dataAtual.AddDays(i);
            double maxTemp = maxTemps[i].GetDouble();
            double minTemp = minTemps[i].GetDouble();
            double precip = precips[i].GetDouble();

            string emoji = ObterEmoji(precip);
            string dataFormatada = data.ToString("dd/MM/yyyy ddd");

            Console.WriteLine($"📅 {dataFormatada}");
            Console.WriteLine($"   🌡️  Máx: {maxTemp:F1}°C | Min: {minTemp:F1}°C");
            Console.WriteLine($"   {emoji} Chuva: {precip:F1}mm");
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Retorna emoji baseado na quantidade de chuva
    /// </summary>
    static string ObterEmoji(double precipitacao)
    {
        return precipitacao switch
        {
            0 => "☀️",
            > 0 and <= 2.5 => "🌤️",
            > 2.5 and <= 10 => "⛅",
            > 10 => "🌧️",
            _ => "❓"
        };
    }
}
