# PROJECT SOURCE CODE

## File: `Docs\TASK-01-schema.sql`
```sql
-- SQL Server; cháº¡y báº±ng SSMS/sqlcmd. KhÃ´ng thay Ä‘á»•i schema Ä‘Ã£ tá»“n táº¡i.
IF DB_ID(N'dbQUANLYPHONG') IS NULL
    CREATE DATABASE dbQUANLYPHONG;
GO
USE dbQUANLYPHONG;
GO
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
GO
-- Chá»‰ Ã¡p dá»¥ng cho CSDL má»›i, trÃ¡nh nháº§m script táº¡o má»›i vá»›i migration.
IF EXISTS (SELECT 1 FROM sys.tables WHERE schema_id = SCHEMA_ID(N'dbo') AND name IN
 (N'tbNGUOIDUNG',N'tbTOANHA',N'tbLOAIPHONG',N'tbPHONG',N'tbTHIETBI',N'tbPHONG_THIETBI',N'tbLICHDAT',N'tbLICHSUDUYET',N'tbTHONGBAO',N'tbCAIDAT'))
    THROW 50001, N'Schema Ä‘Ã£ tá»“n táº¡i má»™t pháº§n hoáº·c toÃ n bá»™; cáº§n kiá»ƒm tra/migration thá»§ cÃ´ng.', 1;
BEGIN TRANSACTION;
CREATE TABLE dbo.tbNGUOIDUNG (
 MaND int IDENTITY PRIMARY KEY, TenND nvarchar(150) NOT NULL, Email nvarchar(256) NOT NULL,
 MatKhauHash varchar(100) NOT NULL, VaiTro varchar(20) NOT NULL, TrangThai varchar(20) NOT NULL CONSTRAINT DF_ND_TrangThai DEFAULT 'HoatDong',
 DienThoai varchar(20) NULL, MaDinhDanh nvarchar(50) NULL, NgayTao datetime2(0) NOT NULL CONSTRAINT DF_ND_NgayTao DEFAULT SYSDATETIME(),
 CONSTRAINT UQ_ND_Email UNIQUE (Email), CONSTRAINT CK_ND_VaiTro CHECK (VaiTro IN ('Admin','GV','SV','Manager')),
 CONSTRAINT CK_ND_TrangThai CHECK (TrangThai IN ('HoatDong','Khoa'))
);
CREATE UNIQUE INDEX UX_ND_MaDinhDanh ON dbo.tbNGUOIDUNG(MaDinhDanh) WHERE MaDinhDanh IS NOT NULL;
CREATE TABLE dbo.tbTOANHA (
 MaToa int IDENTITY PRIMARY KEY, KyHieu nvarchar(30) NOT NULL UNIQUE, TenToa nvarchar(150) NOT NULL,
 DiaChi nvarchar(300) NULL, SoTang int NULL, TrangThai varchar(20) NOT NULL DEFAULT 'HoatDong',
 CONSTRAINT CK_Toa_SoTang CHECK (SoTang IS NULL OR SoTang > 0), CONSTRAINT CK_Toa_TrangThai CHECK (TrangThai IN ('HoatDong','TamNgung'))
);
CREATE TABLE dbo.tbLOAIPHONG (
 MaLoai int IDENTITY PRIMARY KEY, KyHieu nvarchar(30) NOT NULL UNIQUE, TenLoai nvarchar(100) NOT NULL,
 MoTa nvarchar(500) NULL, TrangThai varchar(20) NOT NULL DEFAULT 'HoatDong',
 CONSTRAINT CK_Loai_TrangThai CHECK (TrangThai IN ('HoatDong','TamNgung'))
);
CREATE TABLE dbo.tbPHONG (
 MaPhong int IDENTITY PRIMARY KEY, KyHieu nvarchar(30) NOT NULL UNIQUE, TenPhong nvarchar(150) NOT NULL,
 MaToa int NOT NULL REFERENCES dbo.tbTOANHA(MaToa), MaLoai int NOT NULL REFERENCES dbo.tbLOAIPHONG(MaLoai),
 Tang int NULL, SucChua int NOT NULL, MoTa nvarchar(1000) NULL, HinhAnhUrl nvarchar(500) NULL,
 TrangThai varchar(20) NOT NULL DEFAULT 'HoatDong',
 CONSTRAINT CK_Phong_SucChua CHECK (SucChua > 0), CONSTRAINT CK_Phong_Tang CHECK (Tang IS NULL OR Tang >= 0),
 CONSTRAINT CK_Phong_TrangThai CHECK (TrangThai IN ('HoatDong','BaoTri'))
);
CREATE INDEX IX_Phong_Toa_Loai ON dbo.tbPHONG(MaToa, MaLoai, TrangThai, SucChua);
CREATE INDEX IX_Phong_Loai ON dbo.tbPHONG(MaLoai);
CREATE TABLE dbo.tbTHIETBI (
 MaTB int IDENTITY PRIMARY KEY, KyHieu nvarchar(30) NOT NULL UNIQUE, TenTB nvarchar(150) NOT NULL,
 MoTa nvarchar(500) NULL, TrangThai varchar(20) NOT NULL DEFAULT 'HoatDong',
 CONSTRAINT CK_ThietBi_TrangThai CHECK (TrangThai IN ('HoatDong','TamNgung'))
);
CREATE TABLE dbo.tbPHONG_THIETBI (
 MaPhong int NOT NULL REFERENCES dbo.tbPHONG(MaPhong), MaTB int NOT NULL REFERENCES dbo.tbTHIETBI(MaTB),
 SoLuong int NOT NULL, CONSTRAINT PK_PHONG_THIETBI PRIMARY KEY (MaPhong, MaTB),
 CONSTRAINT CK_PhongTB_SoLuong CHECK (SoLuong > 0)
);
CREATE INDEX IX_PhongTB_ThietBi ON dbo.tbPHONG_THIETBI(MaTB, MaPhong);
CREATE TABLE dbo.tbLICHDAT (
 MaLich int IDENTITY PRIMARY KEY, MaPhong int NOT NULL REFERENCES dbo.tbPHONG(MaPhong), MaND int NOT NULL REFERENCES dbo.tbNGUOIDUNG(MaND),
 ThoiGianBatDau datetime2(0) NOT NULL, ThoiGianKetThuc datetime2(0) NOT NULL, SoNguoi int NOT NULL,
 MucDich nvarchar(500) NOT NULL, GhiChu nvarchar(1000) NULL, TrangThai varchar(20) NOT NULL DEFAULT 'ChoDuyet',
 LyDoTuChoi nvarchar(1000) NULL, NgayTao datetime2(0) NOT NULL DEFAULT SYSDATETIME(),
 CONSTRAINT CK_Lich_ThoiGian CHECK (ThoiGianBatDau < ThoiGianKetThuc),
 CONSTRAINT CK_Lich_SoNguoi CHECK (SoNguoi > 0), CONSTRAINT CK_Lich_TrangThai CHECK (TrangThai IN ('ChoDuyet','DaDuyet','TuChoi','Huy'))
);
CREATE INDEX IX_Lich_Phong_ThoiGian ON dbo.tbLICHDAT(MaPhong, ThoiGianBatDau, ThoiGianKetThuc) INCLUDE (TrangThai);
CREATE INDEX IX_Lich_Nguoi_Ngay ON dbo.tbLICHDAT(MaND, ThoiGianBatDau);
CREATE INDEX IX_Lich_TrangThai ON dbo.tbLICHDAT(TrangThai, NgayTao);
CREATE TABLE dbo.tbLICHSUDUYET (
 MaLog int IDENTITY PRIMARY KEY, MaLich int NOT NULL REFERENCES dbo.tbLICHDAT(MaLich),
 MaAdmin int NOT NULL REFERENCES dbo.tbNGUOIDUNG(MaND), ThoiGianDuyet datetime2(0) NOT NULL DEFAULT SYSDATETIME(),
 HanhDong varchar(20) NOT NULL, GhiChu nvarchar(1000) NULL, CONSTRAINT CK_Log_HanhDong CHECK (HanhDong IN ('Duyet','TuChoi'))
);
CREATE INDEX IX_Log_Lich ON dbo.tbLICHSUDUYET(MaLich, ThoiGianDuyet);
CREATE INDEX IX_Log_Admin ON dbo.tbLICHSUDUYET(MaAdmin);
CREATE TABLE dbo.tbTHONGBAO (
 MaTB int IDENTITY PRIMARY KEY, MaND int NOT NULL REFERENCES dbo.tbNGUOIDUNG(MaND), MaLich int NULL REFERENCES dbo.tbLICHDAT(MaLich),
 NoiDung nvarchar(1000) NOT NULL, DaDoc bit NOT NULL DEFAULT 0, NgayTao datetime2(0) NOT NULL DEFAULT SYSDATETIME()
);
CREATE INDEX IX_ThongBao_Nguoi ON dbo.tbTHONGBAO(MaND, DaDoc, NgayTao);
CREATE INDEX IX_ThongBao_Lich ON dbo.tbTHONGBAO(MaLich);
CREATE TABLE dbo.tbCAIDAT (
 MaCaiDat tinyint NOT NULL PRIMARY KEY CONSTRAINT CK_CaiDat_Singleton CHECK (MaCaiDat = 1),
 SoNgayDatTruocToiDa int NOT NULL, SoGioHuyTruoc int NOT NULL, GioMoCua time(0) NOT NULL, GioDongCua time(0) NOT NULL,
 GuiThongBaoDuyet bit NOT NULL,
 CONSTRAINT CK_CaiDat_Ngay CHECK (SoNgayDatTruocToiDa > 0), CONSTRAINT CK_CaiDat_Huy CHECK (SoGioHuyTruoc >= 0),
 CONSTRAINT CK_CaiDat_Gio CHECK (GioMoCua < GioDongCua)
);
COMMIT TRANSACTION;
GO

```

## File: `Docs\TASK-01-seed.sql`
```sql
-- Chá»‰ chÃ¨n dá»¯ liá»‡u cÃ²n thiáº¿u; khÃ´ng cáº­p nháº­t/xÃ³a dá»¯ liá»‡u hiá»‡n cÃ³.
USE dbQUANLYPHONG;
GO
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
BEGIN TRANSACTION;
INSERT dbo.tbTOANHA(KyHieu,TenToa,DiaChi,SoTang)
SELECT v.KyHieu,v.TenToa,v.DiaChi,v.SoTang FROM (VALUES
 (N'A',N'TÃ²a A',N'Khu giáº£ng Ä‘Æ°á»ng phÃ­a ÄÃ´ng',5),
 (N'B',N'TÃ²a B',N'Khu há»™i tháº£o trung tÃ¢m',4),
 (N'C',N'TÃ²a C',N'Khu thá»±c hÃ nh phÃ­a TÃ¢y',3)
) v(KyHieu,TenToa,DiaChi,SoTang) WHERE NOT EXISTS (SELECT 1 FROM dbo.tbTOANHA x WHERE x.KyHieu=v.KyHieu);
INSERT dbo.tbLOAIPHONG(KyHieu,TenLoai,MoTa)
SELECT v.KyHieu,v.TenLoai,v.MoTa FROM (VALUES
 (N'LP01',N'PhÃ²ng há»c',N'PhÃ²ng há»c tiÃªu chuáº©n'),(N'LP02',N'PhÃ²ng mÃ¡y tÃ­nh',N'Thá»±c hÃ nh cÃ´ng nghá»‡ thÃ´ng tin'),
 (N'LP03',N'PhÃ²ng há»™i tháº£o',N'Há»™i tháº£o vÃ  sinh hoáº¡t há»c thuáº­t')
) v(KyHieu,TenLoai,MoTa) WHERE NOT EXISTS (SELECT 1 FROM dbo.tbLOAIPHONG x WHERE x.KyHieu=v.KyHieu);
INSERT dbo.tbTHIETBI(KyHieu,TenTB,MoTa)
SELECT v.KyHieu,v.TenTB,v.MoTa FROM (VALUES
 (N'TB01',N'MÃ¡y chiáº¿u',N'Thiáº¿t bá»‹ trÃ¬nh chiáº¿u'),(N'TB02',N'MÃ¡y tÃ­nh',N'MÃ¡y tÃ­nh Ä‘á»ƒ bÃ n'),
 (N'TB03',N'Äiá»u hÃ²a',N'Äiá»u hÃ²a khÃ´ng khÃ­'),(N'TB04',N'Báº£ng tÆ°Æ¡ng tÃ¡c',N'Báº£ng tÆ°Æ¡ng tÃ¡c Ä‘iá»‡n tá»­')
) v(KyHieu,TenTB,MoTa) WHERE NOT EXISTS (SELECT 1 FROM dbo.tbTHIETBI x WHERE x.KyHieu=v.KyHieu);
INSERT dbo.tbPHONG(KyHieu,TenPhong,MaToa,MaLoai,Tang,SucChua,TrangThai)
SELECT v.KyHieu,v.TenPhong,t.MaToa,l.MaLoai,v.Tang,v.SucChua,v.TrangThai FROM (VALUES
 (N'A101',N'PhÃ²ng A101',N'A',N'LP01',1,40,'HoatDong'),(N'A102',N'PhÃ²ng A102',N'A',N'LP01',1,50,'HoatDong'),
 (N'A201',N'PhÃ²ng A201',N'A',N'LP01',2,60,'HoatDong'),(N'A202',N'PhÃ²ng A202',N'A',N'LP02',2,35,'HoatDong'),
 (N'B101',N'PhÃ²ng B101',N'B',N'LP03',1,80,'HoatDong'),(N'B102',N'PhÃ²ng B102',N'B',N'LP03',1,30,'HoatDong'),
 (N'B201',N'PhÃ²ng B201',N'B',N'LP01',2,45,'HoatDong'),(N'C101',N'PhÃ²ng C101',N'C',N'LP02',1,30,'HoatDong'),
 (N'C102',N'PhÃ²ng C102',N'C',N'LP02',1,40,'HoatDong'),(N'C201',N'PhÃ²ng C201',N'C',N'LP01',2,50,'BaoTri')
) v(KyHieu,TenPhong,Toa,Loai,Tang,SucChua,TrangThai)
JOIN dbo.tbTOANHA t ON t.KyHieu=v.Toa JOIN dbo.tbLOAIPHONG l ON l.KyHieu=v.Loai
WHERE NOT EXISTS (SELECT 1 FROM dbo.tbPHONG x WHERE x.KyHieu=v.KyHieu);
INSERT dbo.tbPHONG_THIETBI(MaPhong,MaTB,SoLuong)
SELECT p.MaPhong,t.MaTB,v.SoLuong FROM (VALUES
 (N'A101',N'TB01',1),(N'A101',N'TB03',2),(N'A202',N'TB02',35),
 (N'B101',N'TB01',1),(N'B101',N'TB04',1),(N'C101',N'TB02',30)
) v(Phong,ThietBi,SoLuong) JOIN dbo.tbPHONG p ON p.KyHieu=v.Phong JOIN dbo.tbTHIETBI t ON t.KyHieu=v.ThietBi
WHERE NOT EXISTS (SELECT 1 FROM dbo.tbPHONG_THIETBI x WHERE x.MaPhong=p.MaPhong AND x.MaTB=t.MaTB);
IF NOT EXISTS (SELECT 1 FROM dbo.tbCAIDAT WHERE MaCaiDat=1)
 INSERT dbo.tbCAIDAT VALUES (1,30,2,'07:00','21:00',1);
-- Máº­t kháº©u dÃ¹ng chung chá»‰ dÃ nh cho dá»¯ liá»‡u demo: SpaceBookDemo123!
-- Hash BCrypt Ä‘Æ°á»£c táº¡o vÃ  xÃ¡c minh báº±ng BCrypt.Net-Next; khÃ´ng dÃ¹ng trÃªn mÃ´i trÆ°á»ng tháº­t.
INSERT dbo.tbNGUOIDUNG(TenND,Email,MatKhauHash,VaiTro,MaDinhDanh)
SELECT v.TenND,v.Email,'$2a$11$lfBeiYQ82z54VjUi8nvwn.Dk9D5nRXZSQYQvoOo4dcrxBMQwhWAge',v.VaiTro,v.MaDinhDanh
FROM (VALUES
 (N'Quáº£n trá»‹ demo',N'admin@demo.local','Admin',N'ADMIN01'),
 (N'Quáº£n lÃ½ demo',N'manager@demo.local','Manager',N'MANAGER01'),
 (N'Giáº£ng viÃªn demo',N'gv@demo.local','GV',N'GV01'),
 (N'Sinh viÃªn demo',N'sv@demo.local','SV',N'SV01')
) v(TenND,Email,VaiTro,MaDinhDanh)
WHERE NOT EXISTS (SELECT 1 FROM dbo.tbNGUOIDUNG n WHERE n.Email=v.Email);

-- MÃ£ má»¥c Ä‘Ã­ch lÃ  nhÃ£n duy nháº¥t cá»§a dá»¯ liá»‡u máº«u Ä‘á»ƒ seed cháº¡y láº¡i khÃ´ng nhÃ¢n Ä‘Ã´i.
INSERT dbo.tbLICHDAT(MaPhong,MaND,ThoiGianBatDau,ThoiGianKetThuc,SoNguoi,MucDich,TrangThai)
SELECT p.MaPhong,n.MaND,v.BatDau,v.KetThuc,v.SoNguoi,v.MucDich,v.TrangThai
FROM (VALUES
 (N'A101',N'sv@demo.local',CONVERT(datetime2(0),'2030-10-25T08:00:00'),CONVERT(datetime2(0),'2030-10-25T10:00:00'),20,N'Demo: há»c nhÃ³m','ChoDuyet'),
 (N'B101',N'gv@demo.local',CONVERT(datetime2(0),'2030-10-26T08:00:00'),CONVERT(datetime2(0),'2030-10-26T10:00:00'),30,N'Demo: há»™i tháº£o','DaDuyet')
) v(Phong,Email,BatDau,KetThuc,SoNguoi,MucDich,TrangThai)
JOIN dbo.tbPHONG p ON p.KyHieu=v.Phong JOIN dbo.tbNGUOIDUNG n ON n.Email=v.Email
WHERE NOT EXISTS (SELECT 1 FROM dbo.tbLICHDAT l WHERE l.MaPhong=p.MaPhong AND l.MaND=n.MaND AND l.ThoiGianBatDau=v.BatDau AND l.MucDich=v.MucDich);
COMMIT TRANSACTION;
GO

```

