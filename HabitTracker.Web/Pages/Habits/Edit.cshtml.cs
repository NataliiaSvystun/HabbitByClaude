using HabitTracker.Application.DTOs;
using HabitTracker.Application.Exceptions;
using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Enums;
using HabitTracker.Web.Extensions;
using HabitTracker.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HabitTracker.Web.Pages.Habits;

[Authorize]
public class EditModel(IHabitService habitService) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public HabitFormViewModel Input { get; set; } = new();

    public HabitDto? Habit { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken ct)
    {
        Habit = await habitService.GetByIdAsync(User.GetUserId(), Id, ct);
        Input = new HabitFormViewModel
        {
            Name = Habit.Name,
            Description = Habit.Description,
            StartDate = Habit.StartDate
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            Habit = await habitService.GetByIdAsync(User.GetUserId(), Id, ct);
            return Page();
        }

        try
        {
            await habitService.UpdateAsync(User.GetUserId(), Id, new UpdateHabitDto(Input.Name, Input.Description), ct);
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            Habit = await habitService.GetByIdAsync(User.GetUserId(), Id, ct);
            return Page();
        }

        return RedirectToPage("/Habits/Index");
    }

    public async Task<IActionResult> OnPostChangeStatusAsync(HabitStatus status, CancellationToken ct)
    {
        await habitService.ChangeStatusAsync(User.GetUserId(), Id, status, ct);
        return RedirectToPage("/Habits/Edit", new { id = Id });
    }

    public async Task<IActionResult> OnPostDeleteAsync(CancellationToken ct)
    {
        await habitService.DeleteAsync(User.GetUserId(), Id, ct);
        return RedirectToPage("/Habits/Index");
    }
}
