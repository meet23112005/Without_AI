using System.ComponentModel.DataAnnotations;

namespace MyFirstWithoutInternetMVCApp.Models.Entity
{
    public class Category
    {
        public Guid ID {  get; set; }

        [Required(ErrorMessage ="Name is requierd")]
        public string Name { get; set; }

        [Required(ErrorMessage ="Discription is required.")]
        [MinLength(15,ErrorMessage ="Atleat 15 character is required in Discription.")]
        public string Description { get; set; }


        public ICollection<Product> Products { get; set; }
    }
}