## File: `SpaceBook.API\appsettings.Development.json`
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}

```

## File: `SpaceBook.API\appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=dbQUANLYPHONG;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}

```

## File: `SpaceBook.API\Program.cs`
```cs
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.Data;
using SpaceBook.API.Middleware;
using SpaceBook.API.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

```

## File: `SpaceBook.API\WeatherForecast.cs`
```cs
namespace SpaceBook
{
    public class WeatherForecast
    {
        public DateTime Date { get; set; }

        public int TemperatureC { get; set; }

        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

        public string? Summary { get; set; }
    }
}
```

## File: `SpaceBook.API\Controllers\WeatherForecastController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateTime.Now.AddDays(index),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}
```

## File: `SpaceBook.API\Data\IRepository.cs`
```cs
using System.Linq.Expressions;

namespace SpaceBook.API.Data;

public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    void Remove(T entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

```

## File: `SpaceBook.API\Data\Repository.cs`
```cs
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SpaceBook.API.Models;

namespace SpaceBook.API.Data;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _set;

    public Repository(AppDbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _set.ToListAsync(cancellationToken);

    public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default) =>
        _set.FirstOrDefaultAsync(predicate, cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default) =>
        await _set.AddAsync(entity, cancellationToken);

    public void Remove(T entity) => _set.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}

```

## File: `SpaceBook.API\Middleware\ExceptionHandlingMiddleware.cs`
```cs
using System.Text.Json;

namespace SpaceBook.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Lá»—i chÆ°a xá»­ lÃ½. TraceId: {TraceId}", context.TraceIdentifier);
            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            await JsonSerializer.SerializeAsync(context.Response.Body,
                new { message = "ÄÃ£ xáº£y ra lá»—i mÃ¡y chá»§.", traceId = context.TraceIdentifier },
                cancellationToken: context.RequestAborted);
        }
    }
}

```

## File: `SpaceBook.API\Models\AppDbContext.cs`
```cs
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

```

## File: `SpaceBook.API\Models\TbCaidat.cs`
```cs
using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbCaidat
    {
        public byte MaCaiDat { get; set; }
        public int SoNgayDatTruocToiDa { get; set; }
        public int SoGioHuyTruoc { get; set; }
        public TimeSpan GioMoCua { get; set; }
        public TimeSpan GioDongCua { get; set; }
        public bool GuiThongBaoDuyet { get; set; }
    }
}

```

## File: `SpaceBook.API\Models\TbLichdat.cs`
```cs
using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbLichdat
    {
        public TbLichdat()
        {
            TbLichsuduyets = new HashSet<TbLichsuduyet>();
            TbThongbaos = new HashSet<TbThongbao>();
        }

        public int MaLich { get; set; }
        public int MaPhong { get; set; }
        public int MaNd { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public int SoNguoi { get; set; }
        public string MucDich { get; set; } = null!;
        public string? GhiChu { get; set; }
        public string TrangThai { get; set; } = null!;
        public string? LyDoTuChoi { get; set; }
        public DateTime NgayTao { get; set; }

        public virtual TbNguoidung MaNdNavigation { get; set; } = null!;
        public virtual TbPhong MaPhongNavigation { get; set; } = null!;
        public virtual ICollection<TbLichsuduyet> TbLichsuduyets { get; set; }
        public virtual ICollection<TbThongbao> TbThongbaos { get; set; }
    }
}

```

## File: `SpaceBook.API\Models\TbLichsuduyet.cs`
```cs
using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbLichsuduyet
    {
        public int MaLog { get; set; }
        public int MaLich { get; set; }
        public int MaAdmin { get; set; }
        public DateTime ThoiGianDuyet { get; set; }
        public string HanhDong { get; set; } = null!;
        public string? GhiChu { get; set; }

        public virtual TbNguoidung MaAdminNavigation { get; set; } = null!;
        public virtual TbLichdat MaLichNavigation { get; set; } = null!;
    }
}

```

## File: `SpaceBook.API\Models\TbLoaiphong.cs`
```cs
using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbLoaiphong
    {
        public TbLoaiphong()
        {
            TbPhongs = new HashSet<TbPhong>();
        }

        public int MaLoai { get; set; }
        public string KyHieu { get; set; } = null!;
        public string TenLoai { get; set; } = null!;
        public string? MoTa { get; set; }
        public string TrangThai { get; set; } = null!;

        public virtual ICollection<TbPhong> TbPhongs { get; set; }
    }
}

```

## File: `SpaceBook.API\Models\TbNguoidung.cs`
```cs
using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbNguoidung
    {
        public TbNguoidung()
        {
            TbLichdats = new HashSet<TbLichdat>();
            TbLichsuduyets = new HashSet<TbLichsuduyet>();
            TbThongbaos = new HashSet<TbThongbao>();
        }

        public int MaNd { get; set; }
        public string TenNd { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string MatKhauHash { get; set; } = null!;
        public string VaiTro { get; set; } = null!;
        public string TrangThai { get; set; } = null!;
        public string? DienThoai { get; set; }
        public string? MaDinhDanh { get; set; }
        public DateTime NgayTao { get; set; }

        public virtual ICollection<TbLichdat> TbLichdats { get; set; }
        public virtual ICollection<TbLichsuduyet> TbLichsuduyets { get; set; }
        public virtual ICollection<TbThongbao> TbThongbaos { get; set; }
    }
}

```

## File: `SpaceBook.API\Models\TbPhong.cs`
```cs
using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbPhong
    {
        public TbPhong()
        {
            TbLichdats = new HashSet<TbLichdat>();
            TbPhongThietbis = new HashSet<TbPhongThietbi>();
        }

        public int MaPhong { get; set; }
        public string KyHieu { get; set; } = null!;
        public string TenPhong { get; set; } = null!;
        public int MaToa { get; set; }
        public int MaLoai { get; set; }
        public int? Tang { get; set; }
        public int SucChua { get; set; }
        public string? MoTa { get; set; }
        public string? HinhAnhUrl { get; set; }
        public string TrangThai { get; set; } = null!;

        public virtual TbLoaiphong MaLoaiNavigation { get; set; } = null!;
        public virtual TbToanha MaToaNavigation { get; set; } = null!;
        public virtual ICollection<TbLichdat> TbLichdats { get; set; }
        public virtual ICollection<TbPhongThietbi> TbPhongThietbis { get; set; }
    }
}

```

## File: `SpaceBook.API\Models\TbPhongThietbi.cs`
```cs
using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbPhongThietbi
    {
        public int MaPhong { get; set; }
        public int MaTb { get; set; }
        public int SoLuong { get; set; }

        public virtual TbPhong MaPhongNavigation { get; set; } = null!;
        public virtual TbThietbi MaTbNavigation { get; set; } = null!;
    }
}

```

## File: `SpaceBook.API\Models\TbThietbi.cs`
```cs
using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbThietbi
    {
        public TbThietbi()
        {
            TbPhongThietbis = new HashSet<TbPhongThietbi>();
        }

        public int MaTb { get; set; }
        public string KyHieu { get; set; } = null!;
        public string TenTb { get; set; } = null!;
        public string? MoTa { get; set; }
        public string TrangThai { get; set; } = null!;

        public virtual ICollection<TbPhongThietbi> TbPhongThietbis { get; set; }
    }
}

```

## File: `SpaceBook.API\Models\TbThongbao.cs`
```cs
using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbThongbao
    {
        public int MaTb { get; set; }
        public int MaNd { get; set; }
        public int? MaLich { get; set; }
        public string NoiDung { get; set; } = null!;
        public bool DaDoc { get; set; }
        public DateTime NgayTao { get; set; }

        public virtual TbLichdat? MaLichNavigation { get; set; }
        public virtual TbNguoidung MaNdNavigation { get; set; } = null!;
    }
}

```

## File: `SpaceBook.API\Models\TbToanha.cs`
```cs
using System;
using System.Collections.Generic;

namespace SpaceBook.API.Models
{
    public partial class TbToanha
    {
        public TbToanha()
        {
            TbPhongs = new HashSet<TbPhong>();
        }

        public int MaToa { get; set; }
        public string KyHieu { get; set; } = null!;
        public string TenToa { get; set; } = null!;
        public string? DiaChi { get; set; }
        public int? SoTang { get; set; }
        public string TrangThai { get; set; } = null!;

        public virtual ICollection<TbPhong> TbPhongs { get; set; }
    }
}

```

## File: `SpaceBook.Web\appsettings.Development.json`
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}

```

## File: `SpaceBook.Web\appsettings.json`
```json
{
  "ApiBaseUrl": "https://localhost:7001/",
  "Logging": { "LogLevel": { "Default": "Information" } },
  "AllowedHosts": "*"
}
```

## File: `SpaceBook.Web\Program.cs`
```cs
var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Session (lưu JWT phía server — đúng yêu cầu Function_Tech_LTW)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".SpaceBook.Session";
});

// HttpClient gọi API
builder.Services.AddHttpClient("SpaceBookAPI", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7001/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// HttpContextAccessor để đọc Session trong Razor
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();          // ⚠️ phải đứng trước MapControllerRoute
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
```

## File: `SpaceBook.Web\Controllers\AnalyticsController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class AnalyticsController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Báo cáo thống kê";
        return View();
    }
}

```

## File: `SpaceBook.Web\Controllers\AuthController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class AuthController : Controller
{
    // Tạm thời bỏ IHttpClientFactory vì chưa dùng tới API
    public AuthController() { }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(string email, string password, string role)
    {
        // Đăng nhập giả lập cho giao diện (bỏ qua kiểm tra email/password)
        HttpContext.Session.SetString("JwtToken", "demo-token");
        HttpContext.Session.SetString("FullName",
            role == "admin" ? "Phạm Quốc Huy" :
            role == "user" ? "Nguyễn Văn An" : "Lê Văn Bình");
        HttpContext.Session.SetString("Role", role ?? "manager");

        // Chuyển thẳng vào trang Dashboard
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    public IActionResult SwitchRole(string role)
    {
        HttpContext.Session.SetString("Role", role);
        var fullName = role == "admin" ? "Phạm Quốc Huy"
                     : role == "user" ? "Nguyễn Văn An" : "Lê Văn Bình";
        HttpContext.Session.SetString("FullName", fullName);

        // Chuyển về Dashboard mỗi khi đổi quyền
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
```

## File: `SpaceBook.Web\Controllers\BookingController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class BookingController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Đặt phòng";
        return View();
    }
}
```

## File: `SpaceBook.Web\Controllers\CalendarController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class CalendarController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Lịch sử dụng phòng";
        return View();
    }
}
```

## File: `SpaceBook.Web\Controllers\DashboardController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Tổng quan";
        return View();
    }
}
```

## File: `SpaceBook.Web\Controllers\EntitiesController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class EntitiesController : Controller
{
    // Dùng chung 1 Action, nhận diện trang qua tham số "type"
    public IActionResult Index(string type = "accounts")
    {
        ViewBag.Type = type;

        // Tiêu đề theo từng danh mục
        ViewData["Title"] = type switch
        {
            "accounts" => "Quản lý tài khoản",
            "buildings" => "Quản lý tòa nhà",
            "types" => "Quản lý loại phòng",
            "equipment" => "Quản lý thiết bị",
            _ => "Quản lý danh mục"
        };
        return View();
    }
}
```

## File: `SpaceBook.Web\Controllers\HomeController.cs`
```cs
using Microsoft.AspNetCore.Mvc;
using SpaceBook.Web.Models;
using System.Diagnostics;

namespace SpaceBook.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
```

## File: `SpaceBook.Web\Controllers\MyBookingsController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class MyBookingsController : Controller
{
    // Trang "Lịch đặt phòng của tôi"
    public IActionResult Index()
    {
        ViewData["Title"] = "Lịch đặt phòng của tôi";
        ViewData["IsHistory"] = false;
        return View();
    }

    // Trang "Lịch sử đặt phòng"
    public IActionResult History()
    {
        ViewData["Title"] = "Lịch sử đặt phòng";
        ViewData["IsHistory"] = true;
        return View();
    }
}
```

## File: `SpaceBook.Web\Controllers\ProfileController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class ProfileController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Thông tin cá nhân";
        return View();
    }
}
```

## File: `SpaceBook.Web\Controllers\RequestsController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class RequestsController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Yêu cầu đặt phòng";
        return View();
    }

    public IActionResult History()
    {
        ViewData["Title"] = "Lịch sử xét duyệt";
        return View();
    }

    public IActionResult Detail()
    {
        ViewData["Title"] = "Chi tiết yêu cầu";
        return View();
    }
}
```

## File: `SpaceBook.Web\Controllers\RoomsController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class RoomsController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Quản lý phòng học";
        return View();
    }

    public IActionResult Detail()
    {
        ViewData["Title"] = "Chi tiết phòng";
        return View();
    }
}
```

## File: `SpaceBook.Web\Controllers\SearchController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class SearchController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Tìm kiếm phòng";
        return View();
    }
}
```

## File: `SpaceBook.Web\Controllers\SettingsController.cs`
```cs
using Microsoft.AspNetCore.Mvc;

namespace SpaceBook.Web.Controllers;

public class SettingsController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Cài đặt hệ thống";
        return View();
    }
}
```

## File: `SpaceBook.Web\Models\ErrorViewModel.cs`
```cs
namespace SpaceBook.Web.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
```

## File: `SpaceBook.Web\Views\_ViewImports.cshtml`
```html
@using SpaceBook.Web
@using SpaceBook.Web.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

## File: `SpaceBook.Web\Views\_ViewStart.cshtml`
```html
@{
    Layout = "_Layout";
}
```

## File: `SpaceBook.Web\Views\Analytics\Index.cshtml`
```html
@{
    ViewData["Title"] = "Báo cáo thống kê";
}

<div class="sb-page-heading">
    <div>
        <h1>Báo cáo và thống kê</h1>
        <p>Phân tích hoạt động đặt phòng và hiệu quả khai thác tài nguyên.</p>
    </div>
    <div class="sb-heading-actions">
        <button class="btn-sb" onclick="showToast('Đang chuẩn bị báo cáo mẫu')">
            <i class="bi bi-download"></i> Xuất báo cáo
        </button>
    </div>
</div>

<!-- Bộ lọc ngày -->
<section class="sb-panel" style="display:flex; align-items:center; gap:12px; padding:20px; margin-bottom:23px;">
    <input type="date" value="2024-10-01" style="width:auto;" />
    <span style="font-size:11px; color:#647188;">đến</span>
    <input type="date" value="2024-10-31" style="width:auto;" />
    <select style="width:auto; font-size:11px;"><option>Tất cả tòa nhà</option></select>
    <button class="btn-sb primary" onclick="showToast('Đã cập nhật báo cáo theo bộ lọc')">Áp dụng</button>
</section>

<!-- Stats -->
<div class="sb-stats">
    <div class="sb-stat">
        <div class="sb-stat-top"><span>Tổng số tài khoản</span><span class="sb-stat-icon s0"><i class="bi bi-people"></i></span></div>
        <div class="sb-stat-value">1.248</div><p>So với tháng trước</p>
    </div>
    <div class="sb-stat">
        <div class="sb-stat-top"><span>Tổng số phòng</span><span class="sb-stat-icon s1"><i class="bi bi-door-open"></i></span></div>
        <div class="sb-stat-value">48</div><p>So với tháng trước</p>
    </div>
    <div class="sb-stat">
        <div class="sb-stat-top"><span>Tổng lượt đặt</span><span class="sb-stat-icon s2"><i class="bi bi-calendar-check"></i></span></div>
        <div class="sb-stat-value">1.286</div><p>So với tháng trước</p>
    </div>
    <div class="sb-stat">
        <div class="sb-stat-top"><span>Yêu cầu chờ duyệt</span><span class="sb-stat-icon s3"><i class="bi bi-clock"></i></span></div>
        <div class="sb-stat-value">12</div><p>Cần xét duyệt</p>
    </div>
</div>

<div style="display:grid; grid-template-columns: 1.7fr 1fr; gap:22px; margin-bottom:23px;">
    <!-- Biểu đồ đường -->
    <section class="sb-panel">
        <div style="padding:20px 21px; display:flex; justify-content:space-between; align-items:center;">
            <div><h2 style="margin:0;">Lượt đặt phòng theo tháng</h2><p style="font-size:10px; color:#96a0b1; margin:6px 0 0;">Tổng số 1.286 lượt đặt trong năm 2024</p></div>
            <span class="sb-badge green">Tăng 12,8%</span>
        </div>
        <div style="padding: 0 20px 20px;">
            <canvas id="lineChart" height="200"></canvas>
        </div>
    </section>

    <!-- Top phòng -->
    <section class="sb-panel" style="padding:25px;">
        <h2 style="margin-top:0;">Top phòng sử dụng nhiều</h2>
        <div style="display:flex; flex-direction:column; gap:15px; margin-top:20px;">
            @for (int i = 1; i <= 4; i++)
            {
                var width = 95 - (i * 15);
                <div style="display:grid; grid-template-columns:20px 50px 1fr 70px; align-items:center; gap:12px; font-size:11px; color:#5f6f88;">
                    <span style="height:22px; width:22px; border-radius:5px; background:#edf3ff; color:#4779dc; display:flex; align-items:center; justify-content:center; font-size:10px; font-weight:600;">@i</span>
                    <strong>A10@(i)</strong>
                    <div style="height:7px; background:#f0f3f8; border-radius:4px; overflow:hidden;"><div style="width:@(width)%; height:100%; background:#5183ed; border-radius:4px;"></div></div>
                    <b style="text-align:right; font-weight:550; font-size:10px;">@(128 - i * 19) lượt</b>
                </div>
            }
        </div>
    </section>
</div>

<!-- AI Dự báo -->
<section class="sb-panel" style="padding:25px;">
    <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:20px;">
        <div>
            <h2 style="margin:0; display:flex; align-items:center; gap:8px;"><i class="bi bi-robot" style="color:#2563eb;"></i> Dự báo mức độ kín phòng (AI)</h2>
            <p style="font-size:10px; color:#96a0b1; margin:6px 0 0;">Sử dụng mô hình ML.NET FastTree (Cây quyết định)</p>
        </div>
        <button class="btn-sb primary" onclick="showToast('Đã huấn luyện lại mô hình từ dữ liệu mới nhất')"><i class="bi bi-arrow-repeat"></i> Huấn luyện lại mô hình</button>
    </div>

    <div class="sb-table-scroll">
        <table class="sb-table">
            <thead>
                <tr>
                    <th>Khung giờ</th>
                    <th>Phòng</th>
                    <th>Dự đoán mức độ kín</th>
                    <th>Độ tin cậy</th>
                    <th>Gợi ý</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>Thứ 2, 08:00 - 10:00</td>
                    <td><span style="background:#f2f5fa; padding:3px 6px; border-radius:4px; font-weight:550;">A101</span></td>
                    <td><span class="sb-badge red">Kín (Cao)</span></td>
                    <td>92%</td>
                    <td style="color:#8a96a9;">Chuẩn bị thêm máy chiếu</td>
                </tr>
                <tr>
                    <td>Thứ 3, 13:00 - 15:00</td>
                    <td><span style="background:#f2f5fa; padding:3px 6px; border-radius:4px; font-weight:550;">B101</span></td>
                    <td><span class="sb-badge green">Thấp</span></td>
                    <td>88%</td>
                    <td style="color:#8a96a9;">Có thể xếp thêm lớp</td>
                </tr>
            </tbody>
        </table>
    </div>
</section>

@section Scripts {
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.1/dist/chart.umd.min.js"></script>
    <script>
        // Vẽ Line Chart
        new Chart(document.getElementById('lineChart'), {
            type: 'line',
            data: {
                labels: ['Tháng 4', 'Tháng 5', 'Tháng 6', 'Tháng 7', 'Tháng 8', 'Tháng 9', 'Tháng 10'],
                datasets: [{
                    label: 'Lượt đặt phòng',
                    data: [150, 230, 180, 310, 250, 420, 550],
                    borderColor: '#5183ed',
                    backgroundColor: 'rgba(81, 131, 237, 0.1)',
                    borderWidth: 2,
                    fill: true,
                    tension: 0.4,
                    pointBackgroundColor: '#5183ed'
                }]
            },
            options: {
                responsive: true, maintainAspectRatio: false,
                plugins: { legend: { display: false } },
                scales: {
                    y: { beginAtZero: true, grid: { color: '#f0f3f7' }, ticks: { font: { size: 9 } } },
                    x: { grid: { display: false }, ticks: { font: { size: 9 } } }
                }
            }
        });
    </script>
}
```

