using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

public class SelfCertificateController : Controller
{
	public IActionResult Index()
	{
		return View();
	}

	public IActionResult SelectType()
	{
		return View();
	}

	[HttpGet]
	public IActionResult CreateImport()
	{
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult CreateImport(string? _ = null)
	{
		TempData["SuccessMessage"] = "บันทึกคำขอ Self Certificate (แหล่งที่มาจากการนำเข้า) สำเร็จ";
		return RedirectToAction(nameof(Index));
	}

	[HttpGet]
	public IActionResult CreateAquaculture()
	{
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult CreateAquaculture(string? _ = null)
	{
		TempData["SuccessMessage"] = "บันทึกคำขอ Self Certificate (แหล่งที่มาจากการเพาะเลี้ยงในประเทศไทย) สำเร็จ";
		return RedirectToAction(nameof(Index));
	}

	[HttpGet]
	public IActionResult CreateDomesticTrade()
	{
		return View();
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public IActionResult CreateDomesticTrade(string? _ = null)
	{
		TempData["SuccessMessage"] = "บันทึกคำขอ Self Certificate (แหล่งที่มาจากการซื้อขายในประเทศไทย) สำเร็จ";
		return RedirectToAction(nameof(Index));
	}

	public IActionResult DraftRequest()
	{
		return View();
	}
}
