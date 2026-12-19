# Revisão de segurança — migração .NET 10

**Âmbito:** revisão estática do código e testes HTTP de integração. Não é um pentest, auditoria externa ou aprovação para produção.

## Controlos implementados/verificados

- Dashboard e consulta de clientes protegidos com `[Authorize]`.
- Login com lockout após 5 tentativas falhadas durante 15 minutos.
- Política de palavra-passe com 10 caracteres mínimos, maiúscula, minúscula, dígito e carácter especial.
- Formulários sensíveis do AccountController mantêm validação anti-forgery.
- Redireccionamento pós-login limitado a URLs locais (`Url.IsLocalUrl`).
- Redireccionamento HTTPS e HSTS fora de Development.
- Cookies de autenticação configurados como HttpOnly e SameSite=Lax.
- Registo local e confirmação de conta externa desactivados fora de Development; a página de login não apresenta o link de registo em produção.
- O arranque não insere os registos fictícios do antigo inicializador.
- Testes HTTP cobrem acesso anónimo ao dashboard e aos registos, disponibilidade da página de login e bloqueio do registo em Production.

## Riscos e trabalho obrigatório antes da distribuição

1. **Bootstrap do primeiro administrador:** o registo público está fechado em Production, mas ainda não existe um fluxo seguro de criação do primeiro administrador. Não instalar em clientes até implementar e testar esse bootstrap e a gestão de utilizadores por administrador.
2. **Autorização por função:** as áreas protegidas exigem autenticação, mas ainda não existe matriz de permissões por papel (administrador, comercial, operacional). Não assumir que `[Authorize]` equivale a autorização funcional completa.
3. **Rate limiting:** lockout por conta está activo; falta limitar tentativas por IP/origem e proteger endpoints de login/recuperação contra abuso distribuído.
4. **Cookies e headers:** rever `SecurePolicy=Always` em Production, CSP, `X-Content-Type-Options`, `Referrer-Policy`, `Permissions-Policy` e política de frames antes de publicar.
5. **Email e recuperação:** confirmar configuração real do serviço de email, confirmação de endereço, recuperação de palavra-passe e comportamento quando o SMTP falha.
6. **Segredos:** fornecer a cadeia SQL por mecanismo protegido do sistema operativo/serviço; nunca incluir credenciais reais em `appsettings`, instaladores ou repositório.
7. **Auditoria e dados:** implementar registo de operações administrativas e plano de backup/restauro ensaiado.
8. **Migrações:** o Identity apresenta diferenças entre o modelo EF Core 10 e o snapshot antigo. A migration incremental tem de ser gerada, revista e testada numa cópia da base legada.
9. **Segurança operacional:** configurar certificado HTTPS, firewall LAN, conta de serviço com privilégio mínimo, actualizações e protecção do servidor.

## Resultado

**Estado: não aprovado para produção.** Os controlos iniciais reduziram riscos evidentes, mas os itens acima são condições de lançamento. A revisão dinâmica e o pentest continuam por executar.
