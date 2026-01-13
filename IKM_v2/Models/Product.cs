using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IKM_v2.Models
{
    /// <summary>
    /// Модель товара
    /// </summary>
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Наименование товара обязательно для заполнения")]
        [StringLength(200, ErrorMessage = "Наименование не должно превышать 200 символов")]
        [Display(Name = "Наименование")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов")]
        [Display(Name = "Описание")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Цена обязательна для заполнения")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Цена")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше нуля")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Количество на складе обязательно для заполнения")]
        [Display(Name = "Количество на складе")]
        [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
        public int StockQuantity { get; set; }

        [StringLength(100, ErrorMessage = "Категория не должна превышать 100 символов")]
        [Display(Name = "Категория")]
        public string? Category { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
