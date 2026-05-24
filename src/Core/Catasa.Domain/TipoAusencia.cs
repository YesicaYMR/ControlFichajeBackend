using System.ComponentModel.DataAnnotations.Schema;
using Catasa.Domain.Common;

namespace Catasa.Domain;

    public class TipoAusencia : BaseDomainmodel
    {
        [Column(TypeName = "nvarchar(100)")]
        public string Description { get; set; }
        public virtual ICollection<Ausencia>? Ausencias { get; set; }
    }
