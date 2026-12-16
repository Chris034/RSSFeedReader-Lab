# Tasks: Manage Feed Subscriptions

**Input**: Design documents from `/specs/001-manage-feed-subscriptions/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/subscriptions.openapi.yaml

**Organization**: Tasks are grouped by user story to enable independent implementation and testing.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: User story mapping (US1 or US2)
- Every task includes an exact file path.

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the ASP.NET Core backend, Blazor frontend, and test project structure.

- [x] T001 Create the solution and backend/frontend project directories in `RSSFeedReader.sln`
- [x] T002 [P] Create the ASP.NET Core Web API project in `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj`
- [x] T003 [P] Create the Blazor WebAssembly project in `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj`
- [x] T004 [P] Create the xUnit backend test project in `backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj`
- [x] T005 Add backend and test projects to `RSSFeedReader.sln`
- [x] T006 [P] Configure backend launch settings for `http://localhost:5151` in `backend/RSSFeedReader.Api/Properties/launchSettings.json`
- [x] T007 [P] Configure frontend launch settings for `http://localhost:5213` in `frontend/RSSFeedReader.UI/Properties/launchSettings.json`
- [x] T008 Configure the frontend API base URL in `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish shared backend startup, CORS, data state, configuration, and test infrastructure.

**CRITICAL**: No user story implementation can begin until this phase is complete.

- [x] T009 Add the `Subscription` request/response model with `Subscription.Url` cited from `data-model.md` in `backend/RSSFeedReader.Api/Models/Subscription.cs`
- [x] T010 Add a process-lifetime in-memory subscription store as a singleton in `backend/RSSFeedReader.Api/Models/SubscriptionStore.cs`
- [x] T011 Configure dependency injection and CORS for the frontend origin in `backend/RSSFeedReader.Api/Program.cs`
- [x] T012 Configure the frontend HttpClient from `ApiBaseUrl` in `frontend/RSSFeedReader.UI/Program.cs`
- [x] T013 Remove the Blazor template demo pages and conflicting root routes from `frontend/RSSFeedReader.UI/Pages/`
- [x] T014 Remove demo navigation entries and make the MVP subscription route the landing route in `frontend/RSSFeedReader.UI/Layout/NavMenu.razor`
- [x] T015 Add shared test fixtures or web application factory setup in `backend/RSSFeedReader.Api.Tests/`
- [x] T016 Verify backend and frontend routing/startup with a clean build before story work

**Checkpoint**: Backend API foundation, frontend configuration, routing cleanup, and test infrastructure are ready.

---

## Phase 3: User Story 1 - Add a Feed Subscription (Priority: P1) MVP

**Goal**: A user can submit a URL and have it added to the current in-memory subscription collection.

**Independent Test**: Submit a valid URL through the UI and confirm that the same value is returned
by the backend and appears in the subscription list.

### Tests for User Story 1

- [x] T017 [P] [US1] Add unit or integration coverage for adding a valid `Subscription.Url`, according to `data-model.md`, in `backend/RSSFeedReader.Api.Tests/SubscriptionEndpointTests.cs`
- [x] T018 [P] [US1] Add coverage for rejecting an empty or whitespace-only `Subscription.Url`, according to `data-model.md`, in `backend/RSSFeedReader.Api.Tests/SubscriptionEndpointTests.cs`
- [x] T019 [P] [US1] Add contract coverage for `POST /api/subscriptions` from `contracts/subscriptions.openapi.yaml` in `backend/RSSFeedReader.Api.Tests/SubscriptionEndpointTests.cs`

### Implementation for User Story 1

- [x] T020 [US1] Implement the `POST /api/subscriptions` endpoint using `Subscription.Url` rules from `data-model.md` in `backend/RSSFeedReader.Api/Program.cs`
- [x] T021 [P] [US1] Implement backend add behavior and preserve the submitted URL exactly in `backend/RSSFeedReader.Api/Models/SubscriptionStore.cs`
- [x] T022 [US1] Create the subscription entry UI with URL input and add action in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [x] T023 [US1] Add API submission logic and a clear empty-value message in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [x] T024 [US1] Refresh the displayed list immediately after a successful add in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`

**Checkpoint**: User Story 1 is complete and independently demonstrates subscription addition.

