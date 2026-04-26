using System;
using System.Collections.Generic;

namespace Nhom12_WebCuaHangBanXeMay.Models
{
    public class TopProductViewModel
    {
        public int MaXe { get; set; }
        public string TenXe { get; set; }
        public decimal Revenue { get; set; }
        public int Quantity { get; set; }
        public string HinhAnh { get; set; }
    }

    public class RevenueByMonthItem
    {
        public string MonthLabel { get; set; }
        public decimal Revenue { get; set; }
    }

    public class RevenueViewModel
    {
        public decimal TotalRevenue { get; set; }
        public int OrderCount { get; set; }
        public List<RevenueByMonthItem> RevenueByMonth { get; set; }
        public List<TopProductViewModel> TopProducts { get; set; }
    }
}
