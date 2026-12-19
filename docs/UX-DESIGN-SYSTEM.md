# WebAppSGC — Direção de UX e sistema visual inicial

**Estado:** especificação de design para implementação futura. Não representa ecrãs já implementados ou testados.

## 1. Objetivo da experiência

A interface deve ajudar uma equipa comercial a executar tarefas frequentes com o mínimo de fricção: localizar um cliente, consultar a sua ficha, atualizar contactos, registar uma interação e definir o próximo acompanhamento.

A interface não deve parecer um template administrativo genérico. Deve transmitir clareza, confiança e controlo de informação, com densidade adequada a trabalho diário.

## 2. Utilizadores e tarefas prioritárias

- Administrador da empresa: configura a instalação, cria utilizadores, atribui permissões e acompanha a atividade.
- Responsável comercial: consulta a carteira, acompanha clientes e distribui tarefas.
- Utilizador operacional: regista e atualiza clientes, contactos, notas e atividades.

Estes perfis são hipóteses de desenho para orientar o MVP; os papéis e permissões finais dependem da validação do modelo de autorização.

## 3. Arquitetura de informação

Navegação principal proposta:

1. Visão geral
2. Clientes
3. Contactos
4. Atividades
5. Relatórios
6. Utilizadores e permissões (administrador)
7. Definições
8. Ajuda e sobre

A navegação deve indicar claramente a secção ativa, manter os destinos frequentes acessíveis e não esconder ações críticas em menus ambíguos.

## 4. Ecrãs do MVP

### 4.1 Visão geral / Dashboard

Objetivo: responder rapidamente a quatro perguntas:
- Quantos clientes existem?
- Quantos clientes foram adicionados recentemente?
- Que acompanhamentos estão pendentes ou atrasados?
- Que atividade foi registada recentemente?

Composição:
- Sidebar persistente com nome do produto e navegação.
- Cabeçalho com título, pesquisa global, estado da instalação e menu do utilizador.
- Linha de indicadores: total de clientes, novos clientes no período, atividades pendentes e atividades atrasadas.
- Área principal com tendência de novos clientes (quando existirem dados suficientes).
- Lista de próximos acompanhamentos.
- Atividade recente com data, responsável, cliente e tipo de interação.

Não mostrar gráficos vazios ou percentagens inventadas. Em instalação nova, substituir indicadores sem dados por estados vazios com uma ação clara, por exemplo “Adicionar primeiro cliente”.

### 4.2 Lista de clientes

- Título e botão primário “Novo cliente”.
- Pesquisa por nome, NIF ou telefone.
- Filtros por estado, data de criação e responsável, apenas quando esses campos existirem no modelo.
- Tabela com nome, NIF, telefone principal, município, última interação e estado.
- Ordenação, paginação e mensagens claras para zero resultados.
- Ações por linha: abrir ficha e editar; evitar ações destrutivas no menu principal.

### 4.3 Ficha de cliente

- Cabeçalho com nome, estado e ações principais.
- Separadores ou secções: resumo, contactos, endereços, atividades e notas.
- Linha temporal cronológica das interações.
- Mostrar dados ausentes como “Não informado”, sem inventar valores.
- Permitir editar dados com validação contextual e mensagens de erro junto ao campo.

### 4.4 Criar / editar cliente

- Formulário em grupos curtos: identificação, contacto, localização e observações.
- NIF como texto, nunca como campo numérico.
- Telefone preparado para indicativo +244 e números locais, preservando o valor introduzido.
- Localização com província e município; bairro/localidade e referência como campos complementares.
- Email não deve ser obrigatório por omissão enquanto a regra comercial não estiver aprovada.
- Deteção de possível duplicado por NIF e telefone antes de gravar, sem bloquear automaticamente casos legítimos.
- Erros de validação claros e acessíveis.

### 4.5 Atividades

- Tipos iniciais: chamada, reunião, mensagem, nota e tarefa.
- Cada atividade ligada a um cliente e a um utilizador responsável.
- Data/hora, descrição, estado e data de próximo acompanhamento.
- Destaque de tarefas atrasadas sem depender apenas da cor.

## 5. Sistema visual inicial

A identidade visual definitiva ainda não foi confirmada. Até aprovação por evidência do produto, usar uma direção neutra e profissional, evitando impor cores de outros projetos.

Princípios:
- Fundo geral cinza muito claro; superfícies brancas.
- Texto principal grafite; texto secundário com contraste suficiente.
- Uma cor de ação primária azul sóbrio, aplicada a ações e foco.
- Verde, âmbar e vermelho apenas para estados semânticos, sempre acompanhados de texto/ícone.
- Bordas discretas, sombras mínimas e raio consistente.
- Tipografia sans-serif legível; escala curta e hierarquia nítida.
- Ícones consistentes, sem misturar estilos.
- Sem gradientes decorativos, glassmorphism ou animações que prejudiquem a leitura.

Tokens provisórios (ajustáveis após validação visual):
- Espaçamento base: 4 px; escala de 4, 8, 12, 16, 24, 32 px.
- Raio de controlos: 8 px; cartões: 12 px.
- Altura mínima de controlos interativos: 40–44 px.
- Largura de conteúdo fluida com limite confortável para formulários.
- Tabelas densas, mas com altura de linha suficiente para leitura e clique.

## 6. Estados obrigatórios

Cada ecrã de dados deve prever:
- Carregamento (skeleton ou indicador contextual).
- Estado vazio inicial.
- Pesquisa sem resultados.
- Erro de rede/servidor ou falha de gravação.
- Sucesso após gravação.
- Acesso negado.
- Dados parcialmente preenchidos.
- Confirmação antes de ações irreversíveis.

Mensagens de erro não devem expor stack traces, SQL, caminhos locais ou segredos.

## 7. Responsividade e acessibilidade

- Desktop como prioridade para o trabalho comercial, com layout funcional em tablet e telemóvel.
- Sidebar transforma-se em navegação recolhível em ecrãs estreitos.
- Tabelas devem oferecer alternativa utilizável em ecrãs pequenos, sem ocultar campos críticos.
- Todas as ações por teclado; foco visível.
- Labels associados a inputs; não usar placeholder como única label.
- Contraste conforme WCAG 2.2 AA como alvo.
- Estado nunca comunicado apenas por cor.
- Respeitar redução de movimento.

## 8. Princípios de consistência

- Um único padrão de botões, campos, alertas, tabelas, diálogos e badges.
- Ação primária única por ecrã; ações secundárias claramente diferenciadas.
- Confirmação para apagar; preferência por arquivar/inativar quando o domínio permitir.
- Datas e números formatados segundo convenções adequadas a Angola, a validar com utilizadores.
- Linguagem de interface em português claro e consistente.

## 9. Critérios de aceitação visual

- Um utilizador novo identifica a ação “Novo cliente” sem procurar em menus.
- A pesquisa de clientes é imediatamente visível.
- A ficha do cliente permite localizar contactos e histórico sem navegar por páginas desconexas.
- Formulários mostram quais campos são obrigatórios e porquê.
- Todos os estados vazios e de erro oferecem uma próxima ação útil.
- A interface mantém contraste, foco e legibilidade em desktop e ecrãs estreitos.
- Nenhum dado demonstrativo é confundido com dado real.
