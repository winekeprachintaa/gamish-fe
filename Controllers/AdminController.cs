using FormAdminDashboard.Services;
using Microsoft.AspNetCore.Mvc;

namespace FormAdminDashboard.Controllers;

public class AdminController : Controller
{
    private readonly IFormService _formService;

    public AdminController(IFormService formService)
    {
        _formService = formService;
    }

    // GET: /Admin/Dashboard
    public IActionResult Dashboard()
    {
        var vm = _formService.GetDashboard();
        return View(vm);
    }

    // GET: /Admin/SearchRecent?keyword=...
    [HttpGet]
    public IActionResult SearchRecent(string keyword)
    {
        var data = _formService.SearchRecent(keyword);

        // return JSON for Kendo Grid
        return Json(data.Select(x => new
        {
            x.Id,
            Forms = x.Title,
            Responses = x.ResponseCount,
            Status = x.Status
        }));
    }

    public IActionResult Forms(string? status)
    {
        var forms = _formService.GetForms(status);

        ViewBag.Status = status; 
        return View(forms);
    }

    public IActionResult Responses()
    {
        var responses = _formService.GetRecentResponses();
        return View(responses);
    }

    public IActionResult CreateForm()
    {
        return View();
    }

}
