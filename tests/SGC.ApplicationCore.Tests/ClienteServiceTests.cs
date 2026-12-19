using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using SGC.ApplicationCore.Entity;
using SGC.ApplicationCore.Interfaces.Repository;
using SGC.ApplicationCore.Services;
using Xunit;

namespace SGC.ApplicationCore.Tests
{
    public class ClienteServiceTests
    {
        [Fact]
        public void Adicionar_DeveEncaminharClienteAoRepositorio()
        {
            var repository = new InMemoryClienteRepository();
            var service = new ClienteService(repository);
            var cliente = new Cliente { ClienteId = 1, Nome = "Cliente de teste" };

            service.Adicionar(cliente);

            Assert.Single(repository.Clientes);
            Assert.Same(cliente, repository.Clientes[0]);
        }

        [Fact]
        public void Atualizar_DeveEncaminharClienteAoRepositorio()
        {
            var repository = new InMemoryClienteRepository();
            var service = new ClienteService(repository);
            var cliente = new Cliente { ClienteId = 1, Nome = "Nome atualizado" };

            service.Atualizar(cliente);

            Assert.Equal(1, repository.UpdateCalls);
            Assert.Same(cliente, repository.LastUpdated);
        }

        [Fact]
        public void ObterTodos_DeveDevolverClientesDoRepositorio()
        {
            var repository = new InMemoryClienteRepository();
            repository.Adicionar(new Cliente { ClienteId = 1, Nome = "Ana" });
            repository.Adicionar(new Cliente { ClienteId = 2, Nome = "Bento" });
            var service = new ClienteService(repository);

            var result = service.ObterTodos();

            Assert.Equal(2, result.Count());
            Assert.Contains(result, cliente => cliente.Nome == "Ana");
            Assert.Contains(result, cliente => cliente.Nome == "Bento");
        }

        [Fact]
        public void ObterPorId_DeveDevolverClienteDoRepositorio()
        {
            var repository = new InMemoryClienteRepository();
            var expected = new Cliente { ClienteId = 7, Nome = "Carla" };
            repository.Adicionar(expected);
            var service = new ClienteService(repository);

            var result = service.ObterPorId(7);

            Assert.Same(expected, result);
        }

        [Fact]
        public void Buscar_DeveAplicarPredicadoRecebido()
        {
            var repository = new InMemoryClienteRepository();
            repository.Adicionar(new Cliente { ClienteId = 1, Nome = "Ana" });
            repository.Adicionar(new Cliente { ClienteId = 2, Nome = "Bento" });
            var service = new ClienteService(repository);

            var result = service.Buscar(cliente => cliente.Nome.StartsWith("A"));

            var cliente = Assert.Single(result);
            Assert.Equal("Ana", cliente.Nome);
        }

        [Fact]
        public void Remover_DeveEncaminharClienteAoRepositorio()
        {
            var repository = new InMemoryClienteRepository();
            var service = new ClienteService(repository);
            var cliente = new Cliente { ClienteId = 3, Nome = "Dário" };

            service.Remover(cliente);

            Assert.Equal(1, repository.RemoveCalls);
            Assert.Same(cliente, repository.LastRemoved);
        }
    }

    internal sealed class InMemoryClienteRepository : IClienteRepository
    {
        public List<Cliente> Clientes { get; } = new List<Cliente>();
        public int UpdateCalls { get; private set; }
        public int RemoveCalls { get; private set; }
        public Cliente LastUpdated { get; private set; }
        public Cliente LastRemoved { get; private set; }

        public Cliente Adicionar(Cliente entity)
        {
            Clientes.Add(entity);
            return entity;
        }

        public void Atualizar(Cliente entity)
        {
            UpdateCalls++;
            LastUpdated = entity;
        }

        public IEnumerable<Cliente> ObterTodos()
        {
            return Clientes.ToList();
        }

        public Cliente ObterPorId(int id)
        {
            return Clientes.FirstOrDefault(cliente => cliente.ClienteId == id);
        }

        public IEnumerable<Cliente> Buscar(Expression<Func<Cliente, bool>> predicate)
        {
            return Clientes.AsQueryable().Where(predicate).ToList();
        }

        public void Remover(Cliente entity)
        {
            RemoveCalls++;
            LastRemoved = entity;
            Clientes.Remove(entity);
        }

        public Cliente ObterPorProfissao(int clienteId)
        {
            return null;
        }
    }
}