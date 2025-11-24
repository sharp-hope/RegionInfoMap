using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RegionInfoMap.Models;
using System.Diagnostics;

namespace RegionInfoMap.Controllers
{
    public class HomeController : Controller
    {
      
        public HomeController()
        {
        }

        public IActionResult Index()
        {
          
                return View();

        }
        public ActionResult GetInfo(string nameRegion)
        {
            string file_path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files\\data.json");
            string json = System.IO.File.ReadAllText(file_path);
            List<RegionData> regions = JsonConvert.DeserializeObject<List<RegionData>>(json);
         
            RegionData region = regions.FirstOrDefault(n=>n.Name==nameRegion);      
            if (region != null) 
            {
                string jsonStr = JsonConvert.SerializeObject(region.Categories);
                ViewBag.RegionInfo = jsonStr;
                return View(region);
            }
            else
            {
                return RedirectToAction("Index");
            }
            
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