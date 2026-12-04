using System.ComponentModel.DataAnnotations;

namespace PlanningPoker.Contracts.Auth;

public class UpdateProfileRequest
{
    [Required(ErrorMessage = "Имя обязательно")]
    [StringLength(20, MinimumLength = 1, ErrorMessage = "Имя должно быть от 1 до 20 символов")]
    public required string Username { get; set; }

    [Required(ErrorMessage = "Цвет аватарки обязателен")]
    public required string AvatarColor { get; set; }
}