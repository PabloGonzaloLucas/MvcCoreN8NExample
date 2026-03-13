using Microsoft.AspNetCore.Mvc;
using MvcCoreN8NExample.Models;
using MvcCoreN8NExample.Services;
using System.Diagnostics;

namespace MvcCoreN8NExample.Controllers
{
    public class HomeController : Controller
    {
        private N8NService service;

        public HomeController(N8NService service)
        {
            this.service = service;
        }
        public IActionResult Index()
        {
            List<string> urlList = new List<string>();
            urlList.Add("https://store.steampowered.com/");
            urlList.Add("https://www.thomann.es/");
            urlList.Add("https://mangaplus.shueisha.co.jp/updates");
            urlList.Add("https://lolesports.com/en-US/");
            urlList.Add("https://zonatmo.com/");
            ViewBag.URLS = urlList;
            return View(urlList);
        }

        [HttpPost]
        public async Task<IActionResult> Index(string paginaWeb)
        {
            List<string> urlList = new List<string>();
            urlList.Add("https://store.steampowered.com/");
            urlList.Add("https://www.thomann.es/");
            urlList.Add("https://mangaplus.shueisha.co.jp/updates");
            urlList.Add("https://lolesports.com/en-US/");
            urlList.Add("https://zonatmo.com/");
            ViewBag.URLS = urlList;
            Response response = await this.service.Execute(paginaWeb);
            return View(response.Imagenes);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
