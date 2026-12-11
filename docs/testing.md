---
tags: [testing]
---

# Testing

How a test is written once it's warranted — *when* a test is mandatory is in [engineering-principles](engineering-principles.md#testing).

## Structure — Given-When-Then

- Every test reads as Given → When → Then, and its body is split into three commented blocks in that order (`// Given`, `// When`, `// Then`), replacing generic Arrange/Act/Assert labels.
- One test per scenario — don't cram multiple Given/When combinations and several unrelated assertions into a single test.

## Mocking policy

- **Use test doubles for dependencies that require isolation** — repositories, services, external clients, clock/time providers. A unit test never touches a real database, network call, or filesystem.
- Integration tests are the ones that exercise real infrastructure — they trade mock isolation for confidence that the actual EF Core mapping and DbUp-applied Postgres schema behave correctly. Don't mix the two styles in the same test class.
- Widget tests assert on what the user actually sees (rendered text, roles) for a given state — never on private state/internal fields a refactor could change without changing behavior.

## What to test

- Prefer testing through the public API of a class/service/Cubit, not its private implementation details.

## Backend (ASP.NET Core)

- **Stack**: **xUnit** as the test runner, **Moq** for mocking, and xUnit's own `Assert` for assertions — **no separate assertion library**. `FluentAssertions` is specifically excluded: versions 8+ require a commercial license (see [dependency-management](dependency-management.md)), and this repo's default is to never carry that risk, even on a version that's currently free.
- **Testcontainers** (`Testcontainers.PostgreSql`) for integration tests that need a real Postgres — never a shared manual-dev instance. Each integration test class spins up its own ephemeral container.
- Test method names: `Given_<context>_When_<action>_Then_<outcome>`.

```csharp
[Fact]
public async Task Given_ReportBelongsToAnotherUser_When_GetById_Then_ThrowsNotFoundAppException()
{
    // Given
    var repositoryMock = new Mock<IReportRepository>();
    repositoryMock.Setup(r => r.GetByIdAsync(reportId, otherUserId)).ReturnsAsync((Report?)null);
    var sut = new ReportService(repositoryMock.Object, customerRepositoryMock.Object);

    // When
    var act = () => sut.GetByIdAsync(reportId, otherUserId);

    // Then
    await Assert.ThrowsAsync<NotFoundAppException>(act);
}
```

## Mocking

- Use Moq for dependencies that need a test double, such as an external payment gateway.

## Tests by feature and operation

Mirror the feature layout in the test suite. For example, put the create-order persistence scenarios in `tests/Api.Tests/Features/Orders/Create/CreateOrderIntegrationTests.cs`.

- Exercise business rules directly with xUnit. Given five units in stock, reserving six should fail and leave five available.
- Exercise the HTTP contract with an HTTP test client. POST a create-order request to `/api/v1/orders` and assert the 201 status and the fields in the public response.
- Exercise atomic writes through the real operation. Apply DbUp migrations to the Testcontainers PostgreSQL database. Resolve the real operation and its AppDbContext in a fresh service scope.

For example, given a unique order reference, commit a product with five units and an existing order with reference `ORD-001` as setup. Run each scenario from this initial state:

| Operation | Expected persisted state |
|---|---|
| Create `ORD-002` for two units. | Stock is three and the new order exists. |
| Create another `ORD-001` for two units. Assert that the database rejects the duplicate reference during save or commit. | Stock is five and exactly one order has reference `ORD-001`. |

Dispose the operation's scope and query through a new AppDbContext so the assertions read persisted values. To exercise rollback of an earlier write specifically, use a failure that occurs after that write has reached the database. An ORM may issue the failing insert first, in which case the duplicate-reference scenario verifies the final state without exercising that ordering.

## Frontend (Flutter)

- **Stack**: `flutter_test` for unit and widget tests, **mocktail** for mocking, **`bloc_test`** for testing Cubit state transitions.
- Nested with `group`, the expectation in the innermost `test`:

```dart
group('given a report with no customer', () {
  group('when submitting the form', () {
    test('then emits a validation error state', () {
      // Given
      final repositoryMock = MockReportRepository();

      // When
      // ...

      // Then
      // ...
    });
  });
});
```

- For a Cubit, `bloc_test`'s own `blocTest(...)` already expresses Given-When-Then structurally (`build`/`seed` = Given, `act` = When, `expect` = Then) — use its built-in shape instead of nesting `group`/`test` manually.
- Dependencies arrive via constructor/GetIt injection. Widget tests use `pumpWidget` with mocked Cubits provided via `BlocProvider`; the Cubit's own state logic has its own unit test.

## Sources

Record any testing-library API verified against official docs in `docs/SOURCES.md` per [backend-sources](backend-sources.md) / [frontend-sources](frontend-sources.md).
