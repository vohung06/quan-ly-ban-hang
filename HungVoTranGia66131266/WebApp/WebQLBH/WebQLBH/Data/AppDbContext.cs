using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using WebQLBH.Models;

namespace WebQLBH.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>opts): base(opts) { }

        //1. Lập trình các hàm thao tác trên bảng DonViTinh
        public DbSet<DonViTinh> DonViTinhs { get; set; }
        public List<DonViTinh> DonViTinh_DS()
        {
            return DonViTinhs.FromSqlRaw("EXEC DonViTinh_DS").ToList();
        }
        public DonViTinh? DonViTinh_CT(byte MaDVT)
        {
            var p = new[]
            {
                new SqlParameter("@MaDVT", MaDVT)
            };
            return DonViTinhs.FromSqlRaw("EXEC DonViTinh_CT @MaDVT", p).ToList().FirstOrDefault();
        }
        public int DonViTinh_Them(DonViTinh dvt)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonViTinh_Them";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenDVT", dvt.TenDVT));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int DonViTinh_Sua(DonViTinh dvt)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonViTinh_Sua";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDVT", dvt.MaDVT));
            cmd.Parameters.Add(new SqlParameter("@TenDVT", dvt.TenDVT));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int DonViTinh_Xoa(byte MaDVT)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonViTinh_Xoa";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDVT", MaDVT));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }


        //2. Lập trình các hàm thao tác trên bảng NhomSP
        public DbSet<NhomSP> NhomSPs { get; set; }
        public List<NhomSP> NhomSP_DS()
        {
            return NhomSPs.FromSqlRaw("EXEC NhomSP_DS").ToList();
        }
        public NhomSP? NhomSP_CT(byte MaNSP)
        {
            var p = new[]
            {
                new SqlParameter("@MaNSP", MaNSP)
            };
            return NhomSPs.FromSqlRaw("EXEC NhomSP_CT @MaNSP", p).ToList().FirstOrDefault();
        }
        public int NhomSP_Them(NhomSP nsp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhomSP_Them";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenNSP", nsp.TenNSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhomSP_Sua(NhomSP nsp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhomSP_Sua";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNSP", nsp.MaNSP));
            cmd.Parameters.Add(new SqlParameter("@TenNSP", nsp.TenNSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int NhomSP_Xoa(byte MaNSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhomSP_Xoa";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNSP", MaNSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }

        //3. Lập trình các hàm thao tác trên bảng LoaiSP
        public DbSet<LoaiSP> LoaiSPs { get; set; }
        public List<LoaiSP> LoaiSP_DS()
        {
            var dsLoaiSP = LoaiSPs.FromSqlRaw("EXEC LoaiSP_DS").ToList();
            foreach (var item in dsLoaiSP)
            {
                item.NhomSP = NhomSP_CT(item.MaNSP);
            }
            return dsLoaiSP;
        }
        public LoaiSP? LoaiSP_CT(short MaLSP)
        {
            var p = new[]
            {
                new SqlParameter("@MaLSP", MaLSP)
            };
            var loaiSP = LoaiSPs.FromSqlRaw("EXEC LoaiSP_CT @MaLSP", p).ToList().FirstOrDefault();
            loaiSP.NhomSP = NhomSP_CT(loaiSP.MaNSP);
            return loaiSP;
        }
        public int LoaiSP_Them(LoaiSP lsp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "LoaiSP_Them";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenLSP", lsp.TenLSP));
            cmd.Parameters.Add(new SqlParameter("@MaNSP", lsp.MaNSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int LoaiSP_Sua(LoaiSP lsp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "LoaiSP_Sua";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaLSP", lsp.MaLSP));
            cmd.Parameters.Add(new SqlParameter("@TenLSP", lsp.TenLSP));
            cmd.Parameters.Add(new SqlParameter("@MaNSP", lsp.MaNSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int LoaiSP_Xoa(short MaLSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "LoaiSP_Xoa";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaLSP", MaLSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }


        //4. Lập trình các hàm thao tác trên bảng SanPham
        public DbSet<SanPham> SanPhams { get; set; }
        public List<SanPham> SanPham_DS()
        {
            var dsSanPham = SanPhams.FromSqlRaw("EXEC SanPham_DS").ToList();
            foreach (var item in dsSanPham)
            {
                item.LoaiSP = LoaiSP_CT(item.MaLSP);
                item.DonViTinh = DonViTinh_CT(item.MaDVT);
            }
            return dsSanPham;
        }
        public SanPham? SanPham_CT(string MaSP)
        {
            var p = new[]
            {
                new SqlParameter("@MaSP", MaSP)
            };
            var sanPham = SanPhams.FromSqlRaw("EXEC SanPham_CT @MaSP", p).ToList().FirstOrDefault();
            sanPham.LoaiSP = LoaiSP_CT(sanPham.MaLSP);
            sanPham.DonViTinh = DonViTinh_CT(sanPham.MaDVT);
            return sanPham;
        }
        public int SanPham_Them(SanPham sp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SanPham_Them";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenSP", sp.TenSP));
            cmd.Parameters.Add(new SqlParameter("@DonGia", sp.DonGia));
            cmd.Parameters.Add(new SqlParameter("@AnhSP", sp.AnhSP));
            cmd.Parameters.Add(new SqlParameter("@MoTaTT", sp.MoTaTT));
            cmd.Parameters.Add(new SqlParameter("@ThongTinCT", sp.ThongTinCT));
            cmd.Parameters.Add(new SqlParameter("@MaLSP", sp.MaLSP));
            cmd.Parameters.Add(new SqlParameter("@MaDVT", sp.MaDVT));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int SanPham_Sua(SanPham sp)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SanPham_Sua";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaSP", sp.MaSP));
            cmd.Parameters.Add(new SqlParameter("@TenSP", sp.TenSP));
            cmd.Parameters.Add(new SqlParameter("@DonGia", sp.DonGia));
            cmd.Parameters.Add(new SqlParameter("@AnhSP", sp.AnhSP));
            cmd.Parameters.Add(new SqlParameter("@MoTaTT", sp.MoTaTT));
            cmd.Parameters.Add(new SqlParameter("@ThongTinCT", sp.ThongTinCT));
            cmd.Parameters.Add(new SqlParameter("@MaLSP", sp.MaLSP));
            cmd.Parameters.Add(new SqlParameter("@MaDVT", sp.MaDVT)); ;
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int SanPham_Xoa(string MaSP)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SanPham_Xoa";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaSP", MaSP));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }

        //5. Lập trình các hàm thao tác trên bảng Tinh
        public DbSet<Tinh> Tinhs { get; set; }
        public List<Tinh> Tinh_DS()
        {
            return Tinhs.FromSqlRaw("EXEC Tinh_DS").ToList();
        }
        public Tinh? Tinh_CT(byte MaTinh)
        {
            var p = new[]
            {
                new SqlParameter("@MaTinh", MaTinh)
            };
            return Tinhs.FromSqlRaw("EXEC Tinh_CT @MaTinh", p).ToList().FirstOrDefault();
        }
        public int Tinh_Them(Tinh t)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Tinh_Them";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenTinh", t.TenTinh));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int Tinh_Sua(Tinh t)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Tinh_Sua";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaTinh", t.MaTinh));
            cmd.Parameters.Add(new SqlParameter("@TenTinh", t.TenTinh));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int Tinh_Xoa(byte MaTinh)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Tinh_Xoa";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaTinh", MaTinh));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }

        internal object? DonViTinh_CT(string maSP)
        {
            throw new NotImplementedException();
        }
    }
}
