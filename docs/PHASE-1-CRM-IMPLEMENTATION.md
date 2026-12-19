# Phase 1 — CRM dashboard and customer management

## Status

Planning and implementation boundary only. This document does not claim that screens, controllers, services, persistence changes, or tests have been implemented. Phase 1 implementation starts after the legacy baseline has a confirmed restore/build result and a repeatable local or CI command.

## Branch strategy

- Base: `modernization/phase-0-baseline`.
- Work branch: `modernization/phase-1-crm-core`.
- Keep `master` unchanged.
- Keep the initial framework and SQL Server provider unchanged during the first feature slice.
- Separate framework upgrades, provider migration, and feature implementation into distinct changes.

## Product slice

Deliver the first usable CRM workflow for one business installation:

1. Sign in to an authorized account.
2. Open a dashboard that summarizes actual CRM records.
3. Search and browse the customer register.
4. Create, view, edit, and deactivate customer records.
5. Maintain customer contacts and addresses.
6. Return to the customer list and see persisted changes.

The Individual and Empresarial editions share the same business rules and user experience. Their storage and hosting differences are outside this first feature slice.

## Dashboard

### Information architecture

- Primary navigation: Dashboard, Clientes, Atividades (only if the existing activity model is confirmed), Relatórios, Utilizadores and Definições.
- Main content: page title and context, key metric cards, recent customers, and follow-up/activity panel where supported by persisted data.
- Keep navigation labels in Portuguese.

### Data rules

- Metrics must be calculated from persisted records, not hard-coded sample figures.
- Do not introduce invented sales, revenue, invoices, or fiscal status metrics.
- If the underlying schema does not support a metric, omit it rather than simulate it.
- Recent customers must be sorted by a real creation/update timestamp; if no reliable timestamp exists, do not fabricate chronology.
- Empty, loading, and error states must be designed explicitly.

### Acceptance criteria

- Authenticated users can reach the dashboard.
- Dashboard data comes from application services and persisted data.
- No demo seed records are presented as real customer records.
- Empty database produces useful empty states, not misleading zero-sales claims.
- Unauthorized users cannot access protected dashboard data.

## Customer management

### Customer list

- Search by customer name and available identifiers.
- Filter by status only if status is represented in the data model.
- Display a compact table/list with customer name, NIF (when supplied), primary phone, locality, and status where available.
- Provide clear create, view, and edit actions.
- Include loading, empty, no-results, validation-error, and server-error states.
- Pagination must be server-side if the dataset can grow beyond a reasonable page.

### Create and edit form

- Customer identity: person/company type only if the domain model supports it; name; NIF stored as text.
- Contact channels: telephone with Angola country code +244 support; email optional unless the confirmed business rule requires it.
- Address: province, municipality, locality, neighbourhood, and reference. Keep legacy fields mapped without silently losing data.
- Validate on the server as well as in the browser.
- Preserve user input after validation errors.
- Do not invent official NIF validation rules. Validate safe length/format only after requirements are confirmed.

### Customer detail

- Show customer identity, contacts, addresses, and linked activities only where those relationships exist.
- Keep edit and deactivate actions distinct.
- Do not hard-delete customer records if linked history or auditability would be lost.

### Acceptance criteria

- Authorized user can create a valid customer and see it in the list.
- Authorized user can open, edit, and save a customer without duplicate or data-loss side effects.
- Server-side validation rejects invalid input and returns field-level feedback.
- A customer can have only the number of addresses allowed by the approved data model; do not imply multiple addresses until schema supports it.
- NIF is persisted as text, preserving leading zeros and punctuation where permitted.
- Existing legacy data remains readable; migration is explicit and tested before any schema change.
- Authorization is enforced on every customer endpoint, not only by hiding UI controls.

## Technical implementation sequence

1. Confirm baseline restore/build and record SDK, runner image, commit SHA, command, and result.
2. Inspect and document existing controller, service, repository, DbContext, and entity wiring.
3. Add focused tests around current customer persistence and validation before changing behavior.
4. Implement service/repository registration and controller endpoints using the existing architecture.
5. Implement customer list and form views with server-side validation and authorization.
6. Implement dashboard queries using only available, verified domain data.
7. Add tests for service rules, controller authorization, validation, and persistence.
8. Run restore, build, tests, and a smoke test after each coherent slice.
9. Review Angola localization, keyboard accessibility, responsive behavior, and error/empty states.
10. Record results and only then consider the next migration or framework-upgrade phase.

## Security and data protection

- No secrets in source code or frontend assets.
- Enforce authentication and authorization on the server.
- Validate and normalize all inputs server-side.
- Use anti-forgery protection for state-changing MVC requests.
- Avoid exposing stack traces, SQL details, or personal data in errors and logs.
- Do not use Brazilian CPF/CEP values as Angola identifiers. Plan an explicit data migration from legacy CPF/CEP fields to the Angola-oriented model; do not rename columns without checking existing records and integrations.
- Do not use demo seed records as production customer data.

## Out of scope for Phase 1

- Fiscal invoicing, AGT certification, tax calculations, or claims of fiscal integration.
- Payments, inventory, payroll, accounting, and advanced sales pipeline.
- Multi-tenant cloud SaaS.
- Network deployment and concurrent multi-PC synchronization.
- Changing SQL Server to SQLite/PostgreSQL.
- Replacing the entire ASP.NET Core application or upgrading the framework in the same commit as the first CRM screens.

## Definition of done

Phase 1 is complete only when the dashboard and customer workflows are implemented, tested against persisted data, protected by server-side authorization, usable in empty/error states, and pass the recorded CI build and test suite. Documentation or mock screens alone do not satisfy this definition.
