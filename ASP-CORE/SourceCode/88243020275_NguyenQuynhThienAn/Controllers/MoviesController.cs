using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _88243020275_NguyenQuynhThienAn.Data;
using _88243020275_NguyenQuynhThienAn.Extension;
using _88243020275_NguyenQuynhThienAn.Models;

namespace _88243020275_NguyenQuynhThienAn.Controllers;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;

    public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
    {
        _context = context;
        _env = env;
        _config = config;
    }

    // ===== HÀM DÙNG CHUNG =====

    // Lưu file ảnh vào wwwroot/images, trả về đường dẫn để lưu trong CSDL
    private async Task<string> SaveImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0) return null;

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext)) return null;

        var folder = Path.Combine(_env.WebRootPath, "images");
        Directory.CreateDirectory(folder);

        var fileName = Guid.NewGuid().ToString("N") + ext;
        using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
        await file.CopyToAsync(stream);
        return "/images/" + fileName;
    }

    // Tính lại tổng tiền rồi lưu giỏ vào Session
    private void SaveCart(HoaDon hoaDon)
    {
        hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
        HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
    }

    private bool MovieExists(int id) => _context.Movies.Any(e => e.ID == id);

    // ===== CỬA HÀNG =====

    public async Task<IActionResult> Index(int? theLoai)
    {
        var phim = _context.Movies.Include(m => m.GenreObj).AsQueryable();
        if (theLoai != null)
        {
            phim = phim.Where(m => m.GenreID == theLoai);
        }

        ViewBag.TheLoais = await _context.Genres.OrderBy(g => g.Name).ToListAsync();
        ViewBag.TheLoaiDangChon = theLoai;
        return View(await phim.OrderByDescending(m => m.ID).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movies.Include(m => m.GenreObj).FirstOrDefaultAsync(m => m.ID == id);
        if (movie == null) return NotFound();
        return View(movie);
    }

    // ===== QUẢN LÝ (phải đăng nhập) =====

    [Authorize]
    public async Task<IActionResult> Manage()
    {
        return View(await _context.Movies.Include(m => m.GenreObj).OrderBy(m => m.ID).ToListAsync());
    }

    [Authorize]
    public IActionResult Create()
    {
        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
        return View(new Movie { ReleaseDate = DateTime.Today.AddMonths(1), Price = 89000, Rated = 5 });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (ModelState.IsValid)
        {
            movie.GenreID = int.Parse(movie.Genre);
            // Không upload thì dùng ảnh mặc định
            movie.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? "/images/no-image.jpg";
            _context.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
        return View(movie);
    }

    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
        return View(movie);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
    {
        if (id != movie.ID) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                movie.GenreID = int.Parse(movie.Genre);
                var newPath = await SaveImageAsync(movie.PictureUpload);
                if (newPath != null)
                    movie.PicturePath = newPath;
                else if (string.IsNullOrEmpty(movie.PicturePath))
                    movie.PicturePath = "/images/no-image.jpg";

                _context.Update(movie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(movie.ID)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Manage));
        }
        ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
        return View(movie);
    }

    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movies.Include(m => m.GenreObj).FirstOrDefaultAsync(m => m.ID == id);
        if (movie == null) return NotFound();
        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        // Phim đã có trong đơn hàng thì không xóa, để giữ lịch sử đơn
        if (await _context.ChiTietHoaDons.AnyAsync(x => x.MaMovie == id))
        {
            TempData["ThongBao"] = "Phim này đã có trong đơn hàng nên không thể xóa.";
            return RedirectToAction(nameof(Manage));
        }

        var movie = await _context.Movies.FindAsync(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Manage));
    }

    // ===== GIỎ HÀNG =====

    public ActionResult Cart()
    {
        return View("AddToCart", HttpContext.Session.Get<HoaDon>("HoaDon"));
    }

    public ActionResult AddToCart(int id)
    {
        var movie = _context.Movies.Where(x => x.ID == id).FirstOrDefault();
        if (movie == null) return RedirectToAction("Index");

        var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
        var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == id).FirstOrDefault();
        if (chiTietHoaDon == null)
        {
            hoaDon.ChiTietHoaDons.Add(new ChiTietHoaDon
            {
                MaMovie = id,
                MovieObj = movie,
                SoLuong = 1
            });
        }
        else
        {
            chiTietHoaDon.SoLuong++;
        }

        SaveCart(hoaDon);
        return View(hoaDon);
    }

    // Cập nhật số lượng; nhập 0 thì xóa khỏi giỏ
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult UpdateCart(int maMovie, int soLuong)
    {
        var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
        var chiTiet = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == maMovie);
        if (chiTiet != null)
        {
            if (soLuong <= 0)
                hoaDon.ChiTietHoaDons.Remove(chiTiet);
            else
                chiTiet.SoLuong = Math.Min(soLuong, 99);
            SaveCart(hoaDon);
        }
        return RedirectToAction(nameof(Cart));
    }

    public ActionResult RemoveFromCart(int maMovies)
    {
        var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
        var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == maMovies).FirstOrDefault();
        if (chiTietHoaDon != null)
        {
            hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
        }
        SaveCart(hoaDon);
        return View("AddToCart", hoaDon);
    }

    // ===== CHECKOUT =====

    public ActionResult Checkout()
    {
        return View(new ShippingDetail { ReleaseDate = DateTime.Today.AddDays(3) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Checkout(ShippingDetail detail)
    {
        var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
        if (hoaDon.ChiTietHoaDons.Count == 0)
        {
            ModelState.AddModelError("", "Giỏ hàng đang trống!");
        }
        if (!ModelState.IsValid) return View(detail);

        // 1. Lưu đơn hàng vào CSDL
        var order = new HoaDon { NgayLap = DateTime.Now, TongTien = hoaDon.TongTien };
        foreach (var ct in hoaDon.ChiTietHoaDons)
        {
            order.ChiTietHoaDons.Add(new ChiTietHoaDon { MaMovie = ct.MaMovie, SoLuong = ct.SoLuong });
        }
        _context.HoaDons.Add(order);
        _context.ShippingDetails.Add(detail);
        await _context.SaveChangesAsync();

        // 2. Gửi email xác nhận (lỗi email không làm mất đơn)
        var gmail = _config["Email:Address"];
        var appPassword = _config["Email:AppPassword"];
        if (!string.IsNullOrEmpty(gmail) && !string.IsNullOrEmpty(appPassword))
        {
            Func<string, string> enc = System.Net.WebUtility.HtmlEncode;
            var body = new StringBuilder()
                .AppendLine("<h2>Cảm ơn bạn đã đặt phim!</h2><ul>");
            foreach (var ct in hoaDon.ChiTietHoaDons)
            {
                var subtotal = ct.MovieObj.Price * ct.SoLuong;
                body.AppendLine($"<li>{ct.SoLuong} x {enc(ct.MovieObj.Title)}: {subtotal:N0} ₫</li>");
            }
            body.AppendLine("</ul>")
                .AppendLine($"<p>Tổng cộng: {hoaDon.TongTien:N0} ₫</p><hr />")
                .AppendLine($"<p>Giao đến:<br/>{enc(detail.Name)}<br/>{enc(detail.Address)}<br/>{enc(detail.Mobile)}</p>");

            await EmailServiceNew.SendMailGoogleSmtp(gmail, detail.Email, "Xác nhận đơn hàng An Cinema",
                body.ToString(), gmail, appPassword);
        }

        HttpContext.Session.Remove("HoaDon");
        return View("CheckoutCompleted");
    }
}
