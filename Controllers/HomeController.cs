using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Runtime.ConstrainedExecution;
using System.Threading.Tasks;
namespace API.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _clientFactory;
        public HomeController(IConfiguration config, IHttpClientFactory
        clientFactory)
        {
            _config = config;
            _clientFactory = clientFactory;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Generate(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                ViewBag.Error = "Prompt likhiye bhai!";
                return View("Index");
            }
            var client = _clientFactory.CreateClient();
            string apiKey = _config["Pollinations:ApiKey"];
            string encoded = Uri.EscapeDataString(prompt);
            string url =
            $"https://gen.pollinations.ai/image/{encoded}?model=flux&key={apiKey}";
            try
            {
                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = $"Error: {response.StatusCode} - Rate limit hit hua ? (pk_ key se 1 per hour possible)";
                return View("Index");
                }
                byte[] bytes = await response.Content.ReadAsByteArrayAsync();
                string base64 = Convert.ToBase64String(bytes);
                ViewBag.Image = $"data:image/png;base64,{base64}";
                ViewBag.Prompt = prompt;
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Exception: " + ex.Message;
            }
            return View("Index");
        }
    }
}