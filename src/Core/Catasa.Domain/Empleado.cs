using System.ComponentModel.DataAnnotations.Schema;
using Catasa.Domain.Common;
using Microsoft.AspNetCore.Identity;

namespace Catasa.Domain;

    public class Empleado : IdentityUser
    {
        [Column(TypeName = "nvarchar(30)")]
        public string Nombre { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string Apellidos { get; set; }
        //public string? Email { get; set; }
        
        public DateTime Fecha_alta { get; set; }
        public DateTime? Fecha_baja { get; set; }
        public bool isActive { get; set; } = true;
        public virtual ICollection<Fichaje>? Fichajes { get; set; }
        public virtual ICollection<Ausencia>? Ausencias { get; set; }
        public virtual ICollection<Vacaciones>? Vacaciones { get; set; }       
    }


