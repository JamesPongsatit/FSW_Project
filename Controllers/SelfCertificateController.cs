using AspnetCoreMvcFull.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers;

public class SelfCertificateController : Controller
{
  public IActionResult Index()
  {
    return View(SelfCertificateMockupFactory.BuildList());
  }

  public IActionResult SelectType()
  {
    return View(SelfCertificateMockupFactory.SourceTypes());
  }

  [HttpGet]
  public IActionResult CreateImport()
  {
    return View("Create", SelfCertificateMockupFactory.BuildCreate("import"));
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public IActionResult CreateImport(string? requestAction = null)
  {
    return HandleCreateSubmit("SC-IMP-2026-000128", requestAction, "วัตถุดิบจากการนำเข้า");
  }

  [HttpGet]
  public IActionResult CreateAquaculture()
  {
    return View("Create", SelfCertificateMockupFactory.BuildCreate("aquaculture"));
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public IActionResult CreateAquaculture(string? requestAction = null)
  {
    return HandleCreateSubmit("SC-AQUA-2026-000041", requestAction, "เพาะเลี้ยงในประเทศไทย");
  }

  [HttpGet]
  public IActionResult CreateDomesticTrade()
  {
    return View("Create", SelfCertificateMockupFactory.BuildCreate("domestic-trade"));
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public IActionResult CreateDomesticTrade(string? requestAction = null)
  {
    return HandleCreateSubmit("SC-DOM-2026-000056", requestAction, "ซื้อขายในประเทศไทย");
  }

  [HttpGet]
  public IActionResult CreateThaiMarineCatch()
  {
    return View("Create", SelfCertificateMockupFactory.BuildCreate("thai-marine-catch"));
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public IActionResult CreateThaiMarineCatch(string? requestAction = null)
  {
    return HandleCreateSubmit("SC-MAR-2026-000019", requestAction, "ทำประมงโดยเรือประมงไทย (ทะเล)");
  }

  [HttpGet]
  public IActionResult CreateThaiInlandCatch()
  {
    return View("Create", SelfCertificateMockupFactory.BuildCreate("thai-inland-catch"));
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public IActionResult CreateThaiInlandCatch(string? requestAction = null)
  {
    return HandleCreateSubmit("SC-INL-2026-000012", requestAction, "ทำประมงน้ำจืด/ไม่ใช้เครื่องมือประมง");
  }

  public IActionResult DraftRequest()
  {
    return View("Index", SelfCertificateMockupFactory.BuildList());
  }

  public IActionResult RequestMonitor(string? requestNo = null)
  {
    return View(SelfCertificateMockupFactory.BuildMonitor(requestNo));
  }

  public IActionResult OfficerReview(string? requestNo = null)
  {
    return View(SelfCertificateMockupFactory.BuildOfficerReview(requestNo));
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public IActionResult OfficerDecision(string requestNo, string decision)
  {
    TempData["SuccessMessage"] = decision switch
    {
      "approve" => $"อนุมัติคำขอ {requestNo} และออก Self Certificate PDF/A-3 พร้อมตัดน้ำหนักแล้ว (โหมดจำลอง)",
      "correction" => $"แจ้งแก้ไขคำขอ {requestNo} กลับไปยังผู้ประกอบการแล้ว (โหมดจำลอง)",
      "reject" => $"ไม่อนุมัติคำขอ {requestNo} พร้อมบันทึกเหตุผลแล้ว (โหมดจำลอง)",
      _ => $"บันทึกผลการตรวจคำขอ {requestNo} แล้ว (โหมดจำลอง)"
    };

    return RedirectToAction(nameof(OfficerReview), new { requestNo });
  }

  public IActionResult Amendment(string? requestNo = null)
  {
    return View("ChangeRequest", SelfCertificateMockupFactory.BuildChange("amend", requestNo));
  }

  public IActionResult CancelCertificate(string? requestNo = null)
  {
    return View("ChangeRequest", SelfCertificateMockupFactory.BuildChange("cancel", requestNo));
  }

  public IActionResult ReturnWeight(string? requestNo = null)
  {
    return View("ChangeRequest", SelfCertificateMockupFactory.BuildChange("return", requestNo));
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public IActionResult SubmitChange(string mode, string requestNo)
  {
    TempData["SuccessMessage"] = mode switch
    {
      "return" => $"บันทึกคำขอคืนน้ำหนักสำหรับ {requestNo} แล้ว (โหมดจำลอง)",
      "cancel" => $"บันทึกคำขอยกเลิกหนังสือรับรองสำหรับ {requestNo} แล้ว (โหมดจำลอง)",
      _ => $"บันทึกคำขอเปลี่ยนแปลงหนังสือรับรองสำหรับ {requestNo} แล้ว (โหมดจำลอง)"
    };

    return RedirectToAction(nameof(Index));
  }

  public IActionResult PreviewPdf(string? requestNo = null)
  {
    return View(SelfCertificateMockupFactory.BuildMonitor(requestNo).Request);
  }

  private IActionResult HandleCreateSubmit(string requestNo, string? requestAction, string sourceName)
  {
    if (requestAction == "save-draft")
    {
      TempData["SuccessMessage"] = $"บันทึกร่างคำขอ Self Certificate ({sourceName}) สำเร็จ (โหมดจำลอง)";
      return RedirectToAction(nameof(Index));
    }

    TempData["SuccessMessage"] = $"ยื่นคำขอ Self Certificate ({sourceName}) พร้อมลงลายมือชื่ออิเล็กทรอนิกส์สำเร็จ (โหมดจำลอง)";
    return RedirectToAction(nameof(RequestMonitor), new { requestNo });
  }
}
