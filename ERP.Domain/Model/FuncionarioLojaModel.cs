using ERP.Domain.Model.Auth;
using System;
using System.Collections.Generic;

namespace ERP.Domain.Model
{
    /// <summary>
    /// Vínculo N:N entre Funcionário e Loja (item 5 do roteiro de multiloja).
    /// Um funcionário só pode operar em lojas onde exista um vínculo com Ativo = true.
    /// EmpresaId é redundante com Funcionario.EmpresaId/Loja.EmpresaId de propósito:
    /// permite validar em uma única linha (sem precisar de dois Include) que o funcionário,
    /// a loja e o vínculo pertencem todos à mesma empresa antes de liberar acesso.
    /// </summary>
    public class FuncionarioLojaModel
    {
        public long Id { get; set; }

        public long FuncionarioId { get; set; }

        public long LojaId { get; set; }

        public long EmpresaId { get; set; }

        public bool Ativo { get; set; }

        public ICollection<FuncionarioLojaClaimModel> Permissoes { get; set; } = new List<FuncionarioLojaClaimModel>();

        public EmpresaModel Empresa { get; set; } = null!;
        public LojaModel Loja { get; set; } = null!;
        public FuncionarioModel Funcionario { get; set; } = null!;
        protected FuncionarioLojaModel() { }

        public FuncionarioLojaModel(long funcionarioId, long lojaId, long empresaId)
        {
            FuncionarioId = funcionarioId;
            LojaId = lojaId;
            EmpresaId = empresaId;
            Ativo = true;
        }

        public FuncionarioLojaModel(long id,long funcionarioId, long lojaId, long empresaId, bool ativo)
        {
            Id = id;
            FuncionarioId = funcionarioId;
            LojaId = lojaId;
            EmpresaId = empresaId;
            Ativo = ativo;
        }
    }
}