---

## Phase 4: User Story 2 - View Feed Subscriptions (Priority: P2)

**Goal**: A user can view all session subscriptions or a clear empty state.

**Independent Test**: Load the page with no entries, add entries, and confirm every entry remains
visible while the backend process is running.

### Tests for User Story 2

- [x] T025 [P] [US2] Add coverage for an empty subscription list in `backend/RSSFeedReader.Api.Tests/SubscriptionEndpointTests.cs`
- [x] T026 [P] [US2] Add coverage for multiple session subscriptions in `backend/RSSFeedReader.Api.Tests/SubscriptionEndpointTests.cs`
- [x] T027 [P] [US2] Add contract coverage for `GET /api/subscriptions` from `contracts/subscriptions.openapi.yaml` in `backend/RSSFeedReader.Api.Tests/SubscriptionEndpointTests.cs`

### Implementation for User Story 2

- [x] T028 [US2] Implement `GET /api/subscriptions` in `backend/RSSFeedReader.Api/Program.cs`
- [x] T029 [P] [US2] Return the current process-memory collection without persistence or feed operations in `backend/RSSFeedReader.Api/Models/SubscriptionStore.cs`
- [x] T030 [US2] Load subscriptions when `Subscriptions.razor` initializes in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`
- [x] T031 [US2] Render a readable subscription list and distinguish it from the empty state in `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`

**Checkpoint**: User Stories 1 and 2 work together and remain independently verifiable.

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Complete security, quality, configuration, and end-to-end validation.

- [x] T032 [P] Verify no Blazor ambiguous routes remain across `frontend/RSSFeedReader.UI/Pages/*.razor`
- [x] T033 [P] Verify backend CORS and frontend API URL use matched localhost configuration in `backend/RSSFeedReader.Api/Program.cs` and `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`
- [x] T034 [P] Confirm no feed fetching, parsing, persistence, removal, polling, or rich rendering was introduced by a final scope review
- [x] T035 Run the backend test project and resolve failures in `backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj`
- [x] T036 Perform clean frontend and backend builds for `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj` and `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj`
- [x] T037 Execute the browser and restart scenarios in `specs/001-manage-feed-subscriptions/quickstart.md`
- [x] T038 Review implementation against the principles and governance gates in `.specify/memory/constitution.md`

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies; starts immediately.
- **Foundational (Phase 2)**: Depends on Setup and blocks all user stories.
- **User Stories (Phase 3+)**: Depend on Foundational; US1 and US2 may proceed in parallel once the
  foundation is complete.
- **Polish (Phase 5)**: Depends on both user stories reaching their checkpoints.

### User Story Dependencies

- **US1 (P1)**: Independent after Foundational. Provides the add behavior and first MVP slice.
- **US2 (P2)**: Independent after Foundational and uses the same subscription model/store created
  for US1.

### Within Each User Story

- Tests for the story are written before implementation.
- The Subscription model and store precede story endpoints.
- Backend endpoint behavior precedes or accompanies frontend integration.
- Each checkpoint must be verified before advancing.

---

## Parallel Execution Examples

### User Story 1

- T017-T019 may run together in `backend/RSSFeedReader.Api.Tests/SubscriptionEndpointTests.cs`.
- T021 may run independently while T022 and T023 edit the frontend page, after T020 establishes
  the endpoint shape.

### User Story 2

- T025-T027 may run together in `backend/RSSFeedReader.Api.Tests/SubscriptionEndpointTests.cs`.
- T029 and T030 may proceed independently after T028 establishes the list contract.

---

## Implementation Strategy

### MVP First

1. Complete Phase 1 Setup.
2. Complete Phase 2 Foundational.
3. Complete Phase 3 User Story 1.
4. Stop and validate add behavior independently.
5. Add US2 for the complete MVP subscription workflow.

### Incremental Delivery

1. Foundation ready.
2. Deliver US1 independently.
3. Add US2 and verify both stories together.
4. Run Polish and quickstart validation.

---

## Notes

- Tasks marked `[P]` have no dependency on incomplete tasks in the same execution step.
- [US1] and [US2] tasks are traceable to the specification stories.
- All implementation paths are exact repository-relative paths.
- Tests are included because the constitution requires automated behavior coverage.
