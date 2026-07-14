using HabitTracker.Application.DTOs;
using HabitTracker.Application.Interfaces;
using HabitTracker.Domain.Enums;
using HabitTracker.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HabitTracker.Web.Pages.Habits;

[Authorize]
public class IndexModel(IHabitService habitService) : PageModel
{
    private const int PageSize = 9;

    [BindProperty(SupportsGet = true)]
    public string? SearchText { get; set; }

    [BindProperty(SupportsGet = true)]
    public HabitStatus? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool? CompletedToday { get; set; }

    [BindProperty(SupportsGet = true, Name = "Page")]
    public int PageNumber { get; set; } = 1;

    public PagedResult<HabitDto> Result { get; private set; } = new([], 0, 1, PageSize);

    public int TotalPages => Result.TotalCount == 0 ? 1 : (int)Math.Ceiling(Result.TotalCount / (double)PageSize);

    public async Task OnGetAsync(CancellationToken ct)
    {
        var filter = new HabitSearchFilter(SearchText, Status, CompletedToday, PageNumber < 1 ? 1 : PageNumber, PageSize);
        Result = await habitService.SearchAsync(User.GetUserId(), filter, ct);
    }
}
