# BillioIntegrationTest

End-to-end tests for the Biller API: TUnit tests that call a running Biller stack over HTTP.

## Running
- The safe way is Biller's throwaway test stack (`README.md`, "Run"): it has its own database and ports.
- Against an API you started yourself: `docker compose up -d --build` in `../Biller`, which needs
  Biller's `.env` (Biller's README, "Secrets") (API at http://localhost:8090), then `dotnet test BillioIntegrationTest.sln`. That deletes the data of that stack.
- The tests delete **all** data through the API before and after the run (`Tests/TestPreparation.cs`).
  Never point them at production.
- CI clones the Biller branch with the same name as this branch, or Biller master if there isn't
  one. Biller's CI does the same the other way round, so an API change and its tests go on branches
  with the same name.

## How the tests are built
- One file per resource in `src/IntegrationTests/Tests/`. They run as one chain with `[DependsOn]`:
  users → sellers → customers → items → invoices.
- Test data comes from `<Resource>TestDataSources` through `[MethodDataSource]`, as `TestCaseModel<T>`
  or `TestCaseError<T>` with a `TestName` that shows in the output. A source returns
  `IEnumerable<Func<TestCaseModel<T>>>` (`yield return () => new() { ... }`), so each test gets its own
  copy of its case; the test method still takes `TestCaseModel<T>`. A source that returns the case
  itself gives TUnit0046.
- Entities created by one test are kept in the `Saved<Resource>s` dictionaries for later tests.
- Error cases check the status code, message and extended message (`ErrorModel`).
- The HTTP clients come from the `BillerContracts.Clients` NuGet package (same version as BillerFrontEnd),
  built once in `ApiClients/TestClients.cs`. URLs are in `appsettings.json` (`ClientsOptions`); environment
  variables such as `ClientsOptions__UserUrl` override them. Set all six: a left-out one still
  points at port 8090, and the tests delete the data there. In WSL with Windows `dotnet.exe`, the
  variables need `WSLENV` too (`README.md`, "Configuration").
- A failing call throws `ClientAPIException`, whose `Error` holds the status code, message and extended
  message. Error tests: `ErrorModel error = (await Assert.ThrowsAsync<ClientAPIException>(() => call))!.Error!;`

## Conventions
- Expected values come from the request, the spec, or data the test set up, never from the response being checked.
- Assert every field of a response, as the existing tests do.
- A new Biller endpoint or rule gets a success test and one test per error.
- Don't read PDF content: no PDF parsing library, no asserts on text, titles or totals inside a PDF.
  A PDF endpoint's test checks the status, `application/pdf`, the file name and the `%PDF-` header.
- No AutoMapper or any other mapping library, in any Biller repo. Build requests by hand.
- Update `README.md` in the same change when the change makes it wrong: a new or changed command,
  setting, port, endpoint group, package, or project layout. And `docs/README_lt.md`, its Lithuanian
  translation, with it.
- Plans for work only in this repo go in `docs/plans/BIL-<n>-<slug>.md` here. Plans that change
  several repos live in Biller's `docs/plans/`.
- Before reading, comparing or using another Biller repo (including the Biller you run against),
  put it on the branch with this branch's name, else on up-to-date master:
  `bash ../Biller/.claude/skills/_sync-repos/scripts/sync-repos.sh --branch "$(git branch --show-current)" Biller BillerContracts BillerFrontEnd`
  (add `--sync` to switch and fast-forward).

## Writing code
Write code that a simplification pass would leave as it is. Clear beats short.
- Reuse first. Before writing a helper, query, check or mapping, look for one in this repo (the
  same layer of an existing feature), in .NET and in the framework, and use it. Don't hand-build
  what the framework or the database already guarantees.
- The smallest change that does the task: no type, layer, interface, option, parameter or wrapper
  it doesn't need, and no helper with one caller unless it names a concept. Change only the code
  the task touches; name other improvements in the reply instead of making them.
- Reuse before copying: when a method or record already does the job, use it instead of adding a
  near-copy with small differences or a `bool` that switches behaviour. A new resource's tests are
  not near-copies: it gets its own file in `Tests/` with its `<Resource>TestDataSources`, like
  `ItemTest.cs`, using `TestCaseModel<T>` and `DeleteAll`.
- No duplicate state: inside a class or page, don't keep a field that only mirrors another one
  (a flag next to the value it tests, a count next to its list); compute it where it's used.
  A new column, table or saved copy is a design decision: add one only when the plan or this
  file says so.
- Flat control flow: guard clauses and early returns, at most two levels of nesting, no nested
  ternaries (a `switch` expression or `if`/`else` instead). Readable steps over dense one-liners.
- The codebase's words: name a value after its type and the domain (`invoiceEntities`, `Sellers`,
  "version"), not after the conversation or the task. No generic name for a value of a known type:
  an invoice item is `invoiceItem`, never `item`; no `result` or `data`. A generic name stays only
  where the type is generic (`QueryPage<T>` returns `Items`); a lambda parameter may be one or two
  letters (`i`, `ii`). Rename existing names only in code the task changes.
