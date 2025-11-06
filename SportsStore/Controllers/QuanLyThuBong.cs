using Microsoft.AspNetCore.Mvc;

namespace SportsStore.Controllers
{
    public class QuanLyThuBong : Controller
    {
        public IActionResult ThemThuBong()
        {
            return View();
        }
        public IActionResult DanhSach()
        {
            return View();
        }
        public IActionResult SuaTHongTin()
        {
            return View();
        }
    }
}
