using PlanningPoker.Models;
using PlanningPoker.Services;
using System.ComponentModel.DataAnnotations;

namespace PlanningPoker.Contracts.Sessions;

public class CreateGuestSessionRequest
{
    [Required(ErrorMessage = "Название сессии обязательно")]
    [StringLength(255, MinimumLength = 1, ErrorMessage = "Длина названия от 1 до 255 символов")]
    public required string Name { get; set; }

    public string? ImportId { get; set; }
    public List<ImportedTaskDto>? Tasks { get; set; }

    [Required(ErrorMessage = "Имя гостя обязательно")]
    [StringLength(20, MinimumLength = 1)]
    public required string GuestName { get; set; }

    [Required(ErrorMessage = "Цвет аватарки обязателен")]
    public required string AvatarColor { get; set; }
    public DeckType DeckType { get; set; } = DeckType.ModifiedFibonacci;
}