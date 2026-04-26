using System.Web.Mvc;

namespace Nhom12_WebCuaHangBanXeMay.Controllers
{
    public class AdminController : Controller
    {
        // Redirect to Home index to avoid missing view errors for /Admin
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Home");
        }
    }
}
