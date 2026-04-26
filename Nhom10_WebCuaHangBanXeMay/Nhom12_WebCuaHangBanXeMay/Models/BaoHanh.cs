namespace Nhom12_WebCuaHangBanXeMay.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BaoHanh")]
    public partial class BaoHanh
    {
        [Key]
        public int MaBH { get; set; }

        public int? MaXe { get; set; }

        public int? MaKH { get; set; }

        [Column(TypeName = "date")]
        public DateTime? NgayMua { get; set; }

        public int? ThoiHan { get; set; }

        [StringLength(255)]
        public string GhiChu { get; set; }

        public virtual KhachHang KhachHang { get; set; }

        public virtual XeMay XeMay { get; set; }
    }
}
