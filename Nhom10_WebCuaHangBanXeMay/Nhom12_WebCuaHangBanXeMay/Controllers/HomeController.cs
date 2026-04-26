using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nhom12_WebCuaHangBanXeMay.Models;
using System.Data.Entity;
using System.IO;
using System.Net;

namespace Nhom12_WebCuaHangBanXeMay.Controllers
{
    public class HomeController : Controller
    {
        QL_CuaHangBanXeMay data = new QL_CuaHangBanXeMay();

        public ActionResult Index()
        {
            List<XeMay> dsXe = data.XeMay.ToList();
            return View(dsXe);
        }

        public ActionResult DSMenu_LoaiXe()
        {
            List<LoaiXe> dsLoai = data.LoaiXe.ToList();
            return PartialView(dsLoai);
        }

        public ActionResult DSMenu_HangXe()
        {
            List<HangXe> dsHang = data.HangXe.ToList();
            return PartialView(dsHang);
        }

        public ActionResult HTSP_TheoLoai(int id)
        {
            List<XeMay> dsXe = data.XeMay.Where(x => x.MaLoaiXe == id).ToList();
            return View("Index", dsXe);
        }

        public ActionResult HTSP_TheoHang(int id)
        {
            List<XeMay> dsXe = data.XeMay.Where(x => x.MaHang == id).ToList();
            return View("Index", dsXe);
        }

        public ActionResult XemChiTietXe(int id)
        {
            var xe = data.XeMay
                .Include("HangXe")
                .Include("LoaiXe")
                .SingleOrDefault(item => item.MaXe == id);

            if (xe == null) return HttpNotFound();

            var related = data.XeMay
                .Include("HangXe")
                .Include("LoaiXe")
                .Where(r => r.MaXe != id &&
                           (r.MaLoaiXe == xe.MaLoaiXe || r.MaHang == xe.MaHang))
                .OrderBy(r => r.MaXe)
                .Take(4)
                .ToList();

            ViewBag.Related = related;
            return View(xe);
        }

        public ActionResult TimKiemTheoTen(string keyword)
        {
            List<XeMay> ketQuaTimKiem;

            if (string.IsNullOrWhiteSpace(keyword))
            {
                ketQuaTimKiem = data.XeMay.ToList();
                ViewBag.TieuDeTrang = "Tất cả sản phẩm";
            }
            else
            {
                ketQuaTimKiem = data.XeMay
                    .Where(x => x.TenXe.Contains(keyword))
                    .ToList();
                ViewBag.TieuDeTrang = "Kết quả tìm kiếm cho: '" + keyword + "'";
            }

            if (ketQuaTimKiem.Count == 0 && !string.IsNullOrWhiteSpace(keyword))
            {
                ViewBag.ThongBao = "Không tìm thấy sản phẩm nào phù hợp với từ khóa '" + keyword + "'.";
            }

            return View("Index", ketQuaTimKiem);
        }

        public ActionResult LocVaSapXep(string loai)
        {
            var ds = data.XeMay.ToList();

            switch (loai)
            {
                case "thap":
                    ds = ds.OrderBy(x => x.Gia).ToList();
                    ViewBag.TieuDe = "Giá thấp đến cao";
                    break;

                case "cao":
                    ds = ds.OrderByDescending(x => x.Gia).ToList();
                    ViewBag.TieuDe = "Giá cao đến thấp";
                    break;

                case "125":
                    ds = ds.Where(x => x.DungTich > 125).ToList();
                    ViewBag.TieuDe = "Xe 125cc";
                    break;

                case "150":
                    ds = ds.Where(x => x.DungTich <= 150).ToList();
                    ViewBag.TieuDe = "Xe 150cc";
                    break;

                default:
                    ViewBag.TieuDe = "Tất cả sản phẩm";
                    break;
            }

            return View("Index", ds);
        }

        private GioHang LayGioHang()
        {
            int? maGH = Session["GuestCartID"] as int?;

            if (maGH == null)
            {
                var gioMoi = new GioHang
                {
                    MaKH = null,
                    NgayTao = DateTime.Now
                };
                data.GioHang.Add(gioMoi);
                data.SaveChanges();

                Session["GuestCartID"] = gioMoi.MaGH;
                return gioMoi;
            }

            var gio = data.GioHang.Find(maGH);
            if (gio == null)
            {
                Session.Remove("GuestCartID");
                return LayGioHang();
            }

            return gio;
        }

