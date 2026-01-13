using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IKM_v2.Models
{
    /// <summary>
    /// Модель позиции заказа (связующая таблица между Заказами и Товарами)
    /// </summary>
    public class OrderItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Необходимо выбрать заказ")]
        [Display(Name = "Заказ")]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Необходимо выбрать товар")]
        [Display(Name = "Товар")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Количество обязательно для заполнения")]
        [Display(Name = "Количество")]
        [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше нуля")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Цена обязательна для заполнения")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Цена за единицу")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше нуля")]
        public decimal UnitPrice { get; set; }

        public virtual Order? Order { get; set; }

        public virtual Product? Product { get; set; }

        /// <summary>
        /// Вычисляемое свойство: общая стоимость позиции (не используется в LINQ к БД)
        /// </summary>
        [Display(Name = "Общая стоимость")]
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}
