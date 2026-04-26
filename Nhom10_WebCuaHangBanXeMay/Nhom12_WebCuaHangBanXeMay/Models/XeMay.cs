namespace Nhom12_WebCuaHangBanXeMay.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("XeMay")]
    public partial class XeMay
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public XeMay()
        {
            BaoHanh = new HashSet<BaoHanh>();
            ChiTietDonHang = new HashSet<ChiTietDonHang>();
            ChiTietGioHang = new HashSet<ChiTietGioHang>();
        }

        [Key]
        public int MaXe { get; set; }

        [Required]
        [StringLength(100)]
        public string TenXe { get; set; }

        public decimal Gia { get; set; }

        public int? SoLuongTon { get; set; }

        [StringLength(50)]
        public string MauSac { get; set; }

        public int? DungTich { get; set; }

        [StringLength(255)]
        public string HinhAnh { get; set; }

        [StringLength(500)]
        public string MoTa { get; set; }

        public int? MaHang { get; set; }

        public int? MaLoaiXe { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BaoHanh> BaoHanh { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietDonHang> ChiTietDonHang { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietGioHang> ChiTietGioHang { get; set; }

        public virtual HangXe HangXe { get; set; }

        public virtual LoaiXe LoaiXe { get; set; }
    }
}