- Types, not strings: the existing enums and constants and `nameof`, not raw strings or magic numbers.
  In tests an expected message or number never comes from the constant the code uses: write the
  spec's literal, or take it from the request or the test's own data.
- One job per method and class, in the place this file says it goes.
- Fetch what a request needs in one call: filter, page and join where the data is (SQL, the API).
  No call per row, no loading a list to find one row. Don't add checks the operation already makes
  (a constraint, an affected-row count, the API's 404) beyond what the existing features do.
- Async all the way: `await`, never `.Result` or `.Wait()`.
- An error never stops the application. Throw, and let the exception reach the code that handles
  it: in the API the error middleware (`ErrorChecking`), which logs it and answers with the right
  status code and message; in a background job its loop, which logs it and carries on; in the front
  end the error boundary, which logs it and shows a message. Add no other `catch` that only logs,
  rethrows or returns a default. A `catch` that turns an exception into a check's answer is fine
  (`EmailValidator` returns false, so the request gets 400), and so is one that logs the error of a
  call a newer call replaced and drops it (`Customers_add.razor`).
- In scripts and makefiles every failure is either fatal or handled where it happens. A command
  whose result later steps need stops the run (`&&`, `|| exit 1`). A command allowed to fail says
  so: it is a condition (`if`, `&&`, `||`), or it has `|| <fallback>` that warns when the run goes
  on with older data (`sync-repos.sh`: "fetch failed, using the last fetched state"). No pipe or
  `$(...)` hides any other failure.
- No dead code: remove the usings, parameters, methods and files the change left unused (search the
  repo first), and leave no commented-out code. A public type or member of BillerContracts is its
  API, used by the other repos: removing, renaming or reshaping one is a breaking change (a major
  version, BillerContracts' Conventions), never a cleanup; name it in the reply instead.
- Comments, where this file allows them, say why, never what the code already says, and carry no
  history ("changed in BIL-x"): git has it. XML docs where the project requires them.
- Never simplify away a safety check (validation, ownership, a data-loss guard), and never loosen an
  assert, skip a test or weaken a type to make code pass.
- Before calling code done, read the diff once as a reviewer with these rules and fix what it finds.

## Package limits
Every Biller repo has these limits. Keep them when updating packages.
- Target `net10.0`. A package whose newest version needs a newer .NET stays on the last version that
  supports `net10.0`, until all four repos move .NET together.
- QuestPDF: Community licence only (`LicenseType.Community`). Before an update, check that the
  business still qualifies (under USD 1M revenue, not public sector or publicly traded) and read the
  new version's licence.
- Assertions: AwesomeAssertions (Apache 2.0). Don't add FluentAssertions back: v8+ needs a paid
  licence for commercial use.
- Moq: below 4.20.0, pinned as `[4.18.4,4.20.0)` (4.20.0 added SponsorLink build-time telemetry).
- xUnit: `xunit.v3.mtp-off`, not `xunit.v3`. The .NET 10 SDK's `dotnet test` doesn't run xUnit's
  default Microsoft.Testing.Platform runner through VSTest, and the test scripts rely on VSTest.
- Before taking a new major version, read its release notes and check its licence.
- This repo only: the tests use TUnit (MIT), with its own assertions (`Assert.That(...)`). TUnit runs
  only on Microsoft.Testing.Platform, which the .NET 10 SDK's `dotnet test` won't run through VSTest,
  so `global.json` opts in to the new runner (`"test": { "runner": "Microsoft.Testing.Platform" }`).
  Keep it. With it, TRX output is `--report-trx --report-trx-filename <file>`, not `--logger trx`;
  Biller's CI checks for this file to pick the arguments.

## Before a PR
1. Run the tests against the matching Biller branch. Paste the summary line with the passed/failed counts.
2. Check `README.md` and `docs/README_lt.md` against the diff, and update both when the change makes them wrong.
3. Run `/code-review high` on the branch on Opus at high effort (when the session runs another model
   or a lower effort, start a general-purpose agent with `model: opus` and `effort: high` that runs
   it), and tell it to follow `REVIEW.md`. Fix Important findings,
   answer the rest, at most 3 rounds.
4. Fill `.github/pull_request_template.md`.
