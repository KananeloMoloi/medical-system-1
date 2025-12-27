using Microsoft.AspNetCore.Mvc;

namespace WebApplicationMVC.Controllers
{
	public class LandingPageController : Controller
	{
		public async Task<IActionResult> LandingIndex()
		{
			return View();
		}
	}
}
