using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KhoXayDung.Models
{
    public class DanhMucVatTu
    {
        public DanhMucVatTu()
        {
            VatTus = new HashSet<VatTu>();
        }

        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên danh mục không quá 100 ký tự")]
        [Display(Name = "Tên danh mục")]
        public string TenDanhMuc { get; set; }

        public virtual ICollection<VatTu> VatTus { get; set; }
    }
}