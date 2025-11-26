using AreTheyHere.Core.Entities;
using AreTheyHere.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace AreTheyHere.Infrastructure.Services
{
    public class UnifiNetworkService : INetworkService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<UnifiNetworkService> _logger;
        private string? _authToken;

        public UnifiNetworkService(HttpClient httpClient, IConfiguration configuration, ILogger<UnifiNetworkService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;

            //Base address from configuration - appsettings.json
            var unifiBaseUrl = _configuration["Unifi:BaseUrl"];
            if(!string.IsNullOrEmpty(unifiBaseUrl))
            {
                _httpClient.BaseAddress = new Uri(unifiBaseUrl);
            }
        }

        public async Task<List<NetworkDevice>> GetConnectedDevicesAsync()
        {
            try
            {
                await EnsureAuthenticatedAsync();

                var response = await _httpClient.GetAsync("/api/stamgr/active-clients"); // TODO Vad är rätt API address, vad är stamgr?
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var devices = JsonSerializer.Deserialize<List<UnifiDeviceResponse>>(content);

                return devices?.Select(d => new NetworkDevice
                {
                    MacAddress = d.Mac?.ToLower() ?? string.Empty,
                    IpAddress = d.Ip,
                    Hostname = d.Hostname,
                    FirstSeen = DateTimeOffset.FromUnixTimeSeconds(d.FirstSeen).DateTime,
                    LastSeen = DateTimeOffset.FromUnixTimeSeconds(d.LastSeen).DateTime,
                    IsConnected = true
                }).ToList() ?? new List<NetworkDevice>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching connected devices from Unifi");
                return [];
            }
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                await EnsureAuthenticatedAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private async Task EnsureAuthenticatedAsync()
        {
            if (!string.IsNullOrEmpty(_authToken))
                return;
            
            var loginData = new
            {
                username = _configuration["Unifi:Username"],
                password = _configuration["Unifi:Password"]
            };

            var json = JsonSerializer.Serialize(loginData);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/login", content);
            response.EnsureSuccessStatusCode();

            // Save token for future requests
            _authToken = "authenticated"; // Unifi uses cookie-based auth, so we just need to ensure login was successful
        }

        public class UnifiDeviceResponse
        {
            public string? Mac { get; set; }
            public string? Ip { get; set; }
            public string? Hostname { get; set; }
            public long FirstSeen { get; set; }
            public long LastSeen { get; set; }
        }
    }
}
