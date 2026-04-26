namespace Nhom12_WebCuaHangBanXeMay.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HangXe")]
    public partial class HangXe
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public HangXe()
        {
            XeMay = new HashSet<XeMay>();
        }

        [Key]
        public int MaHang { get; set; }

        [Required]
        [StringLength(100)]
        public string TenHang { get; set; }

        [StringLength(100)]
        public string QuocGia { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<XeMay> XeMay { get; set; }
    }
}