## File: `SpaceBook.Web\Views\Auth\Login.cshtml`
```html
@{
    Layout = null;
    ViewData["Title"] = "Đăng nhập";
}
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Đăng nhập — SpaceBook</title>
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" rel="stylesheet" />
    <link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
    <style>
        .auth-page { min-height: 100vh; display: grid; grid-template-columns: 1fr 1fr; }
        .auth-visual {
            background: linear-gradient(145deg, #1e3a8a, #2563eb 60%, #3b82f6);
            color: #fff; padding: 50px 60px;
            display: flex; flex-direction: column; justify-content: space-between;
            position: relative; overflow: hidden;
        }
        .auth-visual::after {
            content: ""; position: absolute; inset: auto -80px -80px auto;
            width: 320px; height: 320px; border-radius: 50%; background: #ffffff10;
        }
        .auth-visual h1 { font-size: 38px; line-height: 1.25; margin: 14px 0 20px; letter-spacing: -1px; color: #fff; }
        .auth-visual p { font-size: 13px; line-height: 1.9; color: #ffffffcc; }
        .auth-visual .sb-eyebrow { color: #ffffffaa; }
        .auth-visual > small { color: #ffffff88; font-size: 10px; }
        .auth-brand { display: flex; align-items: center; font-size: 26px; font-weight: 750; letter-spacing: -1.2px; gap: 9px; color: #fff; }
        .auth-brand .sb-brand-icon { font-size: 18px; }
        .auth-brand .sb-brand-period { color: #93c5fd; margin-left: -9px; }
        .auth-form { display: flex; align-items: center; justify-content: center; padding: 40px; }
        .auth-inner { width: 100%; max-width: 400px; }
        .auth-inner h1 { font-size: 26px; margin: 6px 0 10px; }
        .auth-inner > p { font-size: 12px; color: var(--sb-text-muted); margin-bottom: 26px; }
        .auth-options {
            display: flex; justify-content: space-between; align-items: center;
            margin: 4px 0 20px; font-size: 10px; color: #7a879b;
        }
        .auth-options label { display: flex; gap: 6px; align-items: center; }
        .auth-switch { text-align: center; font-size: 11px; color: var(--sb-text-muted); margin-top: 20px; }
        .auth-switch a { color: #4779dc; font-weight: 500; }
        .demo-note { text-align: center; font-size: 9px; color: #a5aeba; margin-top: 14px; }
        .auth-error {
            background: #fff2f2; border: 1px solid #f8dddd; color: #d66b6b;
            border-radius: 7px; padding: 10px 12px; font-size: 11px; margin-bottom: 16px;
        }
        @@media (max-width: 900px) {
            .auth-page { grid-template-columns: 1fr; }
            .auth-visual { display: none; }
        }
    </style>
</head>
<body>
<div class="auth-page">
    <div class="auth-visual">
        <div class="auth-brand">
            <span class="sb-brand-icon"><i class="bi bi-book"></i></span>
            SpaceBook<span class="sb-brand-period">.</span>
        </div>
        <div>
            <span class="sb-eyebrow">KHÔNG GIAN CHO TRI THỨC</span>
            <h1>Một không gian.<br />Ngàn ý tưởng lớn.</h1>
            <p>
                Kết nối giảng đường, tối ưu nguồn lực.<br />
                Quản lý và đặt phòng học dễ dàng hơn bao giờ hết.
            </p>
        </div>
        <small>© 2024 SpaceBook. Hệ thống quản lý phòng học đại học.</small>
    </div>

    <div class="auth-form">
        <div class="auth-inner">
            <div class="sb-eyebrow">UNIVERSITY ROOM BOOKING</div>
            <h1>Chào mừng trở lại</h1>
            <p>Đăng nhập để quản lý không gian học tập của bạn.</p>

            @if (ViewBag.Error != null)
            {
                <div class="auth-error">@ViewBag.Error</div>
            }

            <form method="post" asp-controller="Auth" asp-action="Login">
                <label class="sb-field">
                    <span>Email hoặc tên đăng nhập</span>
                    <input name="email" type="text" required placeholder="Nhập email trường học của bạn" />
                </label>
                <label class="sb-field">
                    <span>Mật khẩu</span>
                    <input name="password" type="password" minlength="6" required placeholder="Nhập mật khẩu của bạn" />
                </label>
                <label class="sb-field">
                    <span>Vai trò trình diễn</span>
                    <select name="role">
                        <option value="user">Người đặt phòng</option>
                        <option value="manager" selected>Nhân viên quản lý</option>
                        <option value="admin">Quản trị viên</option>
                    </select>
                </label>

                <div class="auth-options">
                    <label>
                        <input type="checkbox" /> Ghi nhớ đăng nhập
                    </label>
                    <a href="#" class="sb-text-link">Quên mật khẩu?</a>
                </div>

                <button type="submit" class="btn-sb primary full">
                    Đăng nhập <i class="bi bi-arrow-right"></i>
                </button>
            </form>

            <p class="auth-switch">Chưa có tài khoản? <a href="#">Đăng ký ngay</a></p>
            <p class="demo-note">Prototype tương tác · Không sử dụng thông tin thật</p>
        </div>
    </div>
</div>
</body>
</html>
```

## File: `SpaceBook.Web\Views\Booking\Index.cshtml`
```html
@{
    ViewData["Title"] = "Tạo yêu cầu đặt phòng";
}

<div class="sb-page-heading">
    <div>
        <h1>Tạo yêu cầu đặt phòng</h1>
        <p>Điền đầy đủ thông tin để gửi yêu cầu đến bộ phận quản lý.</p>
    </div>
</div>

<form class="sb-panel" style="display:grid; grid-template-columns: 1.8fr 1fr; gap:23px; align-items:start; border:0; background:transparent; box-shadow:none;">
    <div class="sb-panel" style="padding:25px;">
        <h2 style="margin-top:0;">Thông tin đặt phòng</h2>
        <div class="sb-form-grid">
            <label class="sb-field"><span>Ngày sử dụng *</span><input type="date" required value="2024-10-25" /></label>
            <label class="sb-field"><span>Số người tham gia *</span><input type="number" required value="20" min="1" max="50" /></label>
            <label class="sb-field"><span>Giờ bắt đầu *</span><input type="time" required value="08:00" /></label>
            <label class="sb-field"><span>Giờ kết thúc *</span><input type="time" required value="10:00" /></label>
        </div>
        <label class="sb-field" style="margin-top:18px;">
            <span>Mục đích sử dụng *</span>
            <textarea required placeholder="Ví dụ: Học nhóm môn Lập trình Web nâng cao" style="min-height:80px;"></textarea>
        </label>
        <label class="sb-field">
            <span>Ghi chú</span>
            <textarea placeholder="Thông tin bổ sung hoặc yêu cầu hỗ trợ..." style="min-height:60px;"></textarea>
        </label>

        <div class="sb-form-actions">
            <a href="/Search/Index" class="btn-sb">Quay lại</a>
            <button type="button" class="btn-sb primary" onclick="showToast('Đã gửi yêu cầu đặt phòng thành công!'); setTimeout(()=>location.href='/Requests/Index', 1500)">Xác nhận đặt phòng</button>
        </div>
    </div>

    <div class="sb-panel" style="padding:25px;">
        <img src="https://images.unsplash.com/photo-1517245386807-bb43f82c33c4?q=80&w=600&auto=format&fit=crop" style="width:100%; height:150px; object-fit:cover; border-radius:8px; margin-bottom:18px;" />
        <h2 style="margin-top:0; font-size:16px;">Tóm tắt yêu cầu</h2>
        <h3 style="margin:10px 0 6px 0;">A101 – Phòng học tiêu chuẩn</h3>
        <p style="font-size:10px; color:#8a96a9;">Tòa A · 50 chỗ</p>
        <hr />
        <p style="font-size:10px; color:#8a96a9; margin:7px 0;">Ngày sử dụng <strong style="color:#344054; float:right;">25/10/2024</strong></p>
        <p style="font-size:10px; color:#8a96a9; margin:7px 0;">Thời gian <strong style="color:#344054; float:right;">08:00 – 10:00</strong></p>
        <p style="font-size:10px; color:#8a96a9; margin:7px 0;">Người tham gia <strong style="color:#344054; float:right;">20 người</strong></p>
        <div class="sb-info-note" style="font-size:9px;">Yêu cầu của bạn sẽ được xét duyệt trong giờ hành chính.</div>
    </div>
</form>
```

## File: `SpaceBook.Web\Views\Calendar\Index.cshtml`
```html
@{
    ViewData["Title"] = "Lịch sử dụng phòng";
}

<div class="sb-page-heading">
    <div>
        <h1>Lịch sử dụng phòng</h1>
        <p>Theo dõi lịch đặt và tình trạng sử dụng các phòng học.</p>
    </div>
</div>

<section class="sb-panel" style="padding: 0;">
    <!-- Toolbar -->
    <div style="display:flex; align-items:center; gap:14px; padding:18px 20px; border-bottom:1px solid #edf0f5; flex-wrap:wrap;">
        <div style="display:flex; gap:4px;" id="calendar-buttons">
            <button class="btn-sb" id="btn-prev">‹</button>
            <button class="btn-sb" id="btn-today">Hôm nay</button>
            <button class="btn-sb" id="btn-next">›</button>
        </div>
        <h2 style="margin:0; font-size:14px; flex:1;" id="calendar-title">Tháng 10, 2024</h2>

        <select style="width:auto; font-size:10px; padding:7px 9px;">
            <option>Tất cả tòa nhà</option>
            <option>Tòa A</option>
            <option>Tòa B</option>
        </select>

        <div style="display:flex; background:#f2f5fa; border-radius:6px; padding:3px;">
            <button class="btn-sb" style="border:0; padding:6px 12px; font-size:10px; box-shadow:none;" onclick="changeView('dayGridDay')">Ngày</button>
            <button class="btn-sb" style="border:0; padding:6px 12px; font-size:10px; box-shadow:none;" onclick="changeView('timeGridWeek')">Tuần</button>
            <button class="btn-sb primary" style="border:0; padding:6px 12px; font-size:10px; box-shadow:none;" onclick="changeView('dayGridMonth')">Tháng</button>
        </div>
    </div>

    <!-- Vùng chứa FullCalendar -->
    <div style="padding: 20px;">
        <div id="calendar"></div>
    </div>
</section>

@section Styles {
    <style>
        /* Custom lại màu sắc FullCalendar cho giống Figma */
        .fc-theme-standard td, .fc-theme-standard th {
            border-color: #edf0f5;
        }

        .fc-col-header-cell {
            background: #fafbfd;
            padding: 8px 0;
        }

        .fc-col-header-cell-cushion {
            font-size: 11px;
            color: #8a96a8;
            font-weight: 500;
            text-decoration: none;
        }

        .fc-daygrid-day-number {
            font-size: 12px;
            color: #4a5971;
            font-weight: 600;
            text-decoration: none;
            padding: 8px;
        }

        .fc-day-today {
            background: #f8fafc !important;
        }

        /* Style cho các Event (Thẻ đặt phòng) */
        .fc-event {
            border-radius: 5px;
            padding: 4px 6px;
            font-size: 10px;
            cursor: pointer;
            border: none;
        }

        .fc-event-title {
            font-weight: 600;
        }

        .fc-event-time {
            font-size: 9px;
            opacity: 0.8;
        }

        /* Màu trạng thái */
        .ev-approved {
            background-color: #edf3ff;
            color: #3b6bc7;
            border-left: 3px solid #4c7de8 !important;
        }

        .ev-pending {
            background-color: #fff8ea;
            color: #b6812a;
            border-left: 3px solid #e9a23b !important;
        }

        .ev-rejected {
            background-color: #fff2f2;
            color: #d66b6b;
            border-left: 3px solid #dc4c4c !important;
        }
    </style>
}

@section Scripts {
    <!-- Nhúng FullCalendar qua CDN -->
    <script src="https://cdn.jsdelivr.net/npm/fullcalendar@6.1.10/index.global.min.js"></script>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            var calendarEl = document.getElementById('calendar');

            // Dữ liệu mẫu (Sau này sẽ gọi từ API)
            var events = [
                { title: 'A101 - Học nhóm Web', start: '2024-10-24T08:00:00', end: '2024-10-24T10:00:00', className: 'ev-approved', extendedProps: { room: 'A101', name: 'Nguyễn Văn An' } },
                { title: 'B101 - Hội thảo NCKH', start: '2024-10-24T09:00:00', end: '2024-10-24T11:30:00', className: 'ev-pending', extendedProps: { room: 'B101', name: 'Trần Thị Minh' } },
                { title: 'A201 - Thực hành CSDL', start: '2024-10-25T13:00:00', end: '2024-10-25T15:00:00', className: 'ev-approved', extendedProps: { room: 'A201', name: 'Lê Hoàng Nam' } },
                { title: 'C301 - Sinh hoạt CLB', start: '2024-10-26T14:00:00', end: '2024-10-26T16:00:00', className: 'ev-rejected', extendedProps: { room: 'C301', name: 'Phạm Thị Hà' } }
            ];

            var calendar = new FullCalendar.Calendar(calendarEl, {
                initialView: 'dayGridMonth', // Mặc định hiển thị Tháng
                initialDate: '2024-10-24',
                headerToolbar: false, // Tắt toolbar mặc định vì đã tự làm ở trên
                events: events,
                height: 'auto',
                eventClick: function (info) {
                    alert('Chi tiết lịch đặt:\n' + info.event.title + '\nNgười đặt: ' + info.event.extendedProps.name);
                }
            });

            calendar.render();

            // Xử lý nút chuyển đổi tháng/tuần/ngày
            window.changeView = function (viewName) {
                calendar.changeView(viewName);
                // Cập nhật lại giao diện nút bấm (giả lập active)
                document.querySelectorAll('#calendar-buttons ~ div button').forEach(b => b.classList.remove('primary'));
                event.target.classList.add('primary');
            };

            // Xử lý nút điều hướng
            document.getElementById('btn-prev').addEventListener('click', function () {
                calendar.prev();
                updateTitle();
            });
            document.getElementById('btn-next').addEventListener('click', function () {
                calendar.next();
                updateTitle();
            });
            document.getElementById('btn-today').addEventListener('click', function () {
                calendar.today();
                updateTitle();
            });

            function updateTitle() {
                document.getElementById('calendar-title').innerText = calendar.view.title;
            }
            updateTitle();
        });
    </script>
}
```