        public ActionResult GioHang()
        {
            var gio = LayGioHang();
            var ds = gio.ChiTietGioHang.ToList();

            ViewBag.TongTien = ds.Sum(x => x.SoLuong.GetValueOrDefault() * x.XeMay.Gia);
            ViewBag.SoLuongSP = ds.Sum(x => x.SoLuong.GetValueOrDefault());

            return View(ds);
        }

        public ActionResult ThemVaoGio(int id, int sl = 1)
        {
            var xe = data.XeMay.Find(id);
            if (xe == null) return HttpNotFound();

            var gio = LayGioHang();
            var ct = gio.ChiTietGioHang.FirstOrDefault(c => c.MaXe == id);

            if (ct == null)
            {
                ct = new ChiTietGioHang
                {
                    MaGH = gio.MaGH,
                    MaXe = id,
                    SoLuong = sl
                };
                data.ChiTietGioHang.Add(ct);
            }
            else
            {
                ct.SoLuong += sl;
            }

            data.SaveChanges();

            TempData["Msg"] = "Đã thêm " + xe.TenXe + " × " + sl + " vào giỏ hàng!";
            return RedirectToAction("Index");
        }

        public ActionResult XoaKhoiGio(int maXe)
        {
            var gio = LayGioHang();
            var ct = gio.ChiTietGioHang.FirstOrDefault(c => c.MaXe == maXe);

            if (ct != null)
            {
                data.ChiTietGioHang.Remove(ct);
                data.SaveChanges();
            }

            return RedirectToAction("GioHang");
        }

        [HttpPost]
        public ActionResult CapNhatGio(int maXe, int soLuong)
        {
            if (soLuong < 1) soLuong = 1;

            var gio = LayGioHang();
            var ct = gio.ChiTietGioHang.FirstOrDefault(c => c.MaXe == maXe);

            if (ct != null)
            {
                ct.SoLuong = soLuong;
                data.SaveChanges();
            }

            return RedirectToAction("GioHang");
        }

        public ActionResult XoaGioHang()
        {
            var gio = LayGioHang();
            data.ChiTietGioHang.RemoveRange(gio.ChiTietGioHang);
            data.SaveChanges();
            return RedirectToAction("GioHang");
        }

        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrWhiteSpace(matKhau))
            {
                ViewBag.ThongBao = "Vui lòng nhập đầy đủ thông tin!";
                return View();
            }

            tenDangNhap = tenDangNhap.Trim();
            matKhau = matKhau.Trim();

            var taiKhoan = data.TaiKhoan
                .FirstOrDefault(t => t.TenDangNhap.ToLower() == tenDangNhap.ToLower());

            if (taiKhoan == null || taiKhoan.MatKhau.Trim() != matKhau)
            {
                ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng!";
                return View();
            }

            var khachTuDb = data.KhachHang.FirstOrDefault(k => k.MaTK == taiKhoan.MaTK);

            KhachHang khach = khachTuDb ??
                new KhachHang { HoTen = taiKhoan.TenDangNhap, MaTK = taiKhoan.MaTK };

            Session["TaiKhoan"] = taiKhoan;
            Session["VaiTro"] = taiKhoan.VaiTro;
            Session["UserId"] = taiKhoan.MaTK;
            Session["UserName"] = taiKhoan.TenDangNhap;
            Session["DisplayName"] = khach.HoTen;
            Session["KhachHang"] = khach;

            Session["GuestCartID"] = null;

