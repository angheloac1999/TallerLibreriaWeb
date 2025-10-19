using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibreriaWeb.Models
{
    public class Autor
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        [Display(Name = "Portada")]
        public string? ImagenRuta { get; set; }

        [NotMapped]
        [FileExtensions(Extensions = "jpg,jpeg,png")]
        public IFormFile? ImagenArchivo { get; set; }

        //Relacion 1-N
        [ValidateNever] //Esto evita que se valide campo libro al crear autor
        public ICollection<Libro> Libros{ get; set; }
    }
}