## File: `SpaceBook.Web\Views\Dashboard\Index.cshtml`
```html
@{
    ViewData["Title"] = "Tổng quan";
    var role = Context.Session.GetString("Role") ?? "manager";
    var fullName = Context.Session.GetString("FullName") ?? "Khách";
}

<div class="sb-page-heading">
    <div>
        <div class="sb-eyebrow">KHÔNG GIAN HIỆU QUẢ, KẾT NỐI TRI THỨC</div>
        <h1>
            @(role == "user" ? $"Xin chào, {fullName}"
                : role == "admin" ? "Tổng quan hệ thống"
                : "Tổng quan quản lý")
            <span class="sb-heading-dot"></span>
        </h1>
        <p>
            @(role == "user"
                ? "Một không gian phù hợp cho những ý tưởng lớn của bạn."
                : $"Chào mừng trở lại, {fullName}. Cùng xem hoạt động hôm nay nhé.")
        </p>
    </div>
    <div class="sb-heading-actions">
        <span class="sb-date-pill">
            <i class="bi bi-calendar3"></i> Thứ Năm, 24 tháng 10, 2024
        </span>
        <a class="btn-sb primary" asp-controller="Search" asp-action="Index">
            <i class="bi bi-plus-lg"></i> Đặt phòng ngay
        </a>
    </div>
</div>

<!-- ============ STATS ============ -->
<div class="sb-stats">
    @{
        var (labels, values) = role == "user"
        ? (new[] { "Tổng lượt đặt phòng", "Yêu cầu chờ duyệt", "Lịch đã được duyệt", "Lịch sắp diễn ra" },
        new[] { "24", "02", "18", "04" })
        : role == "admin"
        ? (new[] { "Tổng số tài khoản", "Tổng số phòng", "Tổng lượt đặt phòng", "Yêu cầu chờ duyệt" },
        new[] { "1.248", "48", "1.286", "12" })
        : (new[] { "Tổng số phòng", "Phòng đang hoạt động", "Phòng đang bảo trì", "Yêu cầu chờ duyệt" },
        new[] { "48", "42", "06", "12" });

        var icons = new[] { "door-open", "check-circle", "gear", "clock" };
        var trends = new[] { "↑ 4", "↑ 6", "− 2", "↑ 4" };
    }
    @for (int i = 0; i < 4; i++)
    {
        <button class="sb-stat" onclick="location.href='/@(i == 3 ? "Requests" : "Rooms")'">
            <div class="sb-stat-top">
                <span>@labels[i]</span>
                <span class="sb-stat-icon s@i"><i class="bi bi-@icons[i]"></i></span>
            </div>
            <div class="sb-stat-value">
                @values[i]
                <span class="sb-trend @(i == 2 ? "neutral" : "")">@trends[i]</span>
            </div>
            <p>
                @(i == 3 ? "Cần được xét duyệt"
                    : i == 2 ? "Đang được xử lý"
                    : "So với tháng trước")
                @if (i == 3)
                {
                    <i class="bi bi-arrow-right"></i>
                }
            </p>
        </button>
    }
</div>

<!-- ============ CHART ROW ============ -->
<div class="sb-charts">
    <section class="sb-panel">
        <div class="sb-panel-head">
            <div>
                <h2>Tần suất sử dụng phòng</h2>
                <p>Tổng quan mức độ sử dụng phòng trong tuần</p>
            </div>
            <select style="width:auto; padding:7px 9px; font-size:10px;">
                <option>Tuần này</option>
                <option>Tuần trước</option>
            </select>
        </div>
        <div style="padding: 0 20px 20px;">
            <canvas id="usageChart" height="180"></canvas>
        </div>
    </section>

    <section class="sb-panel" style="padding-bottom:20px;">
        <div class="sb-panel-head">
            <div>
                <h2>Phân bố theo tòa nhà</h2>
                <p>Tỷ lệ sử dụng các phòng học</p>
            </div>
        </div>
        <div style="display:flex; justify-content:center; padding-bottom:20px;">
            <canvas id="buildingChart" width="200" height="200"></canvas>
        </div>
    </section>
</div>

<!-- ============ BẢNG YÊU CẦU MỚI ============ -->
<section class="sb-panel" style="margin-top:22px;">
    <div class="sb-panel-head">
        <div style="display:flex; align-items:center; gap:11px;">
            <h2>Yêu cầu đặt phòng mới nhất</h2>
            <span style="font-size:8px; background:#fff6e6; border:1px solid #ffedce; color:#dca448; padding:3px 6px; border-radius:4px;">
                12 yêu cầu mới
            </span>
        </div>
        <a class="sb-text-link" asp-controller="Requests" asp-action="Index">
            Xem tất cả <i class="bi bi-arrow-right"></i>
        </a>
    </div>
    <div class="sb-table-scroll">
        <table class="sb-table">
            <thead>
                <tr>
                    <th>Mã yêu cầu</th>
                    <th>Người đặt</th>
                    <th>Phòng</th>
                    <th>Ngày sử dụng</th>
                    <th>Thời gian</th>
                    <th>Trạng thái</th>
                    <th style="text-align:right;">Thao tác</th>
                </tr>
            </thead>
            <tbody>
                @{
                    var rows = new[]
                    {
                ("#BK0128", "Nguyễn Văn An", "Sinh viên", "A101", "24/10/2024", "08:00 – 10:00", "Chờ duyệt"),
                ("#BK0127", "Trần Thị Minh", "Giảng viên", "B101", "24/10/2024", "09:00 – 11:30", "Chờ duyệt"),
                ("#BK0126", "Lê Hoàng Nam", "Sinh viên", "A201", "24/10/2024", "13:00 – 15:00", "Đã duyệt"),
                ("#BK0125", "Phạm Thị Hà", "Giảng viên", "C301", "24/10/2024", "14:00 – 16:00", "Đã duyệt"),
                        };
                    var initialsList = new[] { "NA", "TM", "LN", "PH" };
                }
                @for (int i = 0; i < rows.Length; i++)
                {
                    var r = rows[i];
                    var badgeClass = r.Item7 == "Chờ duyệt" ? "amber" : r.Item7 == "Đã duyệt" ? "green" : "gray";
                    <tr>
                        <td><a href="/Requests/Detail" class="sb-text-link">@r.Item1</a></td>
                        <td>
                            <div style="display:flex; align-items:center; gap:9px;">
                                <span class="sb-avatar" style="width:29px;height:29px;border-width:0;font-size:9px;">@initialsList[i]</span>
                                <div>
                                    <strong>@r.Item2</strong>
                                    <small>@r.Item3</small>
                                </div>
                            </div>
                        </td>
                        <td><span style="background:#f2f5fa; border:1px solid #e9edf3; color:#65748c; border-radius:4px; padding:3px 6px; font-size:9px; font-weight:550;">@r.Item4</span></td>
                        <td>@r.Item5</td>
                        <td style="color:#9aa4b3;">@r.Item6</td>
                        <td><span class="sb-badge @badgeClass">@r.Item7</span></td>
                        <td style="text-align:right;"><a href="/Requests/Detail" class="sb-text-link">Chi tiết ↗</a></td>
                    </tr>
                }
            </tbody>
        </table>
    </div>
</section>

@section Styles {
    <style>
        .sb-panel-head {
            padding: 20px 21px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 10px;
        }

            .sb-panel-head h2 {
                margin: 0;
            }

            .sb-panel-head p {
                font-size: 10px;
                color: #96a0b1;
                margin: 6px 0 0;
            }

        .sb-charts {
            display: grid;
            grid-template-columns: 1.7fr 1fr;
            gap: 22px;
        }

        @@media (max-width: 1024px) {
            .sb-charts {
                grid-template-columns: 1fr;
            }
        }
    </style>
}

@section Scripts {
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.1/dist/chart.umd.min.js"></script>
    <script>
        // Bar chart — port từ usageChart trong App.tsx
        new Chart(document.getElementById('usageChart'), {
            type: 'bar',
            data: {
                labels: ['Thứ 2', 'Thứ 3', 'Thứ 4', 'Thứ 5', 'Thứ 6', 'Thứ 7', 'CN'],
                datasets: [
                    { label: 'Tuần này', data: [55, 74, 61, 85, 69, 40, 25], backgroundColor: '#5183ed', borderRadius: 4, barPercentage: 0.5 },
                    { label: 'Tuần trước', data: [36, 48, 40, 55, 45, 26, 16], backgroundColor: '#dfe9fd', borderRadius: 4, barPercentage: 0.5 }
                ]
            },
            options: {
                responsive: true, maintainAspectRatio: false,
                plugins: { legend: { display: false } },
                scales: {
                    y: { beginAtZero: true, max: 100, ticks: { stepSize: 25, font: { size: 9 }, callback: v => v + '%' }, grid: { color: '#f0f3f7' } },
                    x: { ticks: { font: { size: 9 } }, grid: { display: false } }
                }
            }
        });

        // Donut chart
        new Chart(document.getElementById('buildingChart'), {
            type: 'doughnut',
            data: {
                labels: ['Tòa A', 'Tòa B', 'Tòa C'],
                datasets: [{ data: [45, 32, 23], backgroundColor: ['#5183ed', '#9d8ce9', '#bed3fa'], borderWidth: 0 }]
            },
            options: {
                cutout: '70%',
                plugins: { legend: { display: false } }
            }
        });
    </script>
}
```

## File: `SpaceBook.Web\Views\Entities\Index.cshtml`
```html
@{
    var type = ViewBag.Type as string;
    
    // Cấu hình cột cho từng loại danh mục
    var columns = new List<string>();
    var rows = new List<string[]>();
    var singular = "";

    if (type == "accounts")
    {
        singular = "tài khoản";
        columns = new List<string> { "Mã người dùng", "Họ và tên", "Email", "Mã SV / NV", "Vai trò" };
        rows = new List<string[]> {
            new[] { "US001", "Nguyễn Văn An", "an.nguyen@university.edu.vn", "SV2021001", "Sinh viên" },
            new[] { "US002", "Trần Thị Minh", "minh.tran@university.edu.vn", "GV0012", "Giảng viên" },
            new[] { "US003", "Lê Văn Bình", "binh.le@university.edu.vn", "NV0008", "Nhân viên quản lý" },
        };
    }
    else if (type == "buildings")
    {
        singular = "tòa nhà";
        columns = new List<string> { "Mã tòa nhà", "Tên tòa nhà", "Địa chỉ", "Số tầng", "Tổng số phòng" };
        rows = new List<string[]> {
            new[] { "A", "Tòa A", "Khu giảng đường phía Đông", "5", "20" },
            new[] { "B", "Tòa B", "Khu hội thảo trung tâm", "4", "16" },
            new[] { "C", "Tòa C", "Khu thực hành phía Tây", "3", "12" },
        };
    }
    else if (type == "types")
    {
        singular = "loại phòng";
        columns = new List<string> { "Mã loại", "Tên loại phòng", "Mô tả" };
        rows = new List<string[]> {
            new[] { "LP01", "Phòng học", "Phòng học tiêu chuẩn" },
            new[] { "LP02", "Phòng máy tính", "Thực hành công nghệ thông tin" },
            new[] { "LP03", "Phòng hội thảo", "Hội thảo và sinh hoạt học thuật" },
        };
    }
    else if (type == "equipment")
    {
        singular = "thiết bị";
        columns = new List<string> { "Mã thiết bị", "Tên thiết bị", "Mô tả" };
        rows = new List<string[]> {
            new[] { "TB01", "Máy chiếu", "Sẵn sàng sử dụng" },
            new[] { "TB02", "Máy tính", "Sẵn sàng sử dụng" },
            new[] { "TB03", "Điều hòa", "Sẵn sàng sử dụng" },
        };
    }
}

<div class="sb-page-heading">
    <div>
        <h1>@ViewData["Title"]</h1>
        <p>Quản lý thông tin @singular trong hệ thống SpaceBook.</p>
    </div>
    <div class="sb-heading-actions">
        <button class="btn-sb primary" onclick="openModal()">
            <i class="bi bi-plus-lg"></i> Thêm @singular
        </button>
    </div>
</div>

<!-- Thanh chuyển Tab giữa các danh mục -->
<div style="display:flex; gap:10px; margin-bottom:20px;">
    <a href="/Entities/Index?type=accounts" class="btn-sb @(type == "accounts" ? "primary" : "")">Tài khoản</a>
    <a href="/Entities/Index?type=buildings" class="btn-sb @(type == "buildings" ? "primary" : "")">Tòa nhà</a>
    <a href="/Entities/Index?type=types" class="btn-sb @(type == "types" ? "primary" : "")">Loại phòng</a>
    <a href="/Entities/Index?type=equipment" class="btn-sb @(type == "equipment" ? "primary" : "")">Thiết bị</a>
</div>

<section class="sb-panel">
    <!-- Filters -->
    <div style="display:flex; align-items:center; gap:12px; padding:20px;">
        <div style="position:relative; display:flex; align-items:center; flex:1; max-width:350px; color:#94a0b2;">
            <i class="bi bi-search" style="position:absolute; left:12px;"></i>
            <input placeholder="Tìm theo mã, tên..." style="padding-left:38px; width:100%;" />
        </div>
        <select style="width:auto; font-size:11px;">
            <option>Tất cả trạng thái</option>
            <option>Đang hoạt động</option>
            <option>Tạm ngưng</option>
        </select>
    </div>

    <!-- Table -->
    <div class="sb-table-scroll">
        <table class="sb-table">
            <thead>
                <tr>
                    @foreach(var col in columns) { <th>@col</th> }
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                </tr>
            </thead>
            <tbody>
                @foreach(var row in rows)
                {
                    <tr>
                        @for(int i=0; i<row.Length; i++)
                        {
                            if (i == 1) { <td><strong>@row[i]</strong></td> }
                            else { <td>@row[i]</td> }
                        }
                        <td><span class="sb-badge green">Đang hoạt động</span></td>
                        <td>
                            <div style="display:flex; gap:12px;">
                                <button class="sb-text-link" onclick="openModal()">Chỉnh sửa</button>
                                <button style="color:#d76565; font-size:10px;" onclick="showToast('Đã xóa @singular')">Xóa</button>
                            </div>
                        </td>
                    </tr>
                }
            </tbody>
        </table>
    </div>
</section>

<!-- Modal Thêm/Sửa (Giao diện tĩnh) -->
<div class="sb-modal-overlay" id="entityModal" hidden onclick="if(event.target.id==='entityModal')closeModal()">
    <div class="sb-modal" onclick="event.stopPropagation()">
        <button class="sb-modal-close sb-icon-btn" onclick="closeModal()"><i class="bi bi-x-lg"></i></button>
        <h2>Thêm @singular mới</h2>
        <form onsubmit="event.preventDefault(); closeModal(); showToast('Đã lưu thông tin @singular');">
            @for(int i=0; i<columns.Count; i++)
            {
                <label class="sb-field">
                    <span>@columns[i] *</span>
                    <input type="text" required placeholder="Nhập @columns[i].ToLower()" />
                </label>
            }
            <div class="sb-form-actions">
                <button type="button" class="btn-sb" onclick="closeModal()">Hủy</button>
                <button type="submit" class="btn-sb primary">Lưu thông tin</button>
            </div>
        </form>
    </div>
</div>

@section Scripts {
    <script>
        function openModal() { document.getElementById('entityModal').hidden = false; }
        function closeModal() { document.getElementById('entityModal').hidden = true; }
    </script>
}
```

## File: `SpaceBook.Web\Views\Home\Index.cshtml`
```html
@{
    ViewData["Title"] = "Home Page";
}

<div class="text-center">
    <h1 class="display-4">Welcome</h1>
    <p>Learn about <a href="https://docs.microsoft.com/aspnet/core">building Web apps with ASP.NET Core</a>.</p>
</div>

```

## File: `SpaceBook.Web\Views\Home\Privacy.cshtml`
```html
@{
    ViewData["Title"] = "Privacy Policy";
}
<h1>@ViewData["Title"]</h1>

<p>Use this page to detail your site's privacy policy.</p>

```

