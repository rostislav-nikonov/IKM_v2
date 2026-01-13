using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IKM_v2.Models
{
    /// <summary>
    /// Модель заказа
    /// </summary>
    public class Order
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Необходимо выбрать клиента")]
        [Display(Name = "Клиент")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Дата заказа обязательна для заполнения")]
        [DataType(DataType.Date)]
        [Display(Name = "Дата заказа")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Статус заказа обязателен для заполнения")]
        [StringLength(50, ErrorMessage = "Статус не должен превышать 50 символов")]
        [Display(Name = "Статус")]
        public string Status { get; set; } = "Новый";

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Общая сумма")]
        [Range(0, double.MaxValue, ErrorMessage = "Сумма не может быть отрицательной")]
        public decimal TotalAmount { get; set; }

        public virtual Customer? Customer { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
