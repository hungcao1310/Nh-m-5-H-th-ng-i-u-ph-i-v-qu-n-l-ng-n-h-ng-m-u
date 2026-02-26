// File: Controllers/BloodBankController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BloodBankManager.Data;
using BloodBankManager.Models;
using BloodBankManager.DTOs;
using BloodBankManager.Services;

namespace BloodBankManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BloodBankController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BloodBankController(AppDbContext context)
        {
            _context = context;
        }

        // API 1: Lấy danh sách túi máu sắp hết hạn (<= 7 ngày)
        [HttpGet("expiring-warning")]
        public async Task<IActionResult> GetExpiringBagsWarning()
        {
            var today = DateTime.Now;
            var warningThreshold = today.AddDays(7);

            var expiringBags = await _context.BloodBags
                .Where(b => b.IsAvailable
                         && b.ExpiryDate >= today
                         && b.ExpiryDate <= warningThreshold)
                .OrderBy(b => b.ExpiryDate) // Sắp xếp túi hết hạn gần nhất lên đầu
                .ToListAsync();

            if (!expiringBags.Any())
                return Ok(new { message = "Kho không có túi máu nào sắp hết hạn trong 7 ngày tới." });

            return Ok(expiringBags);
        }

        // API 2: Xuất kho máu (Áp dụng Compatibility Logic & FIFO)
        [HttpPost("dispatch")]
        public async Task<IActionResult> DispatchBlood([FromBody] DispatchRequestDTO request)
        {
            if (!CompatibilityLogic.AllowedDonors.ContainsKey(request.PatientBloodType))
                return BadRequest("Nhóm máu bệnh nhân không hợp lệ.");

            var allowedBloodTypes = CompatibilityLogic.AllowedDonors[request.PatientBloodType];

            var availableBags = await _context.BloodBags
                .Where(b => b.IsAvailable
                         && allowedBloodTypes.Contains(b.BloodType)
                         && b.ExpiryDate > DateTime.Now)
                .OrderBy(b => b.ExpiryDate) // FIFO: Ưu tiên xuất túi sắp hết hạn nhất
                .Take(request.Quantity)
                .ToListAsync();

            if (availableBags.Count < request.Quantity)
            {
                return BadRequest(new
                {
                    message = "Cảnh báo thiếu máu!",
                    detail = $"Kho chỉ còn {availableBags.Count} túi máu tương thích."
                });
            }

            foreach (var bag in availableBags)
            {
                bag.IsAvailable = false; // Đánh dấu đã xuất
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Xuất kho thành công!",
                dispatchedBags = availableBags
            });
        }
    }
}