## File: `SpaceBook.Web\Views\MyBookings\Index.cshtml`
```html
@{
    ViewData["Title"] = ViewData["Title"]?.ToString();
    bool isHistory = (bool)(ViewData["IsHistory"] ?? false);
}

<div class="sb-page-heading">
    <div>
        <h1>@ViewData["Title"]</h1>
        <p>@(isHistory ? "Xem lại các yêu cầu đặt phòng đã qua của bạn." : "Theo dõi các yêu cầu đặt phòng sắp tới của bạn.")</p>
    </div>
</div>

<section class="sb-panel">
    <!-- Tabs (Giống hệt Figma) -->
    <div style="display:flex; gap:26px; padding:0 22px; border-bottom:1px solid #e8edf4; overflow-x:auto;">
        <button style="padding:19px 0 16px; color:#2563eb; font-size:11px; border-bottom:2px solid #2563eb; white-space:nowrap;">Tất cả</button>
        <button style="padding:19px 0 16px; color:#8491a6; font-size:11px; border-bottom:2px solid transparent; white-space:nowrap;">Chờ duyệt</button>
        <button style="padding:19px 0 16px; color:#8491a6; font-size:11px; border-bottom:2px solid transparent; white-space:nowrap;">Đã duyệt</button>
        <button style="padding:19px 0 16px; color:#8491a6; font-size:11px; border-bottom:2px solid transparent; white-space:nowrap;">Từ chối</button>
        <button style="padding:19px 0 16px; color:#8491a6; font-size:11px; border-bottom:2px solid transparent; white-space:nowrap;">Hoàn thành</button>
    </div>

    <!-- Filters -->
    <div style="display:flex; align-items:center; gap:12px; padding:20px;">
        <div style="position:relative; display:flex; align-items:center; flex:1; max-width:350px; color:#94a0b2;">
            <i class="bi bi-search" style="position:absolute; left:12px;"></i>
            <input placeholder="Tìm kiếm theo mã, tên phòng..." style="padding-left:38px; width:100%;" />
        </div>
        <select style="width:auto; font-size:11px;"><option>Tất cả tòa nhà</option></select>
        <select style="width:auto; font-size:11px;"><option>Tất cả trạng thái</option></select>
        <button class="btn-sb"><i class="bi bi-filter"></i> Bộ lọc</button>
    </div>

    <!-- Table -->
    <div class="sb-table-scroll">
        <table class="sb-table">
            <thead>
                <tr>
                    <th>Mã yêu cầu</th>
                    <th>Phòng</th>
                    <th>Ngày sử dụng</th>
                    <th>Thời gian</th>
                    <th>Mục đích sử dụng</th>
                    <th>Trạng thái</th>
                    <th style="text-align:right;">Thao tác</th>
                </tr>
            </thead>
            <tbody>
                @{
                    // Dữ liệu mẫu giả lập
                    var bookings = isHistory
                    ? new[] {
                new { Id = "BK-2024-0123", Room = "A101", Date = "22/10/2024", Time = "09:00 – 11:00", Purpose = "Thảo luận đồ án nhóm", Status = "Hoàn thành" },
                new { Id = "BK-2024-0118", Room = "A201", Date = "15/10/2024", Time = "13:00 – 15:00", Purpose = "Thực hành CSDL", Status = "Đã hủy" }
                    }
                    : new[] {
                new { Id = "BK-2024-0128", Room = "A101", Date = "24/10/2024", Time = "08:00 – 10:00", Purpose = "Học nhóm môn Lập trình Web", Status = "Chờ duyệt" },
                new { Id = "BK-2024-0126", Room = "A201", Date = "24/10/2024", Time = "13:00 – 15:00", Purpose = "Thực hành cơ sở dữ liệu", Status = "Đã duyệt" }
                    };
                }
                @foreach (var b in bookings)
                {
                    var badge = b.Status == "Chờ duyệt" ? "amber" : b.Status == "Đã duyệt" ? "green" : b.Status == "Hoàn thành" ? "blue" : "gray";
                    <tr>
                        <td><a href="/Requests/Detail" class="sb-text-link">#@b.Id.Replace("BK-2024-", "BK")</a></td>
                        <td><span style="background:#f2f5fa; border:1px solid #e9edf3; border-radius:4px; padding:3px 6px; font-size:9px; font-weight:550;">@b.Room</span></td>
                        <td>@b.Date</td>
                        <td style="color:#9aa4b3;">@b.Time</td>
                        <td>@b.Purpose</td>
                        <td><span class="sb-badge @badge">@b.Status</span></td>
                        <td style="text-align:right;"><a href="/Requests/Detail" class="sb-text-link">Chi tiết ↗</a></td>
                    </tr>
                }
            </tbody>
        </table>
    </div>

    <!-- Pagination -->
    <div style="display:flex; align-items:center; justify-content:space-between; border-top:1px solid #edf0f5; padding:16px 20px; font-size:10px; color:#8b98aa;">
        <span>Hiển thị 1–2 trong 2 yêu cầu</span>
        <div style="display:flex; gap:5px;">
            <button class="btn-sb" style="min-width:29px; height:29px; padding:0; display:flex; align-items:center; justify-content:center;">‹</button>
            <button class="btn-sb" style="min-width:29px; height:29px; padding:0; display:flex; align-items:center; justify-content:center; background:#edf3ff; border-color:#d6e3ff; color:#2563eb;">1</button>
            <button class="btn-sb" style="min-width:29px; height:29px; padding:0; display:flex; align-items:center; justify-content:center;">›</button>
        </div>
    </div>
</section>
```

## File: `SpaceBook.Web\Views\Profile\Index.cshtml`
```html
@{
    ViewData["Title"] = "Thông tin cá nhân";

    // Lấy dữ liệu từ Session (nếu chưa đăng nhập thì để mặc định)
    var fullName = Context.Session.GetString("FullName") ?? "Nguyễn Văn An";
    var role = Context.Session.GetString("Role") ?? "user";

    var roleLabel = role == "admin" ? "Quản trị viên"
                  : role == "manager" ? "Nhân viên quản lý" : "Sinh viên";

    var initials = string.Join("", fullName.Split(' ').TakeLast(2).Select(x => x[0]));
}

<div class="sb-page-heading">
    <div>
        <h1>Thông tin cá nhân</h1>
        <p>Quản lý thông tin tài khoản của bạn.</p>
    </div>
</div>

<form class="sb-panel" style="padding:25px; max-width:900px;" onsubmit="event.preventDefault(); showToast('Đã cập nhật thông tin cá nhân');">

    <!-- Banner Profile -->
    <div style="display:flex; align-items:center; gap:16px; background:#f8fafc; border:1px solid #edf0f5; border-radius:10px; padding:20px; margin-bottom:25px;">
        <span class="sb-avatar" style="width:54px; height:54px; font-size:15px; border-width:4px;">@initials</span>
        <div>
            <h2 style="font-size:15px; margin:0;">@fullName</h2>
            <p style="font-size:11px; color:#8a96a9; margin:4px 0 0;">@roleLabel</p>
        </div>
        <span class="sb-badge green" style="margin-left:auto;">Đang hoạt động</span>
    </div>

    <!-- Form thông tin -->
    <div class="sb-form-grid">
        <label class="sb-field">
            <span>Họ và tên</span>
            <input type="text" required value="@fullName" />
        </label>
        <label class="sb-field">
            <span>Email</span>
            <input type="email" required value="user@university.edu.vn" />
        </label>
        <label class="sb-field">
            <span>Mã sinh viên / nhân viên</span>
            <input type="text" disabled value="@(role == "user" ? "SV2021001" : "NV0008")" />
        </label>
        <label class="sb-field">
            <span>Số điện thoại</span>
            <input type="tel" value="0912 345 678" />
        </label>
    </div>

    <div class="sb-form-actions">
        <button type="submit" class="btn-sb primary">Lưu thay đổi</button>
    </div>
</form>
```

## File: `SpaceBook.Web\Views\Requests\Detail.cshtml`
```html
@{
    ViewData["Title"] = "Chi tiết yêu cầu";
}

<a href="/Requests/Index" style="display:inline-block; color:#7e8da5; font-size:11px; margin-bottom:20px; text-decoration:none;">← Quay lại danh sách yêu cầu</a>

<div class="sb-page-heading">
    <div>
        <h1>Yêu cầu #BK-2024-0128</h1>
        <p>Được gửi ngày 23/10/2024 lúc 15:30</p>
    </div>
    <div class="sb-heading-actions">
        <span class="sb-badge amber">Chờ duyệt</span>
    </div>
</div>

<div style="display:grid; grid-template-columns: 1.8fr 1fr; gap:23px; align-items:start;">
    <section class="sb-panel" style="padding:25px;">
        <h2 style="margin-top:0;">Thông tin yêu cầu</h2>

        <div style="display:grid; grid-template-columns:1fr 1fr; gap:24px; margin:26px 0;">
            <div><small style="color:#9aa5b7; display:block; margin-bottom:9px;">Người đặt</small><strong style="font-size:12px;">Nguyễn Văn An</strong></div>
            <div><small style="color:#9aa5b7; display:block; margin-bottom:9px;">Vai trò</small><strong style="font-size:12px;">Sinh viên</strong></div>
            <div><small style="color:#9aa5b7; display:block; margin-bottom:9px;">Phòng</small><strong style="font-size:12px;">A101 – Phòng học tiêu chuẩn</strong></div>
            <div><small style="color:#9aa5b7; display:block; margin-bottom:9px;">Tòa nhà</small><strong style="font-size:12px;">Tòa A</strong></div>
            <div><small style="color:#9aa5b7; display:block; margin-bottom:9px;">Ngày sử dụng</small><strong style="font-size:12px;">24/10/2024</strong></div>
            <div><small style="color:#9aa5b7; display:block; margin-bottom:9px;">Thời gian</small><strong style="font-size:12px;">08:00 – 10:00</strong></div>
            <div><small style="color:#9aa5b7; display:block; margin-bottom:9px;">Số người</small><strong style="font-size:12px;">30 người</strong></div>
            <div><small style="color:#9aa5b7; display:block; margin-bottom:9px;">Mục đích</small><strong style="font-size:12px;">Học nhóm môn Lập trình Web</strong></div>
        </div>

        <hr />

        <h2>Lịch phòng trong ngày</h2>
        <div style="display:flex; justify-content:space-between; align-items:center; border:1px solid #edf0f5; border-radius:7px; padding:12px 14px; margin-bottom:10px; font-size:11px; color:#5f6f88;">
            <span>07:00 – 08:00</span><span class="sb-badge gray">Còn trống</span>
        </div>
        <div style="display:flex; justify-content:space-between; align-items:center; border:1px solid #edf0f5; border-radius:7px; padding:12px 14px; margin-bottom:10px; font-size:11px; color:#5f6f88;">
            <span>08:00 – 10:00</span><span class="sb-badge amber">Chờ duyệt</span>
        </div>

        <div class="sb-info-note">
            <i class="bi bi-check-circle"></i> Không có lịch đã duyệt trùng với thời gian yêu cầu này.
        </div>

        <!-- Nút thao tác -->
        <div class="sb-form-actions">
            <button type="button" class="btn-sb danger" onclick="openRejectModal()">Từ chối</button>
            <button type="button" class="btn-sb primary" onclick="openApproveModal()"><i class="bi bi-check-lg"></i> Phê duyệt</button>
        </div>
    </section>

    <!-- Timeline -->
    <section class="sb-panel" style="padding:25px;">
        <h2 style="margin-top:0;">Lịch sử thay đổi trạng thái</h2>
        <div style="position:relative; border-left:2px solid #edf0f5; margin-left:10px; padding-left:20px; margin-top:20px;">
            <div style="position:relative; margin-bottom:20px;">
                <i class="bi bi-circle-fill" style="position:absolute; left:-26px; top:2px; font-size:8px; color:#5183ed;"></i>
                <strong style="font-size:11px; display:block;">Đã gửi yêu cầu</strong>
                <p style="font-size:10px; color:#8a96a9; margin:4px 0;">Nguyễn Văn An</p>
                <small style="font-size:9px; color:#abb3c1;">23/10/2024 · 15:30</small>
            </div>
            <div style="position:relative;">
                <i class="bi bi-circle-fill" style="position:absolute; left:-26px; top:2px; font-size:8px; color:#cbd5e1;"></i>
                <strong style="font-size:11px; display:block; color:#8a96a9;">Đang chờ xét duyệt</strong>
                <p style="font-size:10px; color:#8a96a9; margin:4px 0;">Bộ phận quản lý sẽ sớm xử lý.</p>
            </div>
        </div>
    </section>
</div>

<!-- Modal Duyệt -->
<div class="sb-modal-overlay" id="approveModal" hidden onclick="if(event.target.id==='approveModal')closeModals()">
    <div class="sb-modal" onclick="event.stopPropagation()">
        <button class="sb-modal-close sb-icon-btn" onclick="closeModals()"><i class="bi bi-x-lg"></i></button>
        <div class="sb-modal-symbol blue"><i class="bi bi-check-lg"></i></div>
        <h2>Phê duyệt yêu cầu?</h2>
        <p>Sau khi xác nhận, lịch phòng sẽ được giữ chỗ và thông báo sẽ được gửi đến người đặt.</p>
        <div class="sb-form-actions">
            <button type="button" class="btn-sb" onclick="closeModals()">Quay lại</button>
            <button type="button" class="btn-sb primary" onclick="closeModals(); showToast('Đã phê duyệt yêu cầu đặt phòng');">Xác nhận phê duyệt</button>
        </div>
    </div>
</div>

<!-- Modal Từ chối -->
<div class="sb-modal-overlay" id="rejectModal" hidden onclick="if(event.target.id==='rejectModal')closeModals()">
    <div class="sb-modal" onclick="event.stopPropagation()">
        <button class="sb-modal-close sb-icon-btn" onclick="closeModals()"><i class="bi bi-x-lg"></i></button>
        <div class="sb-modal-symbol red"><i class="bi bi-question-lg"></i></div>
        <h2>Từ chối yêu cầu?</h2>
        <p>Vui lòng kiểm tra thông tin trước khi xác nhận thao tác này.</p>
        <label class="sb-field">
            <span>Lý do từ chối *</span>
            <textarea placeholder="Nhập lý do để người đặt có thể điều chỉnh..." required style="min-height:80px;"></textarea>
        </label>
        <div class="sb-form-actions">
            <button type="button" class="btn-sb" onclick="closeModals()">Quay lại</button>
            <button type="button" class="btn-sb danger" onclick="closeModals(); showToast('Đã từ chối yêu cầu và gửi thông báo');">Xác nhận từ chối</button>
        </div>
    </div>
</div>

@section Scripts {
    <script>
        function openApproveModal() { document.getElementById('approveModal').hidden = false; }
        function openRejectModal() { document.getElementById('rejectModal').hidden = false; }
        function closeModals() {
            document.getElementById('approveModal').hidden = true;
            document.getElementById('rejectModal').hidden = true;
        }
    </script>
}
```

## File: `SpaceBook.Web\Views\Requests\History.cshtml`
```html
@{
    ViewData["Title"] = "Lịch sử xét duyệt";
}

<div class="sb-page-heading">
    <div>
        <h1>Lịch sử xét duyệt</h1>
        <p>Theo dõi nhật ký phê duyệt và từ chối các yêu cầu đặt phòng.</p>
    </div>
    <div class="sb-heading-actions">
        <button class="btn-sb" onclick="showToast('Đã xuất lịch sử xét duyệt')">
            <i class="bi bi-download"></i> Xuất dữ liệu
        </button>
    </div>
</div>

<section class="sb-panel">
    <!-- Filters -->
    <div style="display:flex; align-items:center; gap:12px; padding:20px;">
        <div style="position:relative; display:flex; align-items:center; flex:1; max-width:350px; color:#94a0b2;">
            <i class="bi bi-search" style="position:absolute; left:12px;"></i>
            <input placeholder="Tìm theo mã yêu cầu, người xử lý..." style="padding-left:38px; width:100%;" />
        </div>
        <select style="width:auto; font-size:11px;">
            <option>Tất cả hành động</option>
            <option>Phê duyệt</option>
            <option>Từ chối</option>
        </select>
        <input type="date" style="width:auto;" />
        <button class="btn-sb"><i class="bi bi-filter"></i> Bộ lọc</button>
    </div>

    <!-- Table -->
    <div class="sb-table-scroll">
        <table class="sb-table">
            <thead>
                <tr>
                    <th>Mã Log</th>
                    <th>Mã yêu cầu</th>
                    <th>Người xử lý</th>
                    <th>Hành động</th>
                    <th>Thời gian duyệt</th>
                    <th>Ghi chú / Lý do</th>
                </tr>
            </thead>
            <tbody>
                @{
                    var logs = new[] {
                new { LogId = "LOG001", ReqId = "BK-2024-0126", Admin = "Lê Văn Bình", Role = "Quản lý", Action = "Phê duyệt", Time = "24/10/2024 10:15", Note = "Đã kiểm tra phòng trống." },
                new { LogId = "LOG002", ReqId = "BK-2024-0124", Admin = "Lê Văn Bình", Role = "Quản lý", Action = "Từ chối", Time = "24/10/2024 09:30", Note = "Trùng lịch hội thảo của khoa." },
                new { LogId = "LOG003", ReqId = "BK-2024-0121", Admin = "Phạm Quốc Huy", Role = "Admin", Action = "Phê duyệt", Time = "23/10/2024 14:00", Note = "" }
                        };
                }
                @foreach (var log in logs)
                {
                    var isApprove = log.Action == "Phê duyệt";
                    var badge = isApprove ? "green" : "red";
                    var icon = isApprove ? "check-circle" : "x-circle";

                    <tr>
                        <td style="color:#8a96a8;">@log.LogId</td>
                        <td><a href="/Requests/Detail" class="sb-text-link">#@log.ReqId.Replace("BK-2024-", "BK")</a></td>
                        <td>
                            <div style="display:flex; align-items:center; gap:9px;">
                                <span class="sb-avatar" style="width:29px;height:29px;border-width:0;font-size:9px;">@log.Admin.Substring(0, 2)</span>
                                <div><strong>@log.Admin</strong><small>@log.Role</small></div>
                            </div>
                        </td>
                        <td>
                            <span class="sb-badge @badge"><i class="bi bi-@icon" style="margin-right:3px;"></i>@log.Action</span>
                        </td>
                        <td>@log.Time</td>
                        <td style="color:#8a96a8; max-width:200px; white-space:normal;">
                            @if (string.IsNullOrEmpty(log.Note))
                            {
                                <span>—</span>
                            }
                            else
                            {
                                @log.Note
                            }
                        </td>
                    </tr>
                }
            </tbody>
        </table>
    </div>

    <!-- Pagination -->
    <div style="display:flex; align-items:center; justify-content:space-between; border-top:1px solid #edf0f5; padding:16px 20px; font-size:10px; color:#8b98aa;">
        <span>Hiển thị 1–3 trong 3 bản ghi</span>
        <div style="display:flex; gap:5px;">
            <button class="btn-sb" style="min-width:29px; height:29px; padding:0; display:flex; align-items:center; justify-content:center;">‹</button>
            <button class="btn-sb" style="min-width:29px; height:29px; padding:0; display:flex; align-items:center; justify-content:center; background:#edf3ff; border-color:#d6e3ff; color:#2563eb;">1</button>
            <button class="btn-sb" style="min-width:29px; height:29px; padding:0; display:flex; align-items:center; justify-content:center;">›</button>
        </div>
    </div>
</section>
```

