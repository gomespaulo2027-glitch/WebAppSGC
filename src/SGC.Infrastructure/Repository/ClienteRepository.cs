using SGC.ApplicationCore.Entity;
using SGC.ApplicationCore.Interfaces.Repository;
using SGC.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace SGC.Infrastructure.Repository
{
    public class ClienteRepository : EFRepository<Cliente>, IClienteRepository
    {
        public ClienteRepository(ClienteContext dbContext) : base(dbContext)
        {
        }

        public Cliente ObterPorProfissao(int clienteId)
        {
            return Buscar(x => x.ProfissoesClientes.Any(p => p.ClienteId == clienteId))
                .FirstOrDefault();
        }

        public IList<Cliente> ObterPagina(string pesquisa, int skip, int take)
        {
            var query = _dbContext.Set<Cliente>().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(pesquisa))
            {
                query = query.Where(cliente => cliente.Nome.Contains(pesquisa));
            }

            return query
                .OrderBy(cliente => cliente.Nome)
                .ThenBy(cliente => cliente.ClienteId)
                .Skip(skip)
                .Take(take)
                .ToList();
        }

        public int Contar(string pesquisa)
        {
            var query = _dbContext.Set<Cliente>().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(pesquisa))
            {
                query = query.Where(cliente => cliente.Nome.Contains(pesquisa));
            }

            return query.Count();
        }
    }
}
