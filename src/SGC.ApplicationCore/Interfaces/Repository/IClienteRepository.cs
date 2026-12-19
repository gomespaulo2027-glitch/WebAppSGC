using SGC.ApplicationCore.Entity;
using System.Collections.Generic;

namespace SGC.ApplicationCore.Interfaces.Repository
{
    public interface IClienteRepository : IRepository<Cliente>
    {
        Cliente ObterPorProfissao(int clienteId);
        IList<Cliente> ObterPagina(string pesquisa, int skip, int take);
        int Contar(string pesquisa);
    }
}
