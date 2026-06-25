using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalBooking.Web.Controllers;

/// <summary>
/// Bảng điều khiển dành riêng cho Lễ tân.
/// </summary>
[Authorize(Roles = "Receptionist")]
public class ReceptionistController : Controller
{
    [HttpGet]
    public IActionResult Dashboard()
    {
        return View();
    }
}
