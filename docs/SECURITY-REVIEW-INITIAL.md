# WebAppSGC — revisão inicial de autenticação e segurança

**Tipo de revisão:** leitura estática de código.  
**Estado:** preliminar; não é teste de intrusão nem certificação de segurança.

## 1. Achados confirmados no código

### S-01 — Tentativas falhadas de login não ativam lockout

Em `AccountController.Login`, `PasswordSignInAsync` é chamado com `lockoutOnFailure: false`. O próprio comentário no código reconhece que as falhas não contam para bloqueio de conta.

**Risco:** facilita tentativas repetidas de adivinhação de palavra-passe, sobretudo se a aplicação ficar acessível na rede.

**Tratamento recomendado:** ativar política de lockout adequada, aplicar limitação de taxa por conta e origem, e testar recuperação segura de acesso. Definir limiares com cuidado para evitar bloqueio abusivo de utilizadores.

### S-02 — Registo de utilizadores está publicamente acessível

As ações GET e POST de `Register` têm `AllowAnonymous`. Após criar a conta e enviar a mensagem de confirmação, o código chama `SignInAsync` sem esperar pela confirmação do email.

**Risco:** numa instalação empresarial, qualquer pessoa que alcance a aplicação pode tentar criar uma conta. O comportamento também pode permitir sessão antes de confirmar o endereço de email, dependendo das opções Identity efetivas.

**Tratamento recomendado:** substituir o registo público por um fluxo de primeiro administrador e convites/criação de utilizadores por um administrador. A política de confirmação de email deve ser explícita e testada. Para instalação offline, não depender de email como único método de ativação.

### S-03 — Duas bases/contextos de persistência

Identity e os dados comerciais usam contextos separados. É necessário confirmar que ambos são provisionados, protegidos, incluídos no backup e restaurados de forma consistente.

**Risco:** backup incompleto pode restaurar os dados comerciais sem as contas/permissões correspondentes, ou o inverso.

**Tratamento recomendado:** documentar e automatizar backup/restauro coordenado dos dois contextos, ou decidir uma estratégia consolidada com migração testada.

### S-04 — Configuração de produção ainda não foi demonstrada

A aplicação usa uma configuração antiga baseada em ASP.NET Core 2.0. A inspeção não confirmou um pipeline moderno de HTTPS, HSTS, cookies seguros, proteção de segredos, headers, logging estruturado ou configuração de rede.

**Risco:** não é possível considerar a aplicação pronta para produção com base no estado atual do repositório.

**Tratamento recomendado:** rever e implementar configurações atuais depois da atualização do framework; restringir o serviço ao loopback na edição Individual e expor apenas a rede privada necessária na edição Empresarial.

## 2. Controlos existentes que devem ser preservados e reavaliados

- Login e logout usam ações MVC com validação anti-forgery nos POST observados.
- O projeto usa ASP.NET Core Identity.
- Existem fluxos de autenticação de dois fatores e códigos de recuperação.
- Existem fluxos de recuperação e redefinição de palavra-passe.
- O modelo Identity possui campos para bloqueio e 2FA.

A presença destes mecanismos no código não prova que estejam configurados ou testados corretamente em produção.

## 3. Requisitos de segurança para o produto modernizado

1. Primeiro utilizador criado através de onboarding controlado; registo público desativado por padrão.
2. Autenticação individual para cada utilizador da edição Empresarial.
3. Autorização aplicada no servidor em cada operação; esconder botões na interface não é controlo de acesso.
4. Lockout, rate limiting, proteção CSRF e validação server-side.
5. Cookies Secure, HttpOnly e SameSite adequados ao modo de alojamento.
6. HTTPS na rede empresarial com gestão de certificados documentada.
7. Segredos fora do repositório e fora de ficheiros de configuração versionados.
8. Logs sem palavras-passe, tokens, dados fiscais ou informação pessoal desnecessária.
9. Backups protegidos, controlo de acesso e ensaio periódico de restauro.
10. Testes para escalada de privilégios, acesso cruzado a dados, sessão, recuperação de conta e abuso de endpoints.

## 4. Limitações desta revisão

- Não foi executada a aplicação.
- Não foram executados testes automatizados, DAST, SAST ou teste de intrusão.
- Não foram validadas as opções efetivas de Identity em ambiente de produção.
- Não foram verificados certificados, firewall, regras de rede, permissões do sistema operativo ou configuração de servidores reais.

**Conclusão:** antes de qualquer distribuição comercial, é obrigatório fechar os achados S-01 e S-02 e executar uma revisão completa da configuração de produção e dos controlos de autorização.
