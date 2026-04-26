using System.Collections.Generic;

namespace Nhom12_WebCuaHangBanXeMay.Models
{
    public class OrderConfirmationViewModel
    {
        public DonHang DonHang { get; set; }
        public List<ChiTietDonHang> ChiTiets { get; set; }
    }
}