using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.ZDTOS.Empresa
{
    public class CriarEmpresaDto
    {
        [Required(ErrorMessage = "É obrigatório preencher o campo Nome.")]
        public string Nome { get; set; } = string.Empty;
    }
}
