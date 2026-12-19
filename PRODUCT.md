# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

**Working assumption, delegated for this project:** small and medium-sized businesses in Angola, and the employees responsible for registering clients, maintaining contact details, and following up with customers. The exact industry mix and role permissions remain to be validated against real customer requirements.

## Product Purpose

WebAppSGC is being modernized as an installable customer-management application (CRM) for businesses operating in Angola. Its intended job is to keep customer records, contacts, addresses, and follow-up work organized and accessible.

Success means a business can install the application, securely maintain its customer information, find records quickly, and continue working in the operating mode purchased.

## Positioning

No defensible unique selling proposition has been evidenced yet. The current product direction is an installable CRM with two operating editions sharing one business core:

- Individual edition: one computer, local data, and offline operation.
- Business edition: multiple computers accessing a central installation and database over the company's local network.

This is a product direction, not a claim that either edition is already implemented.

## Operating Context

- Primary market: Angola.
- User-facing language: Portuguese; localization details should be reviewed for Portuguese as used in Angola.
- Currency and business context: Angolan kwanza (AOA/Kz) where currency display is needed.
- Telephone data must support Angolan numbers and the +244 country code.
- Address data should reflect Angolan administrative geography (province, municipality, locality/neighbourhood and reference), rather than assuming Brazilian CEP conventions.
- Individual installations must be able to work without an internet connection for core local workflows.
- Business installations are intended for use by multiple computers on a private local network.

## Capabilities and Constraints

**Existing repository evidence:** ASP.NET Core MVC application with Identity, customer/contact/address domain entities, service interfaces, EF Core repositories, and SQL Server LocalDB configuration. The current source targets .NET Core 2.0 and is not yet confirmed to build in a current environment.

**Planned product scope (not yet implemented or verified):**
- Customer records and customer profiles.
- Contact details and addresses.
- Customer search and filtering.
- Follow-up activities, notes, tasks, and reminders.
- Basic reports and export.
- User accounts, roles, and permissions.
- Backup and restore workflows.
- Company and application settings.

**Constraints and open technical decisions:**
- Preserve useful existing domain logic and data; do not perform a blind rewrite.
- Establish a reproducible build and audit existing database migrations before selecting a new target framework or database provider.
- Keep business logic independent from database-provider details.
- Do not use a shared SQLite database file over a network share for concurrent multi-computer access.
- NIF must be stored as text. Validation rules must be confirmed from authoritative Angolan requirements before implementation.
- Do not present the application as a fiscal invoicing system or as an AGT-certified/integrated product unless that scope is separately specified and validated.
- Windows desktop packaging is the intended delivery direction; the exact shell, supported Windows versions, and installer are technical decisions still subject to compatibility tests.

## Brand Commitments

- Existing product/repository name: WebAppSGC.
- The meaning or expansion of “SGC” has not been confirmed; do not invent one.
- No binding visual palette, typography, logo, or visual identity has yet been approved for WebAppSGC.
- Product language should be clear, professional, and suitable for business users in Angola.

## Evidence on Hand

- Git repository: https://github.com/gomespaulo2027-glitch/WebAppSGC
- Existing solution: `SGC.sln`.
- Existing projects: `SCG.UI.Web`, `SGC.ApplicationCore`, and `SGC.Infrastructure`.
- Existing domain entities include Cliente, Contato, Endereco, Profissao, ProfissaoCliente, and Menu.
- No verified production customers, testimonials, usage metrics, sales figures, or performance benchmarks are present in the inspected project evidence. Do not fabricate them.
- The product's current interface is still largely the ASP.NET MVC starter template.

## Product Principles

1. **Protect customer data:** security, authorization, backup, and recovery are core product requirements.
2. **Preserve before replacing:** retain useful existing behavior and migrate data only through tested, reversible steps.
3. **Work in the purchased environment:** individual offline and business LAN modes must be designed and tested as distinct deployment configurations.
4. **Make customer work efficient:** prioritize fast search, readable records, reliable forms, and clear follow-up status.
5. **Be honest about capability:** planned functions, demonstration data, fiscal compliance, and integrations must never be represented as verified production capabilities without evidence.

## Accessibility & Inclusion

Adopt WCAG 2.2 AA as the target for the web interface: keyboard operation, visible focus, sufficient contrast, semantic controls, clear validation, and responsive layouts. This is a design and QA target, not a claim of certification.
