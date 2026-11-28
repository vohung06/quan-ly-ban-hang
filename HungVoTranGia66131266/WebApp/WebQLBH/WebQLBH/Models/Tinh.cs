using System.ComponentModel.DataAnnotations;
namespace WebQLBH.Models
{
    public class Tinh
    {
        [Key]
        public byte MaTinh { get; set; }
        public string TenTinh { get; set; }
    }
}
