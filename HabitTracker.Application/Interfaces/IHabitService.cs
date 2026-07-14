using HabitTracker.Application.DTOs;
using HabitTracker.Domain.Enums;

namespace HabitTracker.Application.Interfaces;

public interface IHabitService
{
    Task<HabitDto> CreateAsync(Guid userId, CreateHabitDto dto, CancellationToken ct = default);
    Task<HabitDto> UpdateAsync(Guid userId, Guid habitId, UpdateHabitDto dto, CancellationToken ct = default);
    Task DeleteAsync(Guid userId, Guid habitId, CancellationToken ct = default);
    Task<HabitDto> ChangeStatusAsync(Guid userId, Guid habitId, HabitStatus status, CancellationToken ct = default);
    Task<HabitDto> GetByIdAsync(Guid userId, Guid habitId, CancellationToken ct = default);
    Task<HabitDetailsDto> GetDetailsAsync(Guid userId, Guid habitId, int? year = null, int? month = null, CancellationToken ct = default);
    Task<PagedResult<HabitDto>> SearchAsync(Guid userId, HabitSearchFilter filter, CancellationToken ct = default);
    Task<IReadOnlyList<HabitDto>> GetDashboardHabitsAsync(Guid userId, CancellationToken ct = default);
}
