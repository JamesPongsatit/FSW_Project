using Microsoft.AspNetCore.Mvc;
using AspnetCoreMvcFull.Models;

namespace AspnetCoreMvcFull.Controllers;

public class CertificationController : Controller
{
  private readonly IWebHostEnvironment _env;

  public CertificationController(IWebHostEnvironment env)
  {
    _env = env;
  }

  public IActionResult Index()
  {
    return View();
  }

  public IActionResult Create()
  {
    return View();
  }

  public IActionResult CreateProcessing()
  {
    return View();
  }

  public IActionResult CreateDeclaration()
  {
    return View();
  }

}
