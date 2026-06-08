using Microsoft.AspNetCore.Mvc;
using AspnetCoreMvcFull.Models;

namespace AspnetCoreMvcFull.Controllers;

public class RegisterController : Controller
{
  private readonly IWebHostEnvironment _env;

  public RegisterController(IWebHostEnvironment env)
  {
    _env = env;
  }

  public IActionResult RegisterIndex()
  {
    return View();
  }

  public IActionResult RegisterForm()
  {
    return View();
  }

  public IActionResult HealthCertificateRequestIndex()
  {
    return View();
  }

  public IActionResult CreateHealthCertificate()
  {
    return View();
  }

  public IActionResult CreateDeclaration()
  {
    return View();
  }

}
