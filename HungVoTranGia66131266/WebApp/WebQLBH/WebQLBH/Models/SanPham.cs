using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace WebQLBH.Models
{
    public class SanPham
    {
        [Key]
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal DonGia { get; set; }
        public string AnhSP { get; set; }
        public string MoTaTT { get; set; }
        public string ThongTinCT { get; set; }
        public short MaLSP { get; set; }
        [ForeignKey("MaLSP")]
        public virtual LoaiSP LoaiSP { get; set; }
        public byte MaDVT { get; set; }
        [ForeignKey("MaDVT")]
        public virtual DonViTinh DonViTinh { get; set; }
    }
}
