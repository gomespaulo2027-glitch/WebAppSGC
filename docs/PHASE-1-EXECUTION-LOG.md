# Fase 1 — execução inicial do núcleo CRM

**Estado:** primeira fatia de consulta implementada na branch `modernization/phase-1-crm-core`; compilação e execução ainda dependem da validação CI após este commit.

## Implementado neste incremento

- Registo de `IClienteRepository` e `IClienteService` no contentor de dependências.
- Dashboard protegido por autenticação, com total de clientes obtido da base de dados.
- Navegação CRM com acesso à visão geral e carteira de clientes.
- Listagem protegida de clientes, pesquisa por nome e acesso à ficha.
- Ficha de consulta limitada aos campos confirmados no modelo legado (código interno e nome).
- Estados vazios sem dados demonstrativos e mensagens que identificam capacidades ainda indisponíveis.
- Layout responsivo inicial e estilos coerentes com o guia UX existente: superfície neutra, acento azul sóbrio, tipografia de interface e foco visível.

## Limites deliberados

O modelo atual exige `CPF` e define-o como `varchar(11)`. Não existe campo NIF angolano nem estrutura de província/município/localidade. O mapeamento de contacto também exige e-mail. A relação endereço-cliente é um-para-um e usa campos brasileiros. Não foi seguro implementar criação/edição com estes contratos, nem preencher CPF com NIF.

Também não existem entidades/tabelas de atividades ou acompanhamento no núcleo actual. Por isso, o dashboard não apresenta contagens fictícias de atividades, atrasos, clientes recentes ou tendências.

## Próxima sequência técnica

1. Executar restore/build no CI para este commit e corrigir erros isoladamente.
2. Adicionar testes de integração para autenticação, autorização, pesquisa, consulta e dashboard.
3. Desenhar migração reversível do modelo de clientes para NIF (texto), contactos opcionais e geografia angolana, preservando dados históricos de CPF.
4. Implementar criação/edição apenas depois de testar a migração contra uma cópia controlada da base de dados.
5. Modelar atividades e acompanhamentos antes de os apresentar como indicadores.
6. Rever configuração de Identity: registo público, política de confirmação, bloqueio de tentativas e permissões por função.

## Validação pendente

- CI após o incremento.
- Inicialização real da aplicação com base de dados de teste.
- Navegação e layout em desktop e ecrã estreito.
- Testes de autorização e pesquisa.
- Migração de dados; nenhuma migração foi executada.
