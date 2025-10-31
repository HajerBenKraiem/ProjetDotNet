using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace tp2.ViewModels
{
    public class CreateViewModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Le prix est obligatoire")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "La quantité est obligatoire")]
        [Range(0, int.MaxValue, ErrorMessage = "La quantité doit être positive")]
        public int QteStock { get; set; }

        [Required(ErrorMessage = "La catégorie est obligatoire")]
        public int CategoryId { get; set; }

        // Pour l'image
        public IFormFile ImagePath { get; set; }
    }
}
