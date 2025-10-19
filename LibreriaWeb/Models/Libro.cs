using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LibreriaWeb.Models.Validations;
using System.ComponentModel;

namespace LibreriaWeb.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }

        [Display(Name = "Anio de publicacion")]
        [NoFuture(ErrorMessage = "El anio de publicacion no puede ser mayor al anio actual.")]
        public int AnioPublicacion { get; set; }

        //FK y navegacion
        [Display(Name = "Autor")]
        public int AutorId { get; set; }

        [ForeignKey("AutorId")]
        [ValidateNever]
        public Autor Autor { get; set; }

        [Display(Name = "Portada")]
        public string? ImagenRuta { get; set; }

        [NotMapped]
        [FileExtensions(Extensions = "jpg,jpeg,png")]
        public IFormFile? ImagenArchivo { get; set; }
    }
}
