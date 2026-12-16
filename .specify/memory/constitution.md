<!--
Sync Impact Report:
- Version change: template -> 1.0.0
- Added principles: Security by Default; Maintainable Architecture; Testable Quality;
  MVP Scope Discipline; Safe Incremental Evolution
- Added sections: Security and Configuration Requirements; Development Quality Gates
- Removed sections: none
- Templates requiring follow-up: none
- Follow-up TODOs: none
-->

# RSS Feed Reader Constitution

## Core Principles

### I. Security by Default

The application MUST validate all untrusted input at trust boundaries, including subscription URLs
and future feed URLs. API contracts MUST define and enforce non-empty values and bounded string
lengths. Secrets and tokens MUST NOT be committed, logged, or returned through API responses.
Backend CORS MUST allow only configured frontend origins, and future HTTP feed retrieval MUST
restrict unsafe schemes and protect against SSRF where applicable. Error responses MUST avoid
exposing stack traces or sensitive implementation details.

### II. Maintainable Architecture

The ASP.NET Core Web API MUST own backend data operations and application rules, while the Blazor
WebAssembly frontend MUST own presentation and user interaction. Frontend API configuration MUST
come from configuration rather than duplicated hard-coded endpoints. New behavior MUST use clear
names, small focused types and methods, and explicit data contracts; dependencies MUST be
introduced only when they solve a documented need.

### III. Testable Quality

Every behavior change MUST include appropriate automated tests. API input, subscription listing,
and frontend state behavior MUST be covered at the smallest useful test level, and integration
tests MUST verify frontend-backend communication as boundaries are changed. Tests MUST be
deterministic, isolated, and runnable with documented .NET commands before changes are accepted.

### IV. MVP Scope Discipline

Implementation MUST satisfy only the documented MVP or explicitly approved extension scope.
The MVP MUST not add feed fetching, parsing, persistence, removal, background polling, or rich
rendering. A feature MUST remain simple and complete rather than introducing speculative
abstraction or infrastructure. Deferred requirements MUST be preserved in the backlog or planning
artifacts rather than implemented silently.

### V. Safe Incremental Evolution

Architecture and public contracts MUST support future persistence, feed fetching, parsing, and
background processing without requiring a rewrite. Changes MUST preserve existing behavior unless
the specification explicitly changes it. Database, feed, polling, and rendering concerns MUST be
isolated behind interfaces or clear application boundaries so that MVP implementation can evolve
without destabilizing working features.

## Security and Configuration Requirements

The backend and frontend MUST use the same configured localhost ports and CORS origin definitions
provided by their launch and application configuration. Configuration values MUST be read from
`launchSettings.json` or application settings, with safe development defaults only. When feed
fetching is introduced, outbound requests MUST use timeouts, cancellation, bounded response handling,
and standardized error responses. HTML or feed content MUST be treated as untrusted, and rich content
MUST be sanitized before rendering.

## Development Quality Gates

Before feature implementation is accepted, the implementation MUST pass a clean build and relevant
tests. The Blazor route table MUST be verified to contain no ambiguous routes, and template demo
pages MUST be removed when they conflict with the MVP routes. Pull requests MUST include a concise
summary, the behavior and security risks addressed, and exact validation results. Code MUST not
introduce compiler warnings, failed tests, secrets, or unrelated formatting changes.

## Governance

This constitution supersedes informal implementation practices for the RSS Feed Reader project.
Amendments require a documented rationale, a version increment, and a synchronized update to
dependent specifications or plans where affected. The constitution MUST be reviewed for compliance
during specification, implementation, and pull-request review.

- **Version increment policy:** MAJOR for incompatible governance or principle removals; MINOR for
  new principles or materially expanded requirements; PATCH for clarifications or corrections.
- **Compliance review:** Every implementation plan and task set MUST identify applicable principles,
  and reviewers MUST reject work that omits required security, test, scope, or maintainability gates
  without documented approval.
- **Exception handling:** A principle may be waived only for an explicit approved scope or technical
  constraint, with the exception and remediation recorded in the relevant specification or plan.

**Version**: 1.0.0 | **Ratified**: 2026-12-16 | **Last Amended**: 2026-12-16
