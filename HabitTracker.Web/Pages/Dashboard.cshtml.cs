using HabitTracker.Application.DTOs;
using HabitTracker.Application.Exceptions;
using HabitTracker.Application.Interfaces;
using HabitTracker.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HabitTracker.Web.Pages;

[Authorize]
public class DashboardModel(IHabitService habitService, INotificationService notificationService) : PageModel
{
    public IReadOnlyList<HabitDto> Habits { get; private set; } = [];

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync(CancellationToken ct)
    {
        var userId = User.GetUserId();
        await notificationService.EvaluateMilestonesAsync(userId, ct);
        Habits = await habitService.GetDashboardHabitsAsync(userId, ct);
    }

    public async Task<IActionResult> OnPostCheckInAsync(Guid habitId, [FromServices] ICheckInService checkInService, CancellationToken ct)
    {
        try
        {
            await checkInService.CheckInAsync(User.GetUserId(), habitId, ct);
        }
        catch (ValidationException ex)
        {
            ErrorMessage = ex.Message;
        }

        return RedirectToPage();
    }
}