## File: `SpaceBook.Web\Views\Requests\Index.cshtml`
```html
@{
    ViewData["Title"] = "Yêu cầu đặt phòng";
}

<div class="sb-page-heading">
    <div>
        <h1>@ViewData["Title"]</h1>
        <p>Theo dõi và quản lý các yêu cầu đặt phòng một cách tập trung.</p>
    </div>
    <div class="sb-heading-actions">
        <button class="btn-sb" onclick="showToast('Đã xuất dữ liệu thành công!')">
            <i class="bi bi-download"></i> Xuất dữ liệu
        </button>
    </div>
</div>

<section class="sb-panel">
    <!-- Tabs -->
    <div style="display:flex; gap:26px; padding:0 22px; border-bottom:1px solid #e8edf4; overflow-x:auto;">
        <button style="padding:19px 0 16px; color:#2563eb; font-size:11px; border-bottom:2px solid #2563eb; display:flex; align-items:center; gap:8px; white-space:nowrap;">
            Tất cả
        </button>
        <button style="padding:19px 0 16px; color:#8491a6; font-size:11px; border-bottom:2px solid transparent; display:flex; align-items:center; gap:8px; white-space:nowrap;">
            Chờ duyệt <span style="background:#fff2db; color:#cd952a; padding:2px 5px; border-radius:4px; font-size:9px;">2</span>
        </button>
        <button style="padding:19px 0 16px; color:#8491a6; font-size:11px; border-bottom:2px solid transparent; white-space:nowrap;">Đã duyệt</button>
        <button style="padding:19px 0 16px; color:#8491a6; font-size:11px; border-bottom:2px solid transparent; white-space:nowrap;">Từ chối</button>
        <button style="padding:19px 0 16px; color:#8491a6; font-size:11px; border-bottom:2px solid transparent; white-space:nowrap;">Đã hủy</button>
        <button style="padding:19px 0 16px; color:#8491a6; font-size:11px; border-bottom:2px solid transparent; white-space:nowrap;">Hoàn thành</button>
    </div>

    <!-- Filters -->
    <div style="display:flex; align-items:center; gap:12px; padding:20px;">
        <div style="position:relative; display:flex; align-items:center; flex:1; max-width:350px; color:#94a0b2;">
            <i class="bi bi-search" style="position:absolute; left:12px;"></i>
            <input placeholder="Tìm kiếm theo mã, tên..." style="padding-left:38px; width:100%;" />
        </div>
        <select style="width:auto; font-size:11px;"><option>Tất cả tòa nhà</option></select>
        <select style="width:auto; font-size:11px;"><option>Tất cả trạng thái</option></select>
        <button class="btn-sb"><i class="bi bi-filter"></i> Bộ lọc</button>
    </div>

    <!-- Table -->
    <div class="sb-table-scroll">
        <table class="sb-table">
            <thead>
                <tr>
                    <th>Mã yêu cầu</th>
                    <th>Người đặt</th>
                    <th>Phòng</th>
                    <th>Ngày sử dụng</th>
                    <th>Thời gian</th>
                    <th>Trạng thái</th>
                    <th style="text-align:right;">Thao tác</th>
                </tr>
            </thead>
            <tbody>
                @{
                    var reqs = new[] {
                new { Id = "BK-2024-0128", Name = "Nguyễn Văn An", Role = "Sinh viên", Room = "A101", Date = "24/10/2024", Time = "08:00 – 10:00", Status = "Chờ duyệt" },
                new { Id = "BK-2024-0127", Name = "Trần Thị Minh", Role = "Giảng viên", Room = "B101", Date = "24/10/2024", Time = "09:00 – 11:30", Status = "Chờ duyệt" },
                new { Id = "BK-2024-0126", Name = "Lê Hoàng Nam", Role = "Sinh viên", Room = "A201", Date = "24/10/2024", Time = "13:00 – 15:00", Status = "Đã duyệt" },
                new { Id = "BK-2024-0124", Name = "Vũ Minh Tuấn", Role = "Sinh viên", Room = "A102", Date = "25/10/2024", Time = "08:00 – 10:00", Status = "Từ chối" }
                        };
                }
                @foreach (var r in reqs)
                {
                    var badge = r.Status == "Chờ duyệt" ? "amber" : r.Status == "Đã duyệt" ? "green" : "red";
                    <tr>
                        <td><a href="/Requests/Detail" class="sb-text-link">#@r.Id.Replace("BK-2024-", "BK")</a></td>
                        <td>
                            <div style="display:flex; align-items:center; gap:9px;">
                                <span class="sb-avatar" style="width:29px;height:29px;border-width:0;font-size:9px;">@r.Name.Substring(0, 2)</span>
                                <div><strong>@r.Name</strong><small>@r.Role</small></div>
                            </div>
                        </td>
                        <td><span style="background:#f2f5fa; border:1px solid #e9edf3; border-radius:4px; padding:3px 6px; font-size:9px; font-weight:550;">@r.Room</span></td>
                        <td>@r.Date</td>
                        <td style="color:#9aa4b3;">@r.Time</td>
                        <td><span class="sb-badge @badge">@r.Status</span></td>
                        <td style="text-align:right;"><a href="/Requests/Detail" class="sb-text-link">Chi tiết ↗</a></td>
                    </tr>
                }
            </tbody>
        </table>
    </div>

    <!-- Pagination -->
    <div class="sb-pagination" style="display:flex; align-items:center; justify-content:space-between; border-top:1px solid #edf0f5; padding:16px 20px; font-size:10px; color:#8b98aa;">
        <span>Hiển thị 1–4 trong 12 yêu cầu</span>
        <div style="display:flex; gap:5px;">
            <button class="btn-sb" style="min-width:29px; height:29px; padding:0; display:flex; align-items:center; justify-content:center;">‹</button>
            <button class="btn-sb" style="min-width:29px; height:29px; padding:0; display:flex; align-items:center; justify-content:center; background:#edf3ff; border-color:#d6e3ff; color:#2563eb;">1</button>
            <button class="btn-sb" style="min-width:29px; height:29px; padding:0; display:flex; align-items:center; justify-content:center;">2</button>
            <button class="btn-sb" style="min-width:29px; height:29px; padding:0; display:flex; align-items:center; justify-content:center;">›</button>
        </div>
    </div>
</section>
```

## File: `SpaceBook.Web\Views\Rooms\Detail.cshtml`
```html
@{
    ViewData["Title"] = "Chi tiết phòng";
}

<a href="/Search/Index" style="display:inline-block; color:#7e8da5; font-size:11px; margin-bottom:20px; text-decoration:none;">← Quay lại danh sách phòng</a>

<div class="sb-page-heading">
    <div>
        <h1>A101 – Phòng học tiêu chuẩn</h1>
        <p>Tòa A · Tầng 1</p>
    </div>
    <div class="sb-heading-actions">
        <a href="/Booking/Index" class="btn-sb primary">Đặt phòng ngay <i class="bi bi-arrow-right"></i></a>
    </div>
</div>

<div style="display:grid; grid-template-columns: 1.8fr 1fr; gap:23px; align-items:start;">
    <section class="sb-panel">
        <img src="https://images.unsplash.com/photo-1517245386807-bb43f82c33c4?q=80&w=1200&auto=format&fit=crop" style="width:100%; height:290px; object-fit:cover;" />
        <div style="padding:25px;">
            <h2 style="margin-top:0;">Không gian cho những buổi học hiệu quả</h2>
            <p style="font-size:12px; line-height:1.8; color:#8490a4;">Phòng học hiện đại, ánh sáng tự nhiên, phù hợp cho các buổi học nhóm, giảng dạy và trao đổi học thuật. Trang thiết bị được kiểm tra định kỳ.</p>

            <div style="display:grid; grid-template-columns:1fr 1fr; gap:24px; margin:26px 0;">
                <div><small style="color:#9aa5b7; display:block; margin-bottom:9px;">Tòa nhà</small><strong style="font-size:12px;">Tòa A</strong></div>
                <div><small style="color:#9aa5b7; display:block; margin-bottom:9px;">Tầng</small><strong style="font-size:12px;">1</strong></div>
                <div><small style="color:#9aa5b7; display:block; margin-bottom:9px;">Sức chứa</small><strong style="font-size:12px;">50 người</strong></div>
                <div><small style="color:#9aa5b7; display:block; margin-bottom:9px;">Diện tích</small><strong style="font-size:12px;">80 m²</strong></div>
            </div>
        </div>
    </section>

    <section class="sb-panel" style="padding:25px;">
        <h2 style="margin-top:0;">Lịch sử dụng trong ngày</h2>
        <input type="date" style="width:100%; margin-bottom:15px;" value="2024-10-24" />

        <div style="display:flex; justify-content:space-between; align-items:center; border:1px solid #edf0f5; border-radius:7px; padding:12px 14px; margin-bottom:10px; font-size:11px; color:#5f6f88;">
            <span>07:00 – 09:00</span><span class="sb-badge gray">Còn trống</span>
        </div>
        <div style="display:flex; justify-content:space-between; align-items:center; border:1px solid #edf0f5; border-radius:7px; padding:12px 14px; margin-bottom:10px; font-size:11px; color:#5f6f88;">
            <span>09:00 – 11:00</span><span class="sb-badge green">Đã duyệt</span>
        </div>
        <div style="display:flex; justify-content:space-between; align-items:center; border:1px solid #edf0f5; border-radius:7px; padding:12px 14px; margin-bottom:10px; font-size:11px; color:#5f6f88;">
            <span>13:00 – 15:00</span><span class="sb-badge gray">Còn trống</span>
        </div>

        <div class="sb-info-note">Bạn cần gửi yêu cầu và chờ quản lý phê duyệt trước khi sử dụng phòng.</div>
    </section>
</div>
```

## File: `SpaceBook.Web\Views\Rooms\Index.cshtml`
```html
@{
    ViewData["Title"] = "Quản lý phòng học";
}

<div class="sb-page-heading">
    <div>
        <h1>Quản lý phòng học</h1>
        <p>Quản lý thông tin, trang thiết bị và tình trạng các phòng học.</p>
    </div>
    <div class="sb-heading-actions">
        <button class="btn-sb primary" onclick="showToast('Chức năng thêm phòng sẽ được cập nhật sau')">
            <i class="bi bi-plus-lg"></i> Thêm phòng
        </button>
    </div>
</div>

<!-- Reuse Stats -->
<div class="sb-stats">
    <div class="sb-stat">
        <div class="sb-stat-top"><span>Tổng số phòng</span><span class="sb-stat-icon s0"><i class="bi bi-door-open"></i></span></div>
        <div class="sb-stat-value">48 <span class="sb-trend">↑ 4</span></div>
        <p>So với tháng trước</p>
    </div>
    <div class="sb-stat">
        <div class="sb-stat-top"><span>Phòng đang hoạt động</span><span class="sb-stat-icon s1"><i class="bi bi-check-circle"></i></span></div>
        <div class="sb-stat-value">42 <span class="sb-trend">↑ 6</span></div>
        <p>So với tháng trước</p>
    </div>
    <div class="sb-stat">
        <div class="sb-stat-top"><span>Phòng đang bảo trì</span><span class="sb-stat-icon s2"><i class="bi bi-gear"></i></span></div>
        <div class="sb-stat-value">06 <span class="sb-trend neutral">− 2</span></div>
        <p>Đang được xử lý</p>
    </div>
    <div class="sb-stat">
        <div class="sb-stat-top"><span>Yêu cầu chờ duyệt</span><span class="sb-stat-icon s3"><i class="bi bi-clock"></i></span></div>
        <div class="sb-stat-value">12 <span class="sb-trend">↑ 4</span></div>
        <p>Cần được xét duyệt</p>
    </div>
</div>

<section class="sb-panel">
    <!-- Filters -->
    <div style="display:flex; align-items:center; gap:12px; padding:20px;">
        <div style="position:relative; display:flex; align-items:center; flex:1; max-width:350px; color:#94a0b2;">
            <i class="bi bi-search" style="position:absolute; left:12px;"></i>
            <input placeholder="Tìm kiếm theo mã, tên..." style="padding-left:38px; width:100%;" />
        </div>
        <select style="width:auto; font-size:11px;"><option>Tất cả tòa nhà</option></select>
        <select style="width:auto; font-size:11px;"><option>Tất cả trạng thái</option></select>
        <button class="btn-sb"><i class="bi bi-filter"></i> Bộ lọc</button>
    </div>

    <!-- Table -->
    <div class="sb-table-scroll">
        <table class="sb-table">
            <thead>
                <tr>
                    <th>STT</th>
                    <th>Mã phòng</th>
                    <th>Tên phòng</th>
                    <th>Tòa nhà</th>
                    <th>Tầng</th>
                    <th>Sức chứa</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                </tr>
            </thead>
            <tbody>
                @{
                    var rooms = new[] {
                new { Code = "A101", Name = "Phòng học tiêu chuẩn", Type = "Phòng học", Building = "Tòa A", Floor = 1, Cap = 50, Status = "Đang hoạt động" },
                new { Code = "A201", Name = "Phòng máy tính", Type = "Phòng máy tính", Building = "Tòa A", Floor = 2, Cap = 45, Status = "Đang hoạt động" },
                new { Code = "B101", Name = "Phòng hội thảo", Type = "Phòng hội thảo", Building = "Tòa B", Floor = 1, Cap = 80, Status = "Đang hoạt động" },
                new { Code = "C301", Name = "Phòng học đa năng", Type = "Phòng đa năng", Building = "Tòa C", Floor = 3, Cap = 60, Status = "Đang bảo trì" }
                        };
                }
                @for (int i = 0; i < rooms.Length; i++)
                {
                    var r = rooms[i];
                    var badge = r.Status == "Đang hoạt động" ? "green" : "amber";
                    <tr>
                        <td>@(i + 1)</td>
                        <td><span style="background:#f2f5fa; border:1px solid #e9edf3; border-radius:4px; padding:3px 6px; font-size:9px; font-weight:550;">@r.Code</span></td>
                        <td><strong>@r.Name</strong><small>@r.Type</small></td>
                        <td>@r.Building</td>
                        <td>@r.Floor</td>
                        <td>@r.Cap chỗ</td>
                        <td><span class="sb-badge @badge">@r.Status</span></td>
                        <td>
                            <div style="display:flex; gap:12px;">
                                <a href="/Rooms/Detail" class="sb-text-link">Xem</a>
                                <button class="sb-text-link" onclick="showToast('Chức năng sửa')">Sửa</button>
                                <button style="color:#d76565; font-size:10px;" onclick="showToast('Chức năng xóa')">Xóa</button>
                            </div>
                        </td>
                    </tr>
                }
            </tbody>
        </table>
    </div>
</section>
```

## File: `SpaceBook.Web\Views\Search\Index.cshtml`
```html
@{
    ViewData["Title"] = "Tìm kiếm phòng";
}

<div class="sb-page-heading">
    <div>
        <h1>Tìm kiếm phòng học</h1>
        <p>Tìm không gian phù hợp cho học tập, giảng dạy và những ý tưởng mới.</p>
    </div>
</div>

<!-- Panel Lọc -->
<section class="sb-panel" style="padding: 22px; margin-bottom: 27px;">
    <div class="sb-form-grid" style="grid-template-columns: 1.3fr 1fr 1fr 0.8fr 1.2fr auto; align-items: end; gap: 12px;">
        <label class="sb-field" style="margin-bottom:0;">
            <span>Ngày sử dụng</span>
            <input type="date" value="2024-10-25" />
        </label>
        <label class="sb-field" style="margin-bottom:0;">
            <span>Giờ bắt đầu</span>
            <input type="time" value="08:00" />
        </label>
        <label class="sb-field" style="margin-bottom:0;">
            <span>Giờ kết thúc</span>
            <input type="time" value="10:00" />
        </label>
        <label class="sb-field" style="margin-bottom:0;">
            <span>Số người</span>
            <input type="number" value="20" min="1" />
        </label>
        <label class="sb-field" style="margin-bottom:0;">
            <span>Tòa nhà</span>
            <select>
                <option>Tất cả tòa nhà</option>
                <option>Tòa A</option>
                <option>Tòa B</option>
                <option>Tòa C</option>
            </select>
        </label>
        <button type="button" class="btn-sb primary" onclick="showToast('Đã cập nhật danh sách phòng phù hợp')">
            <i class="bi bi-search"></i> Tìm phòng
        </button>
    </div>
    
    <div style="display:flex; align-items:center; gap:24px; flex-wrap:wrap; margin-top:23px; padding-top:20px; border-top:1px solid #edf0f5;">
        <label style="display:flex; gap:7px; align-items:center; font-size:11px; color:#7f8ba1;"><input type="checkbox" checked /> Máy chiếu</label>
        <label style="display:flex; gap:7px; align-items:center; font-size:11px; color:#7f8ba1;"><input type="checkbox" /> Máy tính</label>
        <label style="display:flex; gap:7px; align-items:center; font-size:11px; color:#7f8ba1;"><input type="checkbox" /> Điều hòa</label>
        <label style="display:flex; gap:7px; align-items:center; font-size:11px; color:#7f8ba1;"><input type="checkbox" /> Bảng tương tác</label>
        <select style="margin-left:auto; font-size:10px; width:auto;">
            <option>Tất cả loại phòng</option>
            <option>Phòng học</option>
            <option>Phòng máy tính</option>
        </select>
    </div>
</section>

<div style="display:flex; align-items:center; justify-content:space-between; margin-bottom:18px;">
    <h2 style="margin:0;">Tìm thấy 4 phòng phù hợp</h2>
    <select style="font-size:10px; width:auto;">
        <option>Mức độ phù hợp</option>
        <option>Sức chứa tăng dần</option>
    </select>
</div>

<!-- Danh sách phòng -->
<div style="display:grid; grid-template-columns:repeat(3, 1fr); gap:22px;">
    @for(int i = 1; i <= 3; i++) {
        <article class="sb-panel">
            <div style="height:170px; position:relative; overflow:hidden; background:#e2e8f0;">
                <img src="https://images.unsplash.com/photo-1517245386807-bb43f82c33c4?q=80&w=600&auto=format&fit=crop" style="width:100%; height:100%; object-fit:cover;" />
                <span style="position:absolute; left:14px; top:14px; background:#ffffffed; border-radius:5px; padding:5px 8px; font-size:11px; font-weight:650;">A10@(i)</span>
                <span class="sb-badge green" style="position:absolute; right:13px; top:15px; background:#fff;">Đang hoạt động</span>
            </div>
            <div style="padding:19px;">
                <h2 style="font-size:14px; margin:0 0 10px 0;">Phòng học tiêu chuẩn</h2>
                <p style="display:flex; align-items:center; gap:6px; font-size:10px; color:#91a0b3; margin:0;">
                    <i class="bi bi-building"></i> Tòa A · Tầng 1 <span>•</span> <i class="bi bi-people"></i> 50 chỗ
                </p>
                <div style="display:flex; gap:5px; flex-wrap:wrap; margin:18px 0;">
                    <span style="border:1px solid #e9edf3; padding:5px 7px; border-radius:4px; font-size:8px; color:#8490a3;">Máy chiếu</span>
                    <span style="border:1px solid #e9edf3; padding:5px 7px; border-radius:4px; font-size:8px; color:#8490a3;">Điều hòa</span>
                </div>
                <div style="display:flex; gap:8px; border-top:1px solid #edf0f5; padding-top:16px;">
                    <a href="/Rooms/Detail" class="btn-sb" style="flex:1; font-size:10px;">Xem chi tiết</a>
                    <a href="/Booking/Index" class="btn-sb primary" style="flex:1; font-size:10px;">Đặt phòng <i class="bi bi-arrow-right"></i></a>
                </div>
            </div>
        </article>
    }
</div>
```

