using System.ComponentModel.DataAnnotations;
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
        public byte MaDVT { get; set; }
    }
}
