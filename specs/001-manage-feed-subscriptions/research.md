# Phase 0 Research: Manage Feed Subscriptions

## Decision: ASP.NET Core Web API plus Blazor WebAssembly

**Rationale**: The stakeholder technical stack explicitly selects these cross-platform .NET
applications. They separate backend data ownership from frontend interaction and support later
feed operations and persistence.

**Alternatives considered**:
- Blazor-only storage: rejected because stakeholders assign subscription storage and API operations
  to the backend.
- Persistence such as SQLite or a database: rejected for MVP scope and data-loss behavior.

## Decision: In-memory subscription collection

**Rationale**: A process-memory collection is sufficient for the single-user local POC and directly
satisfies the documented session-only behavior.

**Alternatives considered**:
- SQLite or Entity Framework: deferred until persistence is requested.
- Browser local storage: deferred because backend responsibility includes storing and returning
  subscriptions.

## Decision: Submit and list API operations

**Rationale**: Separate operations support immediate UI updates and keep add/list behavior
independently testable.

**Alternatives considered**:
- Frontend-only state: rejected because the MVP plan requires a backend API.
- Combined add-and-list operation: rejected because it weakens the simple list contract.

## Decision: Empty-value rejection, no feed validation

**Rationale**: The MVP must prevent empty submissions, while stakeholder guidance says to assume
valid feed URLs and not fetch or parse them.

**Alternatives considered**:
- Full URL syntax and network validation: rejected to avoid implementing unsupported feed behavior.
- Allow empty strings: rejected because the specification requires clear rejection.

## Decision: Explicit localhost configuration and CORS

**Rationale**: Separate frontend and backend origins require matched launch ports, an API base URL,
and an allowed frontend origin for reliable local development.

**Alternatives considered**:
- Hard-coded API URL: rejected by project constitution and maintainability requirements.
- Permissive CORS policy: rejected because security principles require configured origins.

## Decision: Manual browser and xUnit validation

**Rationale**: xUnit covers backend behavior and browser execution covers the real add/list UI.
No feed HTTP client is introduced.

**Alternatives considered**:
- Integration test only: insufficient to verify frontend rendering and interaction.
- End-to-end automation dependency: not required for this simple MVP and would add setup cost.
