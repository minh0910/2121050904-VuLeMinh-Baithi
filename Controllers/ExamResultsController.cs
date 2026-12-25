using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThiCongNgheThongTin.Data;
using ThiCongNgheThongTin.Models;

namespace ThiCongNgheThongTin.Controllers;

public class ExamResultsController(ApplicationDbContext db) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var results = await db.ExamResults
            .OrderByDescending(x => x.ExamDate)
            .ThenBy(x => x.FullName)
            .ToListAsync();
        return View(results);
    }

    [HttpGet]
    [Authorize(Roles = "GiaoVien")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await db.ExamResults.FindAsync(id);
        return result is null ? NotFound() : Json(result);
    }

    [HttpPost]
    [Authorize(Roles = "GiaoVien")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("StudentCode,FullName,Subject,Score,ExamDate,Note")] ExamResult result)
    {
        if (!ModelState.IsValid)
            return Json(new { success = false, errors = ModelStateErrors() });

        if (await db.ExamResults.AnyAsync(x => x.StudentCode == result.StudentCode))
            return Json(new { success = false, errors = new[] { "Mã sinh viên đã tồn tại." } });

        db.ExamResults.Add(result);
        await db.SaveChangesAsync();
        return Json(new { success = true, message = "Thêm kết quả thi thành công." });
    }

    [HttpPost]
    [Authorize(Roles = "GiaoVien")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,StudentCode,FullName,Subject,Score,ExamDate,Note")] ExamResult result)
    {
        if (id != result.Id)
            return BadRequest();
        if (!ModelState.IsValid)
            return Json(new { success = false, errors = ModelStateErrors() });

        if (await db.ExamResults.AnyAsync(x => x.StudentCode == result.StudentCode && x.Id != id))
            return Json(new { success = false, errors = new[] { "Mã sinh viên đã tồn tại." } });

        db.Entry(result).State = EntityState.Modified;
        await db.SaveChangesAsync();
        return Json(new { success = true, message = "Cập nhật kết quả thi thành công." });
    }

    [HttpPost]
    [Authorize(Roles = "GiaoVien")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await db.ExamResults.FindAsync(id);
        if (result is null)
            return NotFound();

        db.ExamResults.Remove(result);
        await db.SaveChangesAsync();
        return Json(new { success = true, message = "Xóa kết quả thi thành công." });
    }

    private IEnumerable<string> ModelStateErrors()
    {
        return ModelState.Values
            .SelectMany(x => x.Errors)
            .Select(x => string.IsNullOrEmpty(x.ErrorMessage) ? "Dữ liệu không hợp lệ." : x.ErrorMessage);
    }
}
