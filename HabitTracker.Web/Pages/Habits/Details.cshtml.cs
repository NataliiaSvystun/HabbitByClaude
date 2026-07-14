using HabitTracker.Application.DTOs;
using HabitTracker.Application.Exceptions;
using HabitTracker.Application.Interfaces;
using HabitTracker.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HabitTracker.Web.Pages.Habits;

[Authorize]
public class DetailsModel(IHabitService habitService, ICheckInService checkInService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? Year { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? Month { get; set; }

    public HabitDetailsDto Details { get; private set; } = null!;

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken ct)
    {
        Details = await habitService.GetDetailsAsync(User.GetUserId(), Id, Year, Month, ct);
        return Page();
    }

    public async Task<IActionResult> OnPostCheckInAsync(CancellationToken ct)
    {
        try
        {
            await checkInService.CheckInAsync(User.GetUserId(), Id, ct);
        }
        catch (ValidationException ex)
        {
            ErrorMessage = ex.Message;
        }

        return RedirectToPage(new { id = Id });
    }

    public async Task<IActionResult> OnPostRemoveCheckInAsync(CancellationToken ct)
    {
        try
        {
            await checkInService.RemoveCheckInAsync(User.GetUserId(), Id, ct);
        }
        catch (NotFoundException ex)
        {
            ErrorMessage = ex.Message;
        }

        return RedirectToPage(new { id = Id });
    }
}
