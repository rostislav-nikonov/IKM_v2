using System.ComponentModel.DataAnnotations;

namespace IKM_v2.Models
{
    /// <summary>
    /// Модель клиента
    /// </summary>
    public class Customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя обязательно для заполнения")]
        [StringLength(100, ErrorMessage = "Имя не должно превышать 100 символов")]
        [Display(Name = "Имя")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Фамилия обязательна для заполнения")]
        [StringLength(100, ErrorMessage = "Фамилия не должна превышать 100 символов")]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Электронная почта обязательна для заполнения")]
        [EmailAddress(ErrorMessage = "Некорректный формат электронной почты")]
        [StringLength(200, ErrorMessage = "Электронная почта не должна превышать 200 символов")]
        [Display(Name = "Электронная почта")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Некорректный формат телефона")]
        [StringLength(20, ErrorMessage = "Телефон не должен превышать 20 символов")]
        [Display(Name = "Телефон")]
        public string? Phone { get; set; }

        [StringLength(500, ErrorMessage = "Адрес не должен превышать 500 символов")]
        [Display(Name = "Адрес")]
        public string? Address { get; set; }

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

        /// <summary>
        /// Вычисляемое свойство: полное имя клиента
        /// </summary>
        [Display(Name = "Полное имя")]
        public string FullName => $"{FirstName} {LastName}";
    }
}