## File: `SpaceBook.Web\Views\Settings\Index.cshtml`
```html
@{
    ViewData["Title"] = "Cài đặt hệ thống";
}

<div class="sb-page-heading">
    <div>
        <h1>Cài đặt hệ thống</h1>
        <p>Thiết lập quy định đặt phòng và thông báo.</p>
    </div>
</div>

<form class="sb-panel" style="padding:25px; max-width:900px;" onsubmit="event.preventDefault(); showToast('Đã lưu cài đặt mẫu');">
    <h2 style="margin-top:0;">Quy định đặt phòng</h2>
    <div class="sb-form-grid">
        <label class="sb-field"><span>Thời gian đặt trước tối đa (ngày)</span><input type="number" value="30" min="1" /></label>
        <label class="sb-field"><span>Thời gian hủy trước giờ sử dụng (giờ)</span><input type="number" value="2" min="1" /></label>
        <label class="sb-field"><span>Giờ mở cửa</span><input type="time" value="07:00" /></label>
        <label class="sb-field"><span>Giờ đóng cửa</span><input type="time" value="21:00" /></label>
    </div>
    <label style="display:flex; gap:7px; align-items:center; font-size:11px; color:#7f8ba1; margin-top:20px;">
        <input type="checkbox" checked /> Gửi thông báo khi có kết quả xét duyệt
    </label>
    <div class="sb-form-actions">
        <button type="submit" class="btn-sb primary">Lưu cài đặt</button>
    </div>
</form>
```

## File: `SpaceBook.Web\Views\Shared\Error.cshtml`
```html
@model ErrorViewModel
@{
    ViewData["Title"] = "Error";
}

<h1 class="text-danger">Error.</h1>
<h2 class="text-danger">An error occurred while processing your request.</h2>

@if (Model.ShowRequestId)
{
    <p>
        <strong>Request ID:</strong> <code>@Model.RequestId</code>
    </p>
}

<h3>Development Mode</h3>
<p>
    Swapping to <strong>Development</strong> environment will display more detailed information about the error that occurred.
</p>
<p>
    <strong>The Development environment shouldn't be enabled for deployed applications.</strong>
    It can result in displaying sensitive information from exceptions to end users.
    For local debugging, enable the <strong>Development</strong> environment by setting the <strong>ASPNETCORE_ENVIRONMENT</strong> environment variable to <strong>Development</strong>
    and restarting the app.
</p>

```

## File: `SpaceBook.Web\Views\Shared\_Layout.cshtml`
```html
@using Microsoft.AspNetCore.Http
@{
    var role = Context.Session.GetString("Role") ?? "manager";
    var fullName = Context.Session.GetString("FullName") ?? "Khách";
    var roleLabel = role == "admin" ? "Quản trị viên"
                  : role == "user" ? "Sinh viên" : "Nhân viên quản lý";
    var initials = string.Join("", fullName.Split(' ').TakeLast(2).Select(x => x[0]));
    var currentController = ViewContext.RouteData.Values["controller"]?.ToString() ?? "";
    var currentAction = ViewContext.RouteData.Values["action"]?.ToString() ?? "";

    // Menu theo role — port từ navs[role] trong App.tsx
    var navs = new Dictionary<string, (string id, string label, string icon, string action)[]>
            {
                ["manager"] = new[] {
            ("Dashboard", "Tổng quan", "grid", "Index"),
            ("Rooms", "Quản lý phòng", "door", "Index"),
            ("Requests", "Yêu cầu đặt phòng", "file", "Index"),
            ("Calendar", "Lịch sử dụng phòng", "calendar", "Index"),
            ("Requests", "Lịch sử xét duyệt", "history", "History"), // Chỉ định Action là History
        },
                ["user"] = new[] {
            ("Dashboard", "Tổng quan", "grid", "Index"),
            ("Search", "Tìm kiếm phòng", "search", "Index"),
            ("MyBookings", "Lịch đặt phòng của tôi", "calendar", "Index"),
            ("MyBookings", "Lịch sử đặt phòng", "history", "History"),
        },
                ["admin"] = new[] {
            ("Dashboard", "Tổng quan hệ thống", "grid", "Index"),
            ("Entities", "Quản lý tài khoản", "users", "Index"),
            ("Rooms", "Quản lý phòng học", "door", "Index"),
            ("Entities", "Quản lý tòa nhà", "building", "Index"),
            ("Entities", "Quản lý loại phòng", "book", "Index"),
            ("Entities", "Quản lý thiết bị", "monitor", "Index"),
            ("Requests", "Quản lý đặt phòng", "calendar", "Index"),
            ("Analytics", "Báo cáo thống kê", "chart", "Index"),
            ("AIForecast", "Dự báo kín phòng", "chart", "Index"),
            ("Settings", "Cài đặt hệ thống", "settings", "Index"),
        }
            };
    var menu = navs.GetValueOrDefault(role) ?? navs["user"];
}
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@ViewData["Title"] — SpaceBook</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700;800&display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" rel="stylesheet" />
    <link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
    @await RenderSectionAsync("Styles", required: false)
</head>
<body>
    <div class="app-shell">

        <!-- ================= SIDEBAR ================= -->
        <aside class="sb-sidebar">
            <a class="sb-brand" asp-controller="Dashboard" asp-action="Index">
                <span class="sb-brand-icon"><i class="bi bi-book"></i></span>
                SpaceBook<span class="sb-brand-period">.</span>
            </a>

            <div class="sb-workspace">
                <span class="sb-workspace-icon"><i class="bi bi-building"></i></span>
                <div>
                    <strong>Đại học SpaceBook</strong>
                    <small>Hệ thống quản lý phòng học</small>
                </div>
            </div>

            <div class="sb-nav-label">KHÔNG GIAN LÀM VIỆC</div>
            <nav class="sb-nav">
                @foreach (var item in menu)
                {
                    // Check active dựa trên cả Controller và Action
                    var isActive = currentController == item.id && currentAction == item.action;

                    <a class="sb-nav-item @(isActive ? "active" : "")"
                       asp-controller="@item.id" asp-action="@item.action">
                        <!-- Sử dụng item.action ở đây -->
                        <i class="bi bi-@IconClass(item.icon)"></i>
                        <span>@item.label</span>
                        @if (item.id == "Requests" && item.action == "Index")
                        {
                            <b>12</b>
                        }
                        @if (isActive && !(item.id == "Requests" && item.action == "Index"))
                        {
                            <span class="sb-active-dot"></span>
                        }
                    </a>
                }
            </nav>

            <div class="sb-nav-divider"></div>
            <div class="sb-nav-label">TÀI KHOẢN</div>
            <a class="sb-nav-item @(currentController == "Profile" ? "active" : "")"
               asp-controller="Profile" asp-action="Index">
                <i class="bi bi-person"></i><span>Thông tin cá nhân</span>
            </a>

            <div class="sb-sidebar-bottom">
                <div class="sb-help-card">
                    <span class="sb-help-circle"><i class="bi bi-question-circle"></i></span>
                    <h3>Bạn cần hỗ trợ?</h3>
                    <p>Khám phá hướng dẫn sử dụng<br />và các câu hỏi thường gặp.</p>
                    <button type="button" onclick="showHelpModal()">
                        Trung tâm hỗ trợ <i class="bi bi-arrow-right"></i>
                    </button>
                </div>
                <form asp-controller="Auth" asp-action="Logout" method="post" class="m-0">
                    <button type="submit" class="sb-logout">
                        <i class="bi bi-box-arrow-right"></i> Đăng xuất
                    </button>
                </form>
                <div class="sb-sidebar-version">
                    SpaceBook v1.0 <span>© 2024</span>
                </div>
            </div>
        </aside>

        <!-- ================= MAIN ================= -->
        <div class="sb-main">
            <header class="sb-header">
                <div class="sb-breadcrumb">
                    Không gian làm việc <i class="bi bi-chevron-right"></i>
                    <strong>@ViewData["Title"]</strong>
                </div>
                <div class="sb-header-right">
                    <div class="sb-role-switch">
                        <span class="sb-online-dot"></span>
                        <form asp-controller="Auth" asp-action="SwitchRole" method="post" class="m-0">
                            <select name="role" onchange="this.form.submit()" aria-label="Chuyển vai trò">
                                <option value="manager" selected="@(role == "manager")">Nhân viên quản lý</option>
                                <option value="user" selected="@(role == "user")">Người đặt phòng</option>
                                <option value="admin" selected="@(role == "admin")">Quản trị viên</option>
                            </select>
                        </form>
                    </div>

                    <div class="sb-notification-wrap">
                        <button type="button" class="sb-icon-btn sb-bell" onclick="toggleNotice()">
                            <i class="bi bi-bell"></i><i class="sb-bell-dot"></i>
                        </button>
                        <div class="sb-notification-popover" id="noticePopover" hidden>
                            <h3>Thông báo mới</h3>
                            <p>Nguyễn Văn An vừa gửi yêu cầu đặt phòng A101.</p>
                            <small>25 phút trước</small>
                            <a asp-controller="Requests" asp-action="Index" class="sb-text-link">Xem yêu cầu →</a>
                        </div>
                    </div>

                    <span class="sb-header-divider"></span>

                    <a class="sb-user-profile" asp-controller="Profile" asp-action="Index">
                        <span class="sb-avatar">@initials</span>
                        <div>
                            <strong>@fullName</strong>
                            <small>@roleLabel</small>
                        </div>
                        <i class="bi bi-chevron-right sb-user-chev"></i>
                    </a>
                </div>
            </header>

            <main class="sb-content">
                @RenderBody()
                <footer class="sb-footer">
                    <span>© 2024 SpaceBook. Hệ thống quản lý và đặt phòng học.</span>
                    <span>
                        <i></i> Hệ thống hoạt động ổn định
                        <span class="sb-footer-divider">|</span>
                        <button type="button" onclick="showHelpModal()">Trợ giúp & hỗ trợ</button>
                    </span>
                </footer>
            </main>
        </div>
    </div>

    <!-- Toast -->
    <div class="sb-toast" id="sbToast" hidden>
        <span><i class="bi bi-check-lg"></i></span>
        <span id="sbToastMsg"></span>
        <button type="button" class="sb-icon-btn" onclick="hideToast()"><i class="bi bi-x-lg"></i></button>
    </div>

    <!-- Modal help (dùng chung) -->
    <div class="sb-modal-overlay" id="helpModal" hidden onclick="if(event.target.id==='helpModal')hideHelpModal()">
        <div class="sb-modal" onclick="event.stopPropagation()">
            <button type="button" class="sb-modal-close sb-icon-btn" onclick="hideHelpModal()">
                <i class="bi bi-x-lg"></i>
            </button>
            <h2>Trung tâm hỗ trợ SpaceBook</h2>
            <p>Chọn vai trò ở thanh trên cùng để trải nghiệm các luồng:</p>
            <div class="sb-help-flow">
                <strong>01 · Người đặt phòng</strong>
                <p>Tìm phòng → Chi tiết → Đặt phòng → Theo dõi yêu cầu.</p>
                <strong>02 · Nhân viên quản lý</strong>
                <p>Yêu cầu đặt phòng → Chi tiết → Phê duyệt hoặc từ chối.</p>
                <strong>03 · Quản trị viên</strong>
                <p>Quản lý phòng → Thêm phòng → Lưu → Xem danh sách.</p>
            </div>
            <div class="sb-info-note">
                Đây là prototype sử dụng dữ liệu mẫu trong phiên. Không kết nối API hay lưu trữ dữ liệu thật.
            </div>
        </div>
    </div>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
    <script src="~/js/site.js" asp-append-version="true"></script>
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>

@functions {
    // Map icon Figma → Bootstrap Icons
    string IconClass(string name) => name switch
    {
        "grid" => "grid-1x2",
        "door" => "door-open",
        "calendar" => "calendar3",
        "file" => "file-earmark-text",
        "history" => "clock-history",
        "user" => "person",
        "users" => "people",
        "building" => "building",
        "chart" => "bar-chart-line",
        "settings" => "gear",
        "search" => "search",
        _ => "circle"
    };
}
```

## File: `SpaceBook.Web\Views\Shared\_Layout.cshtml.css`
```css
/* Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
for details on configuring this project to bundle and minify static web assets. */

a.navbar-brand {
  white-space: normal;
  text-align: center;
  word-break: break-all;
}

a {
  color: #0077cc;
}

.btn-primary {
  color: #fff;
  background-color: #1b6ec2;
  border-color: #1861ac;
}

.nav-pills .nav-link.active, .nav-pills .show > .nav-link {
  color: #fff;
  background-color: #1b6ec2;
  border-color: #1861ac;
}

.border-top {
  border-top: 1px solid #e5e5e5;
}
.border-bottom {
  border-bottom: 1px solid #e5e5e5;
}

.box-shadow {
  box-shadow: 0 .25rem .75rem rgba(0, 0, 0, .05);
}

button.accept-policy {
  font-size: 1rem;
  line-height: inherit;
}

.footer {
  position: absolute;
  bottom: 0;
  width: 100%;
  white-space: nowrap;
  line-height: 60px;
}

```

## File: `SpaceBook.Web\Views\Shared\_ValidationScriptsPartial.cshtml`
```html
<script src="~/lib/jquery-validation/dist/jquery.validate.min.js"></script>
<script src="~/lib/jquery-validation-unobtrusive/jquery.validate.unobtrusive.min.js"></script>

```

## File: `SpaceBook.Web\wwwroot\css\site.css`
```css
/* ============ BASE ============ */
:root {
    --sb-blue: #2563eb;
    --sb-blue-dark: #1e4fc0;
    --sb-text: #243047;
    --sb-text-muted: #8a96a9;
    --sb-border: #e7eaf0;
    --sb-bg: #f5f7fb;
}

* {
    box-sizing: border-box;
}

body {
    font-family: "Inter", sans-serif !important;
    color: var(--sb-text);
    background: var(--sb-bg);
    font-size: 13px;
    -webkit-font-smoothing: antialiased;
    margin: 0;
}

button, a, select {
    cursor: pointer;
}

a {
    text-decoration: none;
    color: inherit;
}

button {
    transition: background .15s, color .15s, box-shadow .15s;
    border: 0;
    background: none;
}

    button:disabled {
        cursor: not-allowed;
        opacity: .45;
    }

input, select, textarea {
    border: 1px solid #e2e7ef;
    border-radius: 7px;
    background: #fff;
    padding: 10px 12px;
    font-size: 12px;
    color: #344054;
    outline: none;
    min-width: 0;
    width: 100%;
}

    input:focus, select:focus, textarea:focus {
        border-color: #6290f5;
        box-shadow: 0 0 0 3px #2563eb12;
    }

    input[type="checkbox"] {
        accent-color: var(--sb-blue);
        width: 14px;
        height: 14px;
        padding: 0;
        width: auto;
    }

    input:disabled {
        background: #f2f4f7;
        color: #98a2b3;
    }

textarea {
    resize: vertical;
    min-height: 100px;
}

h1 {
    font-size: 26px;
    font-weight: 700;
    letter-spacing: -0.8px;
    line-height: 1.4;
}

h2 {
    font-size: 15px;
    font-weight: 650;
    letter-spacing: -0.25px;
}

h3 {
    font-weight: 600;
}

small {
    font-size: 11px;
}

hr {
    border: 0;
    border-top: 1px solid #edf0f4;
    margin: 24px 0;
}

/* ============ SHELL ============ */
.app-shell {
    min-height: 100vh;
}

.sb-sidebar {
    width: 244px;
    position: fixed;
    inset: 0 auto 0 0;
    background: #fff;
    border-right: 1px solid var(--sb-border);
    padding: 30px 18px 0;
    display: flex;
    flex-direction: column;
    z-index: 30;
    overflow-y: auto;
}

.sb-brand {
    display: flex;
    align-items: center;
    font-size: 26px;
    font-weight: 750;
    letter-spacing: -1.2px;
    color: #202e49;
    gap: 9px;
    padding: 0 12px;
    text-decoration: none;
}

.sb-brand-icon {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 35px;
    height: 36px;
    background: var(--sb-blue);
    border-radius: 9px;
    color: #fff;
    box-shadow: 0 3px 6px #2563eb20;
    font-size: 18px;
}

.sb-brand-period {
    color: var(--sb-blue);
    margin-left: -9px;
}

.sb-workspace {
    margin: 32px 1px 28px;
    display: flex;
    align-items: center;
    gap: 10px;
    background: #f8fafc;
    padding: 13px 10px;
    border: 1px solid #e8edf3;
    border-radius: 9px;
}

.sb-workspace-icon {
    color: #6d7d96;
    width: 30px;
    display: flex;
    justify-content: center;
    font-size: 20px;
}

.sb-workspace strong {
    font-size: 11.5px;
    display: block;
    font-weight: 650;
}

.sb-workspace small {
    display: block;
    font-size: 9.5px;
    color: #8a96a8;
    margin-top: 4px;
}

.sb-nav-label {
    font-size: 9px;
    font-weight: 650;
    letter-spacing: 1.1px;
    color: #9aa5b5;
    padding: 0 14px;
    margin-bottom: 12px;
}

.sb-nav-item {
    height: 44px;
    width: 100%;
    display: flex;
    align-items: center;
    gap: 12px;
    padding: 0 14px;
    margin-bottom: 6px;
    color: #68758a;
    border-radius: 7px;
    text-align: left;
    font-size: 12px;
    font-weight: 500;
    white-space: nowrap;
    text-decoration: none;
}

    .sb-nav-item:hover {
        background: #f5f7fb;
        color: var(--sb-blue);
    }

    .sb-nav-item.active {
        background: #edf3ff;
        color: var(--sb-blue);
        font-weight: 650;
    }

    .sb-nav-item i {
        font-size: 16px;
        width: 18px;
        text-align: center;
    }

    .sb-nav-item b {
        margin-left: auto;
        font-weight: 600;
        background: #fff2db;
        color: #d69225;
        font-size: 10px;
        padding: 2px 6px;
        border-radius: 5px;
    }

.sb-active-dot {
    width: 5px;
    height: 5px;
    border-radius: 50%;
    background: var(--sb-blue);
    margin-left: auto;
}

.sb-nav-divider {
    height: 1px;
    background: #edf0f5;
    margin: 20px 10px 22px;
}

.sb-sidebar-bottom {
    margin-top: auto;
    padding-top: 30px;
}

.sb-help-card {
    background: linear-gradient(120deg, #f1f5ff, #f8faff);
    border: 1px solid #e7edfb;
    border-radius: 10px;
    padding: 16px;
    margin: 0 4px 20px;
}

.sb-help-circle {
    display: flex;
    color: #527bde;
    margin-bottom: 9px;
    font-size: 20px;
}

.sb-help-card h3 {
    font-size: 12px;
    margin-bottom: 6px;
}

.sb-help-card p {
    font-size: 10px;
    color: #8490a4;
    line-height: 1.8;
    margin: 0;
}

.sb-help-card button {
    display: flex;
    gap: 9px;
    align-items: center;
    color: #4770c8;
    font-size: 10px;
    font-weight: 600;
    margin-top: 12px;
}

.sb-logout {
    display: flex;
    align-items: center;
    gap: 12px;
    color: #778296;
    padding: 4px 15px 23px;
    font-size: 12px;
    width: 100%;
    text-align: left;
}

.sb-sidebar-version {
    display: flex;
    justify-content: space-between;
    border-top: 1px solid #edf0f5;
    padding: 17px 10px;
    color: #a0a9b8;
    font-size: 9px;
}

/* ============ MAIN ============ */
.sb-main {
    margin-left: 244px;
}

.sb-header {
    height: 77px;
    background: #fff;
    border-bottom: 1px solid var(--sb-border);
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 0 32px;
    gap: 20px;
}

.sb-breadcrumb {
    display: flex;
    align-items: center;
    gap: 12px;
    color: #94a0b2;
    font-size: 11px;
}

    .sb-breadcrumb strong {
        font-weight: 500;
        color: #536178;
    }

.sb-header-right {
    display: flex;
    align-items: center;
    gap: 22px;
}

.sb-role-switch {
    display: flex;
    align-items: center;
    background: #f8fafc;
    border: 1px solid #e9edf3;
    border-radius: 6px;
    padding-left: 10px;
}

.sb-online-dot {
    height: 6px;
    width: 6px;
    border-radius: 50%;
    background: #21a679;
}

.sb-role-switch select {
    background: transparent;
    border: 0;
    font-size: 10px;
    padding: 8px;
    width: auto;
}

.sb-icon-btn {
    display: flex;
    align-items: center;
    justify-content: center;
    color: #7d899d;
    padding: 5px;
    border-radius: 5px;
}

    .sb-icon-btn:hover {
        background: #edf3ff;
    }

.sb-bell {
    position: relative;
    font-size: 18px;
}

.sb-bell-dot {
    position: absolute;
    right: 6px;
    top: 3px;
    width: 5px;
    height: 5px;
    background: #ee745f;
    border: 1px solid #fff;
    border-radius: 50%;
}

.sb-header-divider {
    height: 30px;
    width: 1px;
    background: #e8ecf2;
}

.sb-avatar {
    width: 36px;
    height: 36px;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    background: #e7edfa;
    color: #4d6dab;
    border: 3px solid #f5f7fb;
    border-radius: 50%;
    font-size: 11px;
    font-weight: 650;
    flex-shrink: 0;
}

.sb-user-profile {
    display: flex;
    align-items: center;
    gap: 10px;
    text-align: left;
    color: inherit;
}

    .sb-user-profile strong {
        display: block;
        font-size: 11px;
        font-weight: 600;
    }

    .sb-user-profile small {
        display: block;
        font-size: 9px;
        color: #8b97a8;
        margin-top: 3px;
    }

.sb-user-chev {
    color: #96a0b0;
    margin-left: 6px;
    font-size: 12px;
}

.sb-notification-wrap {
    position: relative;
}

.sb-notification-popover {
    position: absolute;
    right: -30px;
    top: 44px;
    width: 290px;
    background: #fff;
    border: 1px solid #e5e7eb;
    border-radius: 12px;
    padding: 20px;
    box-shadow: 0 10px 35px #21304b18;
    z-index: 50;
}

    .sb-notification-popover h3 {
        font-size: 13px;
    }

    .sb-notification-popover p {
        margin: 12px 0;
        line-height: 1.6;
        font-size: 11px;
    }

    .sb-notification-popover small {
        display: block;
        color: #8b97a8;
        margin-bottom: 12px;
        font-size: 9px;
    }

.sb-content {
    padding: 29px 32px 0;
    max-width: 1800px;
    margin: auto;
}

/* ============ SHARED ============ */
.sb-page-heading {
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-bottom: 26px;
    gap: 20px;
    min-height: 66px;
}

    .sb-page-heading h1 {
        display: flex;
        align-items: center;
        gap: 11px;
        margin: 0;
    }

    .sb-page-heading p {
        font-size: 11px;
        color: var(--sb-text-muted);
        margin: 7px 0 0;
    }

.sb-heading-dot {
    width: 7px;
    height: 7px;
    border-radius: 50%;
    background: #3fae87;
}

.sb-heading-actions {
    display: flex;
    gap: 10px;
    align-items: center;
    align-self: flex-end;
    margin-bottom: 5px;
}

.sb-eyebrow {
    font-size: 8px;
    font-weight: 650;
    letter-spacing: 1.2px;
    color: #8290a6;
    margin-bottom: 7px;
}

.sb-date-pill {
    border: 1px solid #e3e8f0;
    border-radius: 6px;
    background: #fff;
    padding: 9px 11px;
    display: flex;
    align-items: center;
    gap: 7px;
    color: #6e7b90;
    font-size: 10px;
    white-space: nowrap;
}

.btn-sb {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    gap: 8px;
    padding: 9px 14px;
    background: #fff;
    border: 1px solid #dde3ed;
    border-radius: 6px;
    color: #5a687e;
    font-size: 11px;
    font-weight: 550;
    white-space: nowrap;
    min-height: 35px;
    text-decoration: none;
}

    .btn-sb:hover {
        background: #f5f8ff;
        border-color: #b8c9ed;
        color: #5a687e;
    }

    .btn-sb.primary {
        background: var(--sb-blue);
        border-color: var(--sb-blue);
        color: #fff;
        box-shadow: 0 2px 3px #2563eb12;
    }

        .btn-sb.primary:hover {
            background: var(--sb-blue-dark);
            color: #fff;
        }

    .btn-sb.danger {
        color: #dc4c4c;
        background: #fff6f6;
        border-color: #f6d2d2;
    }

    .btn-sb.full {
        width: 100%;
    }

.sb-panel {
    background: #fff;
    border: 1px solid #e6eaf0;
    border-radius: 10px;
    box-shadow: 0 2px 4px #1c335404;
    overflow: hidden;
}

/* ============ STATS ============ */
.sb-stats {
    display: grid;
    grid-template-columns: repeat(4, 1fr);
    gap: 18px;
    margin-bottom: 23px;
}

.sb-stat {
    border: 1px solid var(--sb-border);
    border-radius: 10px;
    background: #fff;
    padding: 18px 20px 16px;
    text-align: left;
    box-shadow: 0 2px 3px #26395502;
    color: inherit;
}

    .sb-stat:hover {
        border-color: #a9c4ff;
        box-shadow: 0 4px 15px #2563eb08;
    }

.sb-stat-top {
    display: flex;
    align-items: center;
    justify-content: space-between;
    font-size: 11px;
    color: #758198;
    font-weight: 500;
}

.sb-stat-icon {
    width: 34px;
    height: 34px;
    display: flex;
    align-items: center;
    justify-content: center;
    border-radius: 8px;
    color: #4b7fed;
    background: #edf3ff;
    font-size: 17px;
}

    .sb-stat-icon.s1 {
        background: #edf9f4;
        color: #29a97c;
    }

    .sb-stat-icon.s2 {
        background: #fff8e8;
        color: #dfaa40;
    }

    .sb-stat-icon.s3 {
        background: #f2efff;
        color: #9570df;
    }

.sb-stat-value {
    display: flex;
    align-items: center;
    gap: 13px;
    font-size: 31px;
    letter-spacing: -0.8px;
    font-weight: 650;
    line-height: 1;
    margin: 10px 0 13px;
    color: #24334b;
}

.sb-trend {
    font-size: 9px;
    color: #2ba77c;
    letter-spacing: 0;
    font-weight: 500;
    background: #eef9f3;
    padding: 3px 5px;
    border-radius: 4px;
}

    .sb-trend.neutral {
        background: #fff7e8;
        color: #d7a03d;
    }

.sb-stat p {
    font-size: 9px;
    color: #9aa4b3;
    margin: 0;
    display: flex;
    align-items: center;
    justify-content: space-between;
}

/* ============ TABLE ============ */
.sb-table-scroll {
    overflow-x: auto;
}

.sb-table {
    width: 100%;
    border-collapse: collapse;
    text-align: left;
    white-space: nowrap;
}

    .sb-table th {
        font-size: 9px;
        font-weight: 500;
        color: #8a96a8;
        background: #fafbfd;
        border-top: 1px solid #edf0f5;
        border-bottom: 1px solid #edf0f5;
        padding: 11px 18px;
    }

    .sb-table td {
        padding: 13px 18px;
        border-bottom: 1px solid #f0f2f6;
        font-size: 10px;
        color: #627087;
    }

    .sb-table tr:last-child td {
        border-bottom: 0;
    }

    .sb-table tbody tr:hover {
        background: #fafcff;
    }

    .sb-table td strong {
        font-size: 10px;
        font-weight: 550;
        color: #43516a;
    }

    .sb-table td small {
        display: block;
        color: #99a3b3;
        font-size: 8px;
        margin-top: 5px;
    }

/* ============ BADGES ============ */
.sb-badge {
    display: inline-flex;
    align-items: center;
    gap: 5px;
    padding: 4px 7px;
    line-height: 1;
    border: 1px solid transparent;
    border-radius: 4px;
    font-size: 8px;
    font-weight: 500;
    white-space: nowrap;
}

    .sb-badge::before {
        content: "";
        width: 4px;
        height: 4px;
        border-radius: 50%;
        background: currentColor;
    }

    .sb-badge.amber {
        background: #fffaee;
        color: #ce9a31;
        border-color: #fbeac3;
    }

    .sb-badge.green {
        background: #eefaf4;
        color: #39a67e;
        border-color: #d5f0e2;
    }

    .sb-badge.red {
        background: #fff2f2;
        color: #d66b6b;
        border-color: #f8dddd;
    }

    .sb-badge.gray {
        background: #f2f4f7;
        color: #8b95a3;
    }

    .sb-badge.blue {
        background: #eef4ff;
        color: #5480d4;
    }

.sb-text-link {
    color: #4779dc;
    font-size: 10px;
    font-weight: 500;
    display: inline-flex;
    align-items: center;
    gap: 7px;
}

    .sb-text-link:hover {
        text-decoration: underline;
        color: #4779dc;
    }

/* ============ TOAST / MODAL ============ */
.sb-toast {
    position: fixed;
    bottom: 24px;
    right: 24px;
    background: #1e3a2f;
    color: #fff;
    padding: 13px 18px;
    border-radius: 9px;
    display: flex;
    align-items: center;
    gap: 10px;
    font-size: 11px;
    font-weight: 500;
    box-shadow: 0 12px 30px #1b29414a;
    z-index: 200;
}

    .sb-toast > span:first-child {
        width: 22px;
        height: 22px;
        border-radius: 50%;
        background: #41b688;
        display: flex;
        align-items: center;
        justify-content: center;
        flex-shrink: 0;
    }

    .sb-toast .sb-icon-btn {
        color: #ffffff99;
        margin-left: 8px;
    }

.sb-modal-overlay {
    position: fixed;
    inset: 0;
    background: #1b294166;
    backdrop-filter: blur(2px);
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 20px;
    z-index: 100;
}

.sb-modal {
    background: #fff;
    border-radius: 12px;
    width: 100%;
    max-width: 460px;
    padding: 28px;
    position: relative;
    box-shadow: 0 25px 60px #1b294135;
    max-height: 90vh;
    overflow-y: auto;
}

    .sb-modal h2 {
        font-size: 17px;
        margin-bottom: 12px;
    }

    .sb-modal > p {
        font-size: 11px;
        color: var(--sb-text-muted);
        line-height: 1.7;
        margin-bottom: 18px;
    }

.sb-modal-close {
    position: absolute;
    top: 14px;
    right: 14px;
}

.sb-help-flow {
    background: #f8fafc;
    border-radius: 9px;
    padding: 16px;
    margin: 12px 0;
    font-size: 11px;
    line-height: 1.9;
}

    .sb-help-flow strong {
        color: var(--sb-blue);
        display: block;
        margin-top: 10px;
    }

        .sb-help-flow strong:first-child {
            margin-top: 0;
        }

.sb-info-note {
    background: #f1f6ff;
    border: 1px solid #e1ebff;
    border-radius: 7px;
    padding: 12px 14px;
    font-size: 10px;
    line-height: 1.7;
    color: #6681b5;
    margin-top: 16px;
}

    .sb-info-note.danger {
        background: #fff6f6;
        border-color: #f8dddd;
        color: #d06a6a;
    }

/* ============ FOOTER ============ */
.sb-footer {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 24px 0 20px;
    color: #a2acba;
    font-size: 8px;
    gap: 15px;
}

    .sb-footer > span:last-child {
        display: flex;
        align-items: center;
        gap: 6px;
    }

    .sb-footer i {
        height: 4px;
        width: 4px;
        background: #4db58c;
        border-radius: 50%;
    }

.sb-footer-divider {
    margin: 0 5px;
    color: #d3dae4;
}

.sb-footer button {
    color: inherit;
    font-size: inherit;
}

/* ============ FORM ============ */
.sb-field {
    display: flex;
    flex-direction: column;
    gap: 9px;
    margin-bottom: 18px;
}

    .sb-field > span {
        font-size: 11px;
        font-weight: 550;
        color: #647188;
    }

.sb-form-grid {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 21px;
}

    .sb-form-grid .sb-field {
        margin-bottom: 0;
    }

.sb-form-actions {
    display: flex;
    justify-content: flex-end;
    gap: 10px;
    padding-top: 22px;
    border-top: 1px solid #edf0f5;
    margin-top: 22px;
}

/* ============ RESPONSIVE ============ */
@media (max-width: 1024px) {
    .sb-sidebar {
        transform: translateX(-100%);
        transition: transform .3s;
    }

        .sb-sidebar.open {
            transform: none;
        }

    .sb-main {
        margin-left: 0;
    }

    .sb-stats, .sb-form-grid {
        grid-template-columns: 1fr;
    }

    /* Modal icons */
    .sb-modal-symbol {
        width: 58px;
        height: 58px;
        border-radius: 50%;
        display: flex;
        align-items: center;
        justify-content: center;
        margin-bottom: 18px;
        font-size: 26px;
    }

        .sb-modal-symbol.blue {
            background: #edf3ff;
            color: #4779dc;
        }

        .sb-modal-symbol.red {
            background: #fff2f2;
            color: #d66b6b;
        }
}

```

## File: `SpaceBook.Web\wwwroot\js\site.js`
```js
// Toast helper — dùng chung toàn app
function showToast(msg) {
    var toast = document.getElementById('sbToast');
    document.getElementById('sbToastMsg').textContent = msg;
    toast.hidden = false;
    clearTimeout(window.__sbToastTimer);
    window.__sbToastTimer = setTimeout(hideToast, 4000);
}
function hideToast() { document.getElementById('sbToast').hidden = true; }

// Notification popover
function toggleNotice() {
    var p = document.getElementById('noticePopover');
    p.hidden = !p.hidden;
}
document.addEventListener('click', function (e) {
    var wrap = document.querySelector('.sb-notification-wrap');
    var pop = document.getElementById('noticePopover');
    if (pop && !pop.hidden && wrap && !wrap.contains(e.target)) pop.hidden = true;
});

// Help modal
function showHelpModal() { document.getElementById('helpModal').hidden = false; }
function hideHelpModal() { document.getElementById('helpModal').hidden = true; }

// Confirm modal helper (dùng cho approve/reject/delete)
function openConfirmModal(htmlContent, onConfirm) {
    var overlay = document.createElement('div');
    overlay.className = 'sb-modal-overlay';
    overlay.innerHTML = '<div class="sb-modal">' + htmlContent + '</div>';
    overlay.addEventListener('click', function (e) {
        if (e.target === overlay) overlay.remove();
    });
    document.body.appendChild(overlay);
    overlay.querySelectorAll('[data-confirm]').forEach(function (btn) {
        btn.addEventListener('click', function () { onConfirm(); overlay.remove(); });
    });
    overlay.querySelectorAll('[data-cancel]').forEach(function (btn) {
        btn.addEventListener('click', function () { overlay.remove(); });
    });
}

// Đọc TempData/Toast từ server (nếu có)
document.addEventListener('DOMContentLoaded', function () {
    var flash = document.body.dataset.flash;
    if (flash) showToast(flash);
});
```

