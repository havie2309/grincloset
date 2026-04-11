using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Skinet.Api.Data;
using Skinet.Api.DTOs;
using Skinet.Api.Extensions;
using Skinet.Api.Models;

namespace Skinet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DonationsController : ControllerBase
{
    private readonly AppDbContext _context;

    public DonationsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("time-slots")]
    [AllowAnonymous]
    public ActionResult<DonationTimeSlotsDto> GetTimeSlots()
    {
        return Ok(new DonationTimeSlotsDto(DonationTimeSlots.All));
    }

    [HttpPost("drop-off")]
    [AllowAnonymous]
    public async Task<ActionResult<DonationDropOffCreatedDto>> CreateDropOff(CreateDonationDropOffDto dto)
    {
        if (!DonationTimeSlots.All.Contains(dto.TimeSlot))
            return this.ApiError(StatusCodes.Status400BadRequest, "Please choose a valid time slot.");

        int? userId = null;
        if (User.Identity?.IsAuthenticated == true)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (!string.IsNullOrEmpty(email))
            {
                userId = await _context.Users
                    .Where(u => u.Email == email)
                    .Select(u => (int?)u.Id)
                    .FirstOrDefaultAsync();
            }
        }

        var entity = new DonationDropOff
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim(),
            TimeSlot = dto.TimeSlot,
            Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim(),
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.DonationDropOffs.Add(entity);
        await _context.SaveChangesAsync();

        return Ok(new DonationDropOffCreatedDto(
            entity.Id,
            "Thanks! Your drop-off time is saved. We will see you at Renfrow."));
    }
}
