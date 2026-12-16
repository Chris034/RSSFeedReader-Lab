# Data Model: Manage Feed Subscriptions

## Subscription

The MVP has one session-only entity.

| Field | Type | Required | Rules |
|---|---|---:|---|
| Url | String | Yes | Non-empty after trimming; displayed exactly as originally submitted |

**Identity**: No separate identifier is required for MVP operations. Duplicate submissions may
create duplicate entries.

**Storage**: Kept in a process-memory collection in the backend. The collection is reset when the
backend process restarts.

**Relationships**: None.

**State transitions**: A subscription is created by a successful add operation and remains present
until process restart. Removal is out of scope.

**Validation**:
- Reject null, empty, or whitespace-only values.
- Do not fetch or validate RSS/Atom availability.
- Do not normalize or modify the submitted URL.
