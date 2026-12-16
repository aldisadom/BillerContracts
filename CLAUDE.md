# BillerContracts

Request/response records, enums and typed HTTP clients for the Biller API. Published to NuGet as
two packages that always share one version.

## Projects
- `Contracts` → package `BillerContracts`: records in `Requests/<Resource>/` and `Responses/<Resource>/`, enums in `Enums/`.
- `Clients` → package `BillerContracts.Clients`: one client per resource (`Clients/<X>Client.cs` and
  `Interfaces/I<X>Client.cs`) on top of `BaseHttpClient`, registered in `DependencyInjection.cs`,
  with URLs from `ClientsOptions`.
- `Clients.Tests`: xUnit v3 (`xunit.v3.mtp-off`, so `dotnet test` stays on VSTest under the .NET 10
  SDK), AwesomeAssertions and Moq. `FakeHttpMessageHandler` checks the method, URL and body each client sends.

## Who uses it
- Biller: `BillerContracts` in `src/Domain/Domain.csproj`.
- BillioIntegrationTest: `BillerContracts.Clients` in `src/IntegrationTests/IntegrationTests.csproj`.
- BillerFrontEnd: `BillerContracts.Clients` in `src/FrontEnd/FrontEnd.csproj`.

A change reaches them only after a publish and a version bump in each repo.

## Conventions
- The namespace is `BillerContracts.` plus the folder path (`Requests/User/` → `BillerContracts.Requests.User`).
- Records use `{ get; set; }` with `= string.Empty` / `= []` defaults. List queries inherit `Requests/PagedRequest` (`Page`, `PageSize`) and add their filters; list
  responses inherit `Responses/PagedResponse` (`TotalCount`, `Page`, `PageSize`) and add their list.
  A list the API doesn't page (an item's versions) is a plain record with its list and the parent id,
  no paging fields.
- Biller stores enums as numbers, and clients send them in query strings by name (`PageSize=p25`).
  Add new values at the end. Never change a number or rename a member.
- A new Biller endpoint needs a method on its client and interface, and a client test.
- Renaming or removing a property, enum member or namespace breaks consumers: bump the major version.
  So does dropping or raising a target framework (`net8.0` → `net10.0` made 5.0.0).
- No AutoMapper or any other mapping library, in any Biller repo. Map with hand-written extension methods.
- Update `README.md` in the same change when the change makes it wrong: a new or changed command,
  setting, port, endpoint group, package, or project layout. And `docs/README_lt.md`, its Lithuanian
  translation, with it.
- Plans for work only in this repo go in `docs/plans/BIL-<n>-<slug>.md` here. Plans that change
  several repos live in Biller's `docs/plans/`.
- Before reading, comparing or using another Biller repo, put it on the branch with this branch's
  name, else on up-to-date master:
  `bash ../Biller/.claude/skills/_sync-repos/scripts/sync-repos.sh --branch "$(git branch --show-current)" Biller BillerFrontEnd BillioIntegrationTest`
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
  near-copy with small differences or a `bool` that switches behaviour. A new resource's records
  are not near-copies: each request and response gets its own record in `Requests/<Resource>/` and
  `Responses/<Resource>/`, list ones inherit `PagedRequest`/`PagedResponse`, and its client
  inherits `BaseHttpClient`.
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
- This repo only: the published `Clients` package keeps its Microsoft.Extensions references at the
  lowest version it needs (8.0.x), not the newest. A higher floor forces every consumer onto it
  (NU1605 when a consumer pins 8.x). `Clients.Tests` pins each floor (Configuration 8.0.0 for Http,
  Options 8.0.2, Options.ConfigurationExtensions 8.0.0), so raising one fails the build. A new
  reference in `Clients` gets its own pin there.

## Publishing (the owner's action)
Run the `Publish` workflow (GitHub Actions, input `package_version` as `MAJOR.MINOR.PATCH`). It runs
CI first. From master it publishes that version. From another branch it publishes
`<version>-preview.<run>`, so consumers can try a change before it is merged. The version has no
default. Before pushing, a run leaves out a package that nuget.org already has at that version from
the same commit, so a run that failed halfway can run again ("Re-run failed jobs", or a new run on
that commit). It fails when a package has the version from another commit, when every package
already has it, or when a branch run asks for a preview of a version that is already released.

## Coverage
CI reports unit-test coverage in the job summary and fails below `COVERAGE_MIN_LINE` /
`COVERAGE_MIN_BRANCH` in `.github/workflows/CI.yaml`, which are master's coverage minus 1 point,
rounded down to one decimal. Coverage never goes down.

Measure it in Release, as CI does (Debug gives other numbers), from empty result folders: ReportGenerator
merges every run it finds, so old runs would count.

```bash
rm -rf TestResults coveragereport
dotnet test -c Release --collect "XPlat Code Coverage" --results-directory TestResults
reportgenerator -reports:"TestResults/*/coverage.cobertura.xml" -targetdir:coveragereport -reporttypes:TextSummary
grep -E "Line coverage|Branch coverage" coveragereport/Summary.txt
```

Before opening a PR, after the last code change, compare the numbers with the minimums + 1: lower means
add tests; higher means raise the minimums in the branch to the new numbers minus 1, so the PR carries
them. If the PR's CI gate line shows other numbers, set the minimums this branch raised from CI's
numbers instead. Never go below master's minimums.

## Before a PR
1. `dotnet build -c Release`, then the coverage commands in "Coverage", which run the tests. Paste the
   `Passed!/Failed!` line and the line and branch numbers.
2. Check `README.md` and `docs/README_lt.md` against the diff, and update both when the change makes them wrong.
3. Run `/code-review high` on the branch on Opus at high effort (when the session runs another model
   or a lower effort, start a general-purpose agent with `model: opus` and `effort: high` that runs
   it), and tell it to follow `REVIEW.md`. Fix Important findings,
   answer the rest, at most 3 rounds.
4. Once the code is final, compare the coverage with the minimums + 1 ("Coverage"), measuring again
   if a review fix changed code: add tests, or raise the minimums in the branch.
5. Fill `.github/pull_request_template.md`, including whether the change is breaking.
