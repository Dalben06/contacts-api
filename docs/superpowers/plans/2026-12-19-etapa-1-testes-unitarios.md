# Etapa 1 Unit Tests Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add fast, database-free unit tests that protect authentication and contact Domain/Application behavior.

**Architecture:** Create one MSTest project per module, use real domain objects and AutoMapper profiles, and mock only repository boundaries. Enforce the approved coverage thresholds in ordinary `dotnet test` runs without pulling later demo stages into this change.

**Tech Stack:** .NET 8, MSTest, FluentAssertions, Moq, Coverlet, AutoMapper

**Spec:** `features/checklist-primeira-demo.md`, section `1. Criar testes unitários com MSTest`

## Global Constraints

- Keep production behavior and .NET 8 unchanged.
- Create `Contacts.Auth.UnitTests` and `Contacts.Contact.UnitTests`; create no Core test project yet.
- Require at least 80% line coverage and 70% branch coverage in Domain and Application, excluding passive DTOs, configuration, migrations, and generated code.
- Use mocks only for external repository dependencies; use real domain objects and AutoMapper profiles.
- Unit tests must run without a database, Docker, or network.
- Do not implement PostgreSQL, modern password hashing, HTTP contract changes, or later demo functionality.
- Mark checklist items only after their evidence passes.

## Review Focus

- Legacy HMAC-SHA512 hashes must accept the known password and reject wrong or malformed inputs.
- Registration must not persist duplicate users or users whose password cannot be hashed.
- Contact writes must always pass the account owner to the repository and avoid writes when no owned contact is returned.
- Contact validation must reject missing required values and values over approved limits before persistence.
- Coverage enforcement and the Docker restore must remain reproducible from the repository root.

---

### Task 1: Prepare isolated execution

- [ ] Create `feature/etapa-1-testes-unitarios` from `origin/master` in an isolated worktree.
- [ ] Run the baseline `dotnet test contacts-backend.sln -c Release` and record existing warnings.
- [ ] Save this approved plan and initialize the execution ledger.

### Task 2: Configure test projects and coverage

**Files:** Create both `Tests/*UnitTests/*.csproj`; modify `contacts-backend.sln` and `Source/Contacts.WebApi.API/Dockerfile`.

- [ ] Add MSTest, FluentAssertions, Moq, and Coverlet with exact package versions.
- [ ] Reference only the matching Domain/Application projects and add both test projects to the solution.
- [ ] Configure ordinary `dotnet test` to collect module-scoped coverage and fail below 80% lines or 70% branches.
- [ ] Add test project files to the Docker restore layer and verify restore/build.

### Task 3: Protect authentication domain and validation behavior

**Files:** Create auth Domain and validation test files under `Tests/Contacts.Auth.UnitTests`.

- [ ] Write tests for registration password requirements and generated legacy hash dimensions.
- [ ] Write deterministic legacy-hash tests for correct, wrong, null, whitespace, malformed, and invalid-length values.
- [ ] Write tests for username validation and registration/authentication DataAnnotations.
- [ ] Run the auth test project and confirm the new tests pass.

### Task 4: Protect authentication application behavior

**Files:** Create `Application/AuthServiceTests.cs` and `Application/AuthProfileTests.cs`.

- [ ] Test login not-found, wrong-password, valid JWT claims, malformed legacy hash, and repository failure.
- [ ] Test duplicate, successful, invalid-password, and repository-failure registration paths.
- [ ] Test empty, missing, and existing authenticated-user paths and session population.
- [ ] Use the real AutoMapper profile and verify its externally visible mapping.
- [ ] Run the auth test project and confirm coverage thresholds pass.

### Task 5: Protect contact domain, validation, and mapping behavior

**Files:** Create contact Domain, validation, and profile test files under `Tests/Contacts.Contact.UnitTests`.

- [ ] Test required and maximum-length rules, formatted phone number, and valid optional email.
- [ ] Test disable state and audit values with bounded timestamp assertions.
- [ ] Test PersonViewModel DataAnnotations, including invalid email.
- [ ] Test mapping normalization, owner propagation, and UUID preservation/generation.

### Task 6: Protect contact application behavior

**Files:** Create `Application/PersonAppServiceTests.cs`.

- [ ] Test successful and invalid create behavior, normalized persisted data, and repository failures.
- [ ] Test successful update, invalid input, missing/foreign contact, owner propagation, and internal ID preservation.
- [ ] Test successful remove, missing/foreign contact, deletion audit, and no unintended writes.
- [ ] Test read/list/filter success and error paths without database access.
- [ ] Run the contact test project and confirm coverage thresholds pass.

### Task 7: Prove test sensitivity and infrastructure independence

- [ ] Temporarily remove one `Person.Validate` branch and prove its named test fails.
- [ ] Restore the branch without committing the mutation and prove the suite passes.
- [ ] Confirm test projects reference no Data, WebApi, database, Docker, Testcontainers, or network component.

### Task 8: Verify and record completion

- [ ] Run restore, Release build, the complete test suite with thresholds, and a clean Docker image build.
- [ ] Record test count, coverage values, commands, and date in the checklist.
- [ ] Set item 1 to `Concluído` and mark only verified item-1 checkboxes.

### Task 9: Review and deliver

- [ ] Review status, diff, and recent history; run a fresh whole-branch code review.
- [ ] Fix Critical/Important findings with RED-GREEN tests and rerun the suite.
- [ ] Commit focused changes, push the branch, and open a pull request to `master` with verification evidence.
