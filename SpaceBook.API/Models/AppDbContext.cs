using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace SpaceBook.API.Models
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<TbCaidat> TbCaidats { get; set; } = null!;
        public virtual DbSet<TbLichdat> TbLichdats { get; set; } = null!;
        public virtual DbSet<TbLichsuduyet> TbLichsuduyets { get; set; } = null!;
        public virtual DbSet<TbLoaiphong> TbLoaiphongs { get; set; } = null!;
        public virtual DbSet<TbNguoidung> TbNguoidungs { get; set; } = null!;
        public virtual DbSet<TbPhong> TbPhongs { get; set; } = null!;
        public virtual DbSet<TbPhongThietbi> TbPhongThietbis { get; set; } = null!;
        public virtual DbSet<TbThietbi> TbThietbis { get; set; } = null!;
        public virtual DbSet<TbThongbao> TbThongbaos { get; set; } = null!;
        public virtual DbSet<TbToanha> TbToanhas { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TbCaidat>(entity =>
            {
                entity.HasKey(e => e.MaCaiDat)
                    .HasName("PK__tbCAIDAT__E46762359F12D1A0");

                entity.ToTable("tbCAIDAT");

                entity.Property(e => e.GioDongCua).HasColumnType("time(0)");

                entity.Property(e => e.GioMoCua).HasColumnType("time(0)");
            });

            modelBuilder.Entity<TbLichdat>(entity =>
            {
                entity.HasKey(e => e.MaLich)
                    .HasName("PK__tbLICHDA__728A9AE9906CFDC3");

                entity.ToTable("tbLICHDAT");

                entity.HasIndex(e => new { e.MaNd, e.ThoiGianBatDau }, "IX_Lich_Nguoi_Ngay");

                entity.HasIndex(e => new { e.MaPhong, e.ThoiGianBatDau, e.ThoiGianKetThuc }, "IX_Lich_Phong_ThoiGian");

                entity.HasIndex(e => new { e.TrangThai, e.NgayTao }, "IX_Lich_TrangThai");

                entity.Property(e => e.GhiChu).HasMaxLength(1000);

                entity.Property(e => e.LyDoTuChoi).HasMaxLength(1000);

                entity.Property(e => e.MaNd).HasColumnName("MaND");

                entity.Property(e => e.MucDich).HasMaxLength(500);

                entity.Property(e => e.NgayTao)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.ThoiGianBatDau).HasPrecision(0);

                entity.Property(e => e.ThoiGianKetThuc).HasPrecision(0);

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('ChoDuyet')");

                entity.HasOne(d => d.MaNdNavigation)
                    .WithMany(p => p.TbLichdats)
                    .HasForeignKey(d => d.MaNd)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__tbLICHDAT__MaND__628FA481");

                entity.HasOne(d => d.MaPhongNavigation)
                    .WithMany(p => p.TbLichdats)
                    .HasForeignKey(d => d.MaPhong)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__tbLICHDAT__MaPho__619B8048");
            });

            modelBuilder.Entity<TbLichsuduyet>(entity =>
            {
                entity.HasKey(e => e.MaLog)
                    .HasName("PK__tbLICHSU__3B98D24A9E2DE121");

                entity.ToTable("tbLICHSUDUYET");

                entity.HasIndex(e => e.MaAdmin, "IX_Log_Admin");

                entity.HasIndex(e => new { e.MaLich, e.ThoiGianDuyet }, "IX_Log_Lich");

                entity.Property(e => e.GhiChu).HasMaxLength(1000);

                entity.Property(e => e.HanhDong)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ThoiGianDuyet)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.HasOne(d => d.MaAdminNavigation)
                    .WithMany(p => p.TbLichsuduyets)
                    .HasForeignKey(d => d.MaAdmin)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__tbLICHSUD__MaAdm__6B24EA82");

                entity.HasOne(d => d.MaLichNavigation)
                    .WithMany(p => p.TbLichsuduyets)
                    .HasForeignKey(d => d.MaLich)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__tbLICHSUD__MaLic__6A30C649");
            });

            modelBuilder.Entity<TbLoaiphong>(entity =>
            {
                entity.HasKey(e => e.MaLoai)
                    .HasName("PK__tbLOAIPH__730A5759E781008A");

                entity.ToTable("tbLOAIPHONG");

                entity.HasIndex(e => e.KyHieu, "UQ__tbLOAIPH__1AC4F8FAE0A342D1")
                    .IsUnique();

                entity.Property(e => e.KyHieu).HasMaxLength(30);

                entity.Property(e => e.MoTa).HasMaxLength(500);

                entity.Property(e => e.TenLoai).HasMaxLength(100);

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('HoatDong')");
            });

            modelBuilder.Entity<TbNguoidung>(entity =>
            {
                entity.HasKey(e => e.MaNd)
                    .HasName("PK__tbNGUOID__2725D724969E981B");

                entity.ToTable("tbNGUOIDUNG");

                entity.HasIndex(e => e.Email, "UQ_ND_Email")
                    .IsUnique();

                entity.HasIndex(e => e.MaDinhDanh, "UX_ND_MaDinhDanh")
                    .IsUnique()
                    .HasFilter("([MaDinhDanh] IS NOT NULL)");

                entity.Property(e => e.MaNd).HasColumnName("MaND");

                entity.Property(e => e.DienThoai)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Email).HasMaxLength(256);

                entity.Property(e => e.MaDinhDanh).HasMaxLength(50);

                entity.Property(e => e.MatKhauHash)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.NgayTao)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.TenNd)
                    .HasMaxLength(150)
                    .HasColumnName("TenND");

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('HoatDong')");

                entity.Property(e => e.VaiTro)
                    .HasMaxLength(20)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TbPhong>(entity =>
            {
                entity.HasKey(e => e.MaPhong)
                    .HasName("PK__tbPHONG__20BD5E5B41BF7F62");

                entity.ToTable("tbPHONG");

                entity.HasIndex(e => e.MaLoai, "IX_Phong_Loai");

                entity.HasIndex(e => new { e.MaToa, e.MaLoai, e.TrangThai, e.SucChua }, "IX_Phong_Toa_Loai");

                entity.HasIndex(e => e.KyHieu, "UQ__tbPHONG__1AC4F8FA19F2E764")
                    .IsUnique();

                entity.Property(e => e.HinhAnhUrl).HasMaxLength(500);

                entity.Property(e => e.KyHieu).HasMaxLength(30);

                entity.Property(e => e.MoTa).HasMaxLength(1000);

                entity.Property(e => e.TenPhong).HasMaxLength(150);

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('HoatDong')");

                entity.HasOne(d => d.MaLoaiNavigation)
                    .WithMany(p => p.TbPhongs)
                    .HasForeignKey(d => d.MaLoai)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__tbPHONG__MaLoai__5165187F");

                entity.HasOne(d => d.MaToaNavigation)
                    .WithMany(p => p.TbPhongs)
                    .HasForeignKey(d => d.MaToa)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__tbPHONG__MaToa__5070F446");
            });

            modelBuilder.Entity<TbPhongThietbi>(entity =>
            {
                entity.HasKey(e => new { e.MaPhong, e.MaTb })
                    .HasName("PK_PHONG_THIETBI");

                entity.ToTable("tbPHONG_THIETBI");

                entity.HasIndex(e => new { e.MaTb, e.MaPhong }, "IX_PhongTB_ThietBi");

                entity.Property(e => e.MaTb).HasColumnName("MaTB");

                entity.HasOne(d => d.MaPhongNavigation)
                    .WithMany(p => p.TbPhongThietbis)
                    .HasForeignKey(d => d.MaPhong)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__tbPHONG_T__MaPho__5CD6CB2B");

                entity.HasOne(d => d.MaTbNavigation)
                    .WithMany(p => p.TbPhongThietbis)
                    .HasForeignKey(d => d.MaTb)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__tbPHONG_TH__MaTB__5DCAEF64");
            });

            modelBuilder.Entity<TbThietbi>(entity =>
            {
                entity.HasKey(e => e.MaTb)
                    .HasName("PK__tbTHIETB__2725006F9B21C661");

                entity.ToTable("tbTHIETBI");

                entity.HasIndex(e => e.KyHieu, "UQ__tbTHIETB__1AC4F8FA4B6EF1DE")
                    .IsUnique();

                entity.Property(e => e.MaTb).HasColumnName("MaTB");

                entity.Property(e => e.KyHieu).HasMaxLength(30);

                entity.Property(e => e.MoTa).HasMaxLength(500);

                entity.Property(e => e.TenTb)
                    .HasMaxLength(150)
                    .HasColumnName("TenTB");

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('HoatDong')");
            });

            modelBuilder.Entity<TbThongbao>(entity =>
            {
                entity.HasKey(e => e.MaTb)
                    .HasName("PK__tbTHONGB__2725006F8450E2AC");

                entity.ToTable("tbTHONGBAO");

                entity.HasIndex(e => e.MaLich, "IX_ThongBao_Lich");

                entity.HasIndex(e => new { e.MaNd, e.DaDoc, e.NgayTao }, "IX_ThongBao_Nguoi");

                entity.Property(e => e.MaTb).HasColumnName("MaTB");

                entity.Property(e => e.MaNd).HasColumnName("MaND");

                entity.Property(e => e.NgayTao)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysdatetime())");

                entity.Property(e => e.NoiDung).HasMaxLength(1000);

                entity.HasOne(d => d.MaLichNavigation)
                    .WithMany(p => p.TbThongbaos)
                    .HasForeignKey(d => d.MaLich)
                    .HasConstraintName("FK__tbTHONGBA__MaLic__70DDC3D8");

                entity.HasOne(d => d.MaNdNavigation)
                    .WithMany(p => p.TbThongbaos)
                    .HasForeignKey(d => d.MaNd)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__tbTHONGBAO__MaND__6FE99F9F");
            });

            modelBuilder.Entity<TbToanha>(entity =>
            {
                entity.HasKey(e => e.MaToa)
                    .HasName("PK__tbTOANHA__314934445C53BAD7");

                entity.ToTable("tbTOANHA");

                entity.HasIndex(e => e.KyHieu, "UQ__tbTOANHA__1AC4F8FA855C3351")
                    .IsUnique();

                entity.Property(e => e.DiaChi).HasMaxLength(300);

                entity.Property(e => e.KyHieu).HasMaxLength(30);

                entity.Property(e => e.TenToa).HasMaxLength(150);

                entity.Property(e => e.TrangThai)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('HoatDong')");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
