using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyFirstWithoutInternetMVCApp.Models.Entity
{
    public class Product
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage ="Name is required feild")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Price is required feild")]
        [Column(TypeName = "decimal(18, 2)")] public decimal Price { get; set; }
        public bool isAvilable { get; set; } = true;


        public string? Image { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        public Guid CategoryId {  get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }
    }
}