            return RedirectToAction("Index");
        }

        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangKy(KhachHang khach, string tenDangNhap, string matKhau)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ThongBao = "Dữ liệu không hợp lệ!";
                return View();
            }

            if (string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrWhiteSpace(matKhau))
            {
                ViewBag.ThongBao = "Vui lòng nhập tên đăng nhập và mật khẩu!";
                return View();
            }

            tenDangNhap = tenDangNhap.Trim();

            var existTk = data.TaiKhoan
                .FirstOrDefault(t => t.TenDangNhap.ToLower() == tenDangNhap.ToLower());

            if (existTk != null)
            {
                ViewBag.ThongBao = "Tên đăng nhập đã được sử dụng!";
                return View();
            }

            if (!string.IsNullOrWhiteSpace(khach.Email))
            {
                var kt = data.KhachHang.FirstOrDefault(k => k.Email == khach.Email);
                if (kt != null)
                {
                    ViewBag.ThongBao = "Email đã được đăng ký!";
                    return View();
                }
            }

            var tk = new TaiKhoan
            {
                TenDangNhap = tenDangNhap,
                MatKhau = matKhau,
                VaiTro = "KhachHang",
                NgayTao = DateTime.Now
            };

            data.TaiKhoan.Add(tk);
            data.SaveChanges();

            khach.MaTK = tk.MaTK;
            data.KhachHang.Add(khach);
            data.SaveChanges();

            Session["TaiKhoan"] = tk;
            Session["VaiTro"] = tk.VaiTro;
            Session["UserId"] = tk.MaTK;
            Session["UserName"] = tk.TenDangNhap;
            Session["DisplayName"] = khach.HoTen;
            Session["KhachHang"] = khach;

            return RedirectToAction("Index");
        }

        public ActionResult DangXuat()
        {
            Session.Clear();
            return RedirectToAction("Index");
        }

        public ActionResult DatHang()
        {
            if (Session["KhachHang"] == null)
            {
                TempData["Error"] = "Vui lòng đăng nhập để đặt hàng!";
                return RedirectToAction("DangNhap");
            }

            var gio = LayGioHang();
            var ds = gio.ChiTietGioHang.ToList();

            if (ds.Count == 0)
            {
                TempData["Error"] = "Giỏ hàng trống!";
                return RedirectToAction("GioHang");
            }

            ViewBag.TongTien = ds.Sum(x => x.SoLuong * x.XeMay.Gia);
            return View(ds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DatHang(string DiaChiGiaoHang, string DienThoai, string GhiChu = "")
        {
            if (Session["KhachHang"] == null)
                return RedirectToAction("DangNhap");

            if (string.IsNullOrWhiteSpace(DiaChiGiaoHang) ||
                string.IsNullOrWhiteSpace(DienThoai))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ địa chỉ và số điện thoại!";
                return RedirectToAction("DatHang");
            }

            var khach = Session["KhachHang"] as KhachHang;
            var gio = LayGioHang();
            var ds = gio.ChiTietGioHang.ToList();

            var don = new DonHang
            {
                MaKH = khach.MaKH,
                NgayDat = DateTime.Now,
                TongTien = ds.Sum(x => x.SoLuong * x.XeMay.Gia),
                TrangThai = "Chờ xử lý",
                DiaChiGiaoHang = DiaChiGiaoHang
            };

            data.DonHang.Add(don);
            data.SaveChanges();

            var ctList = new List<ChiTietDonHang>();

            foreach (var item in ds)
            {
                var ct = new ChiTietDonHang
                {
                    MaDH = don.MaDH,
                    MaXe = item.MaXe,
                    SoLuong = item.SoLuong,
                    DonGia = item.XeMay.Gia
                };

                data.ChiTietDonHang.Add(ct);
                ctList.Add(ct);
            }

            data.ChiTietGioHang.RemoveRange(ds);
            data.SaveChanges();

            TempData["Success"] =
                "Đặt hàng thành công! Mã đơn hàng: DH" + don.MaDH.ToString("0000") +
                ". Chúng tôi sẽ liên hệ sớm!";

            var vm = new OrderConfirmationViewModel
            {
                DonHang = don,
                ChiTiets = ctList
            };

            return View("Confirmation", vm);
        }

        public ActionResult MyOrders()
        {
            var khach = Session["KhachHang"] as KhachHang;
            if (khach == null)
            {
                TempData["Error"] = "Vui lòng đăng nhập!";
                return RedirectToAction("DangNhap");
            }

            var ds = data.DonHang
                .Where(d => d.MaKH == khach.MaKH)
                .OrderByDescending(d => d.NgayDat)
                .ToList();

            return View(ds);
        }

        public ActionResult OrderDetails(int id)
        {
            var khach = Session["KhachHang"] as KhachHang;

            if (khach == null)
            {
                TempData["Error"] = "Vui lòng đăng nhập!";
                return RedirectToAction("DangNhap");
            }

            var don = data.DonHang
                .Include("ChiTietDonHang.XeMay")
                .SingleOrDefault(d => d.MaDH == id);

            if (don == null) return HttpNotFound();
            if (don.MaKH != khach.MaKH) return new HttpStatusCodeResult(403);

            var vm = new OrderConfirmationViewModel
            {
                DonHang = don,
                ChiTiets = don.ChiTietDonHang.ToList()
            };

            return View("Confirmation", vm);
        }

        public ActionResult Contact()
        {
            Response.ContentEncoding = System.Text.Encoding.UTF8;
            Response.Charset = "utf-8";

            return View(new ContactFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(ContactFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TempData["Success"] = "Cảm ơn bạn đã liên hệ với chúng tôi.";
            return RedirectToAction("Contact");
        }

        // ---------- ADMIN ----------

        public ActionResult AdminProducts()
        {
            if ((Session["VaiTro"] as string) != "Admin")
                return RedirectToAction("DangNhap");

            var ds = data.XeMay.Include("HangXe").Include("LoaiXe").ToList();
            return View("~/Views/Admin/Index.cshtml", ds);
        }

        public ActionResult CreateXe()
        {
            if ((Session["VaiTro"] as string) != "Admin")
                return RedirectToAction("DangNhap");

            ViewBag.HangXe = new SelectList(data.HangXe, "MaHang", "TenHang");
            ViewBag.LoaiXe = new SelectList(data.LoaiXe, "MaLoaiXe", "TenLoaiXe");
            return View("~/Views/Admin/Create.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateXe(XeMay xe, HttpPostedFileBase imageFile)
        {
            if ((Session["VaiTro"] as string) != "Admin")
                return RedirectToAction("DangNhap");

            int maHang, maLoai;

            if (int.TryParse(Request.Form["MaHang"], out maHang))
                xe.MaHang = maHang;

            if (int.TryParse(Request.Form["MaLoaiXe"], out maLoai))
                xe.MaLoaiXe = maLoai;

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.ContentLength > 0)
                    {
                        var fileName = Path.GetFileName(imageFile.FileName);
                        var path = Path.Combine(Server.MapPath("~/Content/Images"), fileName);
                        imageFile.SaveAs(path);
                        xe.HinhAnh = fileName;
                    }
                    else
                    {
                        xe.HinhAnh = "no-image.png";
                    }

                    data.XeMay.Add(xe);
                    data.SaveChanges();

                    TempData["Success"] = "Thêm sản phẩm thành công!";
                    return RedirectToAction("AdminProducts");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Lỗi khi lưu: " + ex.Message;
                }
            }

            ViewBag.HangXe = new SelectList(data.HangXe, "MaHang", "TenHang", xe.MaHang);
            ViewBag.LoaiXe = new SelectList(data.LoaiXe, "MaLoaiXe", "TenLoaiXe", xe.MaLoaiXe);

            return View("~/Views/Admin/Create.cshtml", xe);
        }

        public ActionResult EditXe(int id)
        {
            if ((Session["VaiTro"] as string) != "Admin")
                return RedirectToAction("DangNhap");

            var xe = data.XeMay.Find(id);
            if (xe == null) return HttpNotFound();

            ViewBag.HangXe = new SelectList(data.HangXe, "MaHang", "TenHang", xe.MaHang);
            ViewBag.LoaiXe = new SelectList(data.LoaiXe, "MaLoaiXe", "TenLoaiXe", xe.MaLoaiXe);

            return View("~/Views/Admin/Edit.cshtml", xe);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditXe(XeMay model, HttpPostedFileBase imageFile)
        {
            if ((Session["VaiTro"] as string) != "Admin")
                return RedirectToAction("DangNhap");

            if (ModelState.IsValid)
            {
                var xe = data.XeMay.Find(model.MaXe);
                if (xe == null) return HttpNotFound();

                xe.TenXe = model.TenXe;
                xe.Gia = model.Gia;
                xe.SoLuongTon = model.SoLuongTon;
                xe.MauSac = model.MauSac;
                xe.DungTich = model.DungTich;
                xe.MoTa = model.MoTa;
                xe.MaHang = model.MaHang;
                xe.MaLoaiXe = model.MaLoaiXe;

                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(imageFile.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/Images"), fileName);
                    imageFile.SaveAs(path);
                    xe.HinhAnh = fileName;
                }

                data.SaveChanges();
                return RedirectToAction("AdminProducts");
            }

            ViewBag.HangXe = new SelectList(data.HangXe, "MaHang", "TenHang", model.MaHang);
            ViewBag.LoaiXe = new SelectList(data.LoaiXe, "MaLoaiXe", "TenLoaiXe", model.MaLoaiXe);
            return View("~/Views/Admin/Edit.cshtml", model);
        }

        public ActionResult DeleteXe(int id)
        {
            if ((Session["VaiTro"] as string) != "Admin")
                return RedirectToAction("DangNhap");

            var xe = data.XeMay.Find(id);
            if (xe == null) return HttpNotFound();

            return View("~/Views/Admin/Delete.cshtml", xe);
        }

        [HttpPost, ActionName("DeleteXe")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteXeConfirmed(int id)
        {
            var xe = data.XeMay.Find(id);
            if (xe == null) return HttpNotFound();

            using (var tran = data.Database.BeginTransaction())
            {
                try
                {
                    var carts = data.ChiTietGioHang.Where(c => c.MaXe == id).ToList();
                    if (carts.Count > 0)
                        data.ChiTietGioHang.RemoveRange(carts);

                    var orderDetails = data.ChiTietDonHang.Where(c => c.MaXe == id).ToList();
                    if (orderDetails.Count > 0)
                        data.ChiTietDonHang.RemoveRange(orderDetails);

                    data.XeMay.Remove(xe);
                    data.SaveChanges();

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    TempData["Error"] = "Không thể xóa sản phẩm";
                }
            }

            return RedirectToAction("AdminProducts");
        }

        public ActionResult AdminRevenue(int months = 6)
        {
            if ((Session["VaiTro"] as string) != "Admin")
                return RedirectToAction("DangNhap");

            var orders = data.DonHang.ToList();

            decimal totalRevenue = orders.Sum(o => (decimal?)o.TongTien) ?? 0;
            int orderCount = orders.Count;

            DateTime now = DateTime.Now;
            DateTime start = now.AddMonths(-months + 1);

            var revenueByMonth = new List<RevenueByMonthItem>();

            for (int m = 0; m < months; m++)
            {
                DateTime monthStart = start.AddMonths(m);
                DateTime monthEnd = monthStart.AddMonths(1);

                decimal rev = data.DonHang
                    .Where(d => d.NgayDat >= monthStart && d.NgayDat < monthEnd)
                    .Sum(d => (decimal?)d.TongTien) ?? 0;

                revenueByMonth.Add(new RevenueByMonthItem
                {
                    MonthLabel = monthStart.ToString("MM/yyyy"),
                    Revenue = rev
                });
            }

            var topProducts = data.ChiTietDonHang
                .GroupBy(ct => ct.MaXe)
                .Select(g => new TopProductViewModel
                {
                    MaXe = g.Key,
                    Quantity = g.Sum(x => (int?)x.SoLuong) ?? 0,
                    Revenue = g.Sum(x => (decimal?)(x.DonGia * x.SoLuong)) ?? 0
                })
                .OrderByDescending(x => x.Revenue)
                .Take(10)
                .ToList();

            foreach (var p in topProducts)
            {
                var prod = data.XeMay.Find(p.MaXe);
                if (prod != null)
                {
                    p.TenXe = prod.TenXe;
                    p.HinhAnh = prod.HinhAnh;
                }
            }

            var vm = new RevenueViewModel
            {
                TotalRevenue = totalRevenue,
                OrderCount = orderCount,
                RevenueByMonth = revenueByMonth,
                TopProducts = topProducts
            };

            return View("~/Views/Admin/Revenue.cshtml", vm);
        }
    }
}
