using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoEscolarModelo.Models
{
    public class User : IdentityUser
    {
        [NotMapped]
        public ICollection<string> NomesAcessos { get; set; } = null!;
    }
}
