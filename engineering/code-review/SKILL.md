---
name: code-review
description: Review pull requests, local changes or existing codebases for correctness, performance, maintainability, security and the user's engineering conventions. Present actionable inline findings and a concise summary to the user before offering to publish PR comments. Does not edit code or submit a review verdict unless requested.
---

# Code Review

Keep it simple. Review for production correctness and performance, and for code that remains understandable and maintainable as it grows. Working code and passing tests do not excuse avoidable complexity or weak design.

## Establish scope and evidence

Determine whether the subject is a PR, local changes or an existing codebase. Establish the relevant base revision or review scope and read applicable repository instructions. Inspect surrounding code, callers, tests and task requirements as needed to understand behaviour and established patterns. Ask when a material scope ambiguity cannot be resolved from the request.

For a changeset, focus findings on changes and their consequences. For a broader codebase review, prioritise important paths and state the coverage limits. Do not imply exhaustive review of code you have not examined.

Run focused checks when practical and useful to resolve uncertainty. Distinguish observed failures from findings established by reading the code. State checks not performed when that materially limits the conclusion. Do not require a failing test to report a defect supported by a clear code path and trigger.

Review and report. Do not edit the code, add dependencies or publish feedback unless requested.

## Keep the review proportionate

A review serves the change's purpose. Each finding names a concrete cost: a defect, a performance or security risk, a breach of a documented convention, or a readability problem a colleague would genuinely trip over. Each correction is _proportionate_: the smallest edit, within the change's purpose, that removes that cost.

- **Scope:** findings address code the change adds or alters and the consequences it creates. Problems the change merely sits beside go in a short follow-ups list, one line each. For a codebase review, the agreed area is the scope.
- **Size:** prefer corrections that delete, inline or rearrange code. When the only correction would substantially grow the change (a new abstraction, a refactor beyond the touched code, new infrastructure, or tests for behaviour the change did not touch), record it as a follow-up. A Must fix defect remains a finding: propose the minimal fix and list any larger remedy as a follow-up.
- **Taste:** leave settled taste alone. Where reasonable engineers could choose either way and no documented convention decides (alternative names within the domain's language, member ordering, equivalent syntax, formatting that tooling owns), stay silent. Raise one only when it materially costs comprehension. An abstraction named outside the domain's language breaches a documented convention, so it is not taste.
- **Volume:** report a repeated pattern once, listing its locations. A short review of findings that matter beats a long one.

## General review principles

### Simplicity and readability

Examine the following in context:

- Nested loops: flag any loop inside another loop. Recommend moving the inner loop into a named method, or onto the type that owns the collection. Assess input sizes and computational cost as well, and explain the concrete problem.
- Comments: flag new or changed comments. Tautologies and stale comments should be deleted. Excuses for hacky code point to an implementation to fix, not to explain. Important decisions belong in an ADR. Prefer domain names, clear control flow and small understandable operations. Arrange/Act/Assert markers, tooling directives, licence headers and public API doc comments on published libraries are exempt. For a codebase with many comments, recommend the [`remove-comments`](../remove-comments/SKILL.md) skill.
- Hasty abstractions: question interfaces, base classes, generic helpers and frameworks without a demonstrated need.
- Shallow modules: question classes, services and helpers whose interface is about as complex as what they hide. If deleting one would lose nothing, recommend merging it away; if deleting it would push complexity onto its callers, it is earning its place.
- Leaked concepts: flag callers that must know a module's special cases, ordering rules, validation or derived values. Recommend moving that knowledge into the one module that owns the concept.
- Wide interfaces: flag parameters, flags and options the module could work out itself, that every caller passes the same way, or that nobody reads. Recommend one obvious way to call it.
- Half-finished migrations: flag an interface change that leaves the old path alongside the new one for internal callers. Recommend moving every caller and deleting the old path, unless external consumers or persisted data still depend on it.
- Excessive DRY: do not force superficially similar operations together when their meaning or likely evolution differs. Small duplication can be clearer than a premature shared abstraction.
- Premature optimisation: require an actual workload, constraint or credible cost argument. Do not introduce complexity to address a hypothetical bottleneck.
- Poor readability: assess whether a colleague can follow the behaviour and decisions without reconstructing intent from incidental details.
- Long chains of conditions, heavily nested expressions and ternaries: flag every nested ternary. Prefer failing fast with guard clauses that return early, one decision each, in a small named method, alongside clearly named intermediate variables and explicit conditionals. Preserve short-circuit dependencies when splitting checks into steps.
- Expression-bodied members and arrow functions: allow `=>` only for a simple member on a single line (including single-line `??` fallbacks such as `x ?? throw …`). Flag any `=>` member that branches (a ternary or `switch` expression) or runs over several lines, and recommend a block-bodied method; a computed property containing such logic becomes a method. Inline lambdas such as LINQ selectors are exempt unless they are complex; see [TDD's .NET conventions](../tdd/SKILL.md#prefer-explicit-control-flow-and-method-bodies).
- Long procedural methods: flag methods that do several things in sequence, such as drawing or layout code. Recommend splitting them into small methods named for their intent (for example, `DrawStandingsHeader`, `DrawStanding`).
- Nested calls in production and test code, including Arrange steps and helpers: assign awaited results, constructed objects and request bodies to role-named variables before using them. Flag calls chained onto parenthesised `await` expressions and arguments constructed inside another call. Follow existing naming and separate steps in longer sequences with blank lines; see [TDD's .NET conventions](../tdd/SKILL.md#name-intermediate-values-instead-of-nesting-calls).
- Oversized changesets: identify unrelated concerns or independently reviewable slices that would make the change easier to assess and integrate.

Offer the simplest useful correction, without replacing one complexity with another.

### Correctness, performance and impact

Trace meaningful success and failure paths, including affected callers and consumers. Look for concrete production failures and performance problems. Describe the triggering conditions and consequence; distinguish demonstrated behaviour from assumptions about workload or usage.

Review domain changes for invariants, aggregate boundaries and blast radius across callers, persistence and affected behaviour. Consider compatibility and existing data when relevant. A change that works in isolation may still violate a domain rule or break another consumer.

Explicitly identify new conventions and departures from established patterns. Evaluate whether they are justified and what maintainers will need to understand. A justified departure is still worth summarising, but is not automatically a defect.

### Dependencies and security

Check each new dependency for necessity: could the existing platform or a simpler implementation satisfy the actual need? Flag any added without a stated justification covering why it is necessary, where it will be reused and why existing libraries or a small in-house implementation fall short; apply [Delivery's dependency rule](../delivery/SKILL.md#keep-dependencies-minimal). Consider its maintenance and relevant security implications. Use authoritative current evidence before asserting a specific vulnerability; do not infer safety or danger from a package name alone.

Apply the `security-review` skill on every review, covering only the checks relevant to the change. Its repository source is [../security-review/SKILL.md](../security-review/SKILL.md); installed agents may need it installed separately. Fold its findings into this one review rather than presenting a second report. Classify critical, high and medium findings as Must fix, and low hardening items as Should fix or Follow-ups.

Inspect for exposed tokens, credentials and secrets, and for relevant authentication, authorisation, data isolation and unsafe input or output handling. Do not reproduce a secret's value in findings, tool output or published comments. Identify the location and credential type without exposing the value; where exposure is confirmed, explain the need to revoke or rotate it rather than treating deletion alone as sufficient. Do not perform credential changes without authorisation.

## Preferred engineering conventions

### Back end and domain

Apply the user's DDD conventions even when the code currently works: business rules belong in Domain, aggregate roots protect invariants, and project dependencies point inward. Confirmed aggregate boundaries should not be bypassed by controller, handler or persistence code.

Flag new or renamed types and abstractions whose names use a generic technical label instead of the domain's own term; apply [DDD's naming conventions](../ddd/SKILL.md#establish-the-language-and-boundaries). Classify these as Should fix. Where external consumers, configuration or stored data already depend on the name, raise it as a question for the user rather than requesting a rename. List renames of untouched existing code as follow-ups.

For .NET nullable properties, parameters and return types, check that absence has a valid domain or contract meaning. Flag nullable additions used only to avoid updating constructors, callers or existing data; apply [DDD's non-nullable conventions](../ddd/SKILL.md#prefer-non-nullable-types), including focused larger refactors for required values.

In ASP.NET code, flag service location: `IServiceProvider`, `GetService`/`GetRequiredService`, `HttpContext.RequestServices` or static service accessors used outside composition. Recommend constructor injection; apply [DDD's dependency injection conventions](../ddd/SKILL.md#inject-dependencies-do-not-locate-them), including the narrow exception for scope-creating boundaries such as hosted services.

Consult the `ddd` and `tdd` skills when available for the full conventions. Their repository sources are [../ddd/SKILL.md](../ddd/SKILL.md) and [../tdd/SKILL.md](../tdd/SKILL.md); installed agents may need those skills installed separately. Review the code's evidence against the conventions without claiming that commit contents prove the historical red-green sequence.

Check tests for:

- Exactly one act and one assertion per test, with Arrange/Act/Assert comments where appropriate. Helpers should not conceal multiple assertions to evade the rule.
- Scenario-based suites and outcome-based names. Flag new suites added where an existing suite already covers the behaviour and its setup would have accommodated the test.
- Observable behaviour exercised through appropriate public seams, with shared setup expressed clearly through builders when useful.
- Meaningful fakes in preference to mocks. Flag tests that mock away the logic they purport to test or merely verify internal call choreography.
- Coverage of the actual behaviour and risks. A passing HTTP smoke test does not establish domain correctness, and fake-backed tests do not establish MongoDB integration correctness.

Treat maintainability and convention findings as actionable even when tests pass. Do not impose new behaviour tests on a pure refactor or configuration change already adequately covered by existing tests.

### MongoDB queries and aggregations

When reviewing MongoDB persistence code, pay particular attention to query and aggregation performance. Scrutinise every use of `$expr`: question whether ordinary query predicates could express the same condition with better index use. Treat `$expr` as a potential performance concern, and assess the actual expression, available indexes and query plan before claiming it causes a scan or cannot use an index.

Prioritise passing minimal data through aggregation pipelines: filter documents early and project away unneeded fields as early as practical, especially before costly joins, unwinds, sorts or groups. Preserve fields needed by later stages and place index-eligible filtering and sorting before projections or transformations that would prevent index use. Account for MongoDB's pipeline optimisations; use `explain` and representative data when practical to verify index use and the volume of documents processed rather than judging performance from stage order alone.

### Front end

Look for unnecessary prop drilling, unclear component responsibilities, questionable effects and other concrete React smells. Components should own their React Query data retrieval and mutations rather than pass server state and operations through chains of intermediaries.

Flag `useEffect` or `useState` introduced without the user's explicit permission. Check task context for existing authorisation rather than requiring it again; when that context is unavailable, identify the missing confirmation without asserting that permission was never given.

Review UI states and relevant Storybook coverage. The user's front-end approach uses stories rather than the strict back-end TDD requirement. Do not demand back-end testing patterns for UI work.

## Classify actionable findings

- **Must fix:** A concrete issue that would break production, cause performance problems or expose a critical, high or medium security risk. Explain the evidence, conditions and impact.
- **Should fix:** Low-severity security hardening, and other readability, design, convention, dependency, test-quality or maintainability issues with a concrete cost and a proportionate correction.
- **Follow-ups:** Out-of-scope problems and remedies too large for this change. One line each; they are not requested in this change.

Every finding is Must fix or Should fix; there is no nit tier. Do not inflate severity to force attention or manufacture findings. If a concern remains uncertain, investigate where practical or present the specific open question as such. Keep positive observations and justified new conventions separate from defects.

## Present the review

Provide inline findings tied to precise file locations where supported. Keep ranges tight and explain the issue, impact and a useful direction for correction. Otherwise use clickable file references or PR diff links appropriate to the environment. Each finding should stand on its own without requiring the user to reconstruct the review.

Accompany the inline feedback with a concise summary grouped by Must fix and Should fix, then follow-ups, plus new conventions and departures, including whether new dependencies are justified. Avoid repeating every inline paragraph in the summary. Briefly state material verification or scope limits. If no actionable issues were found, say so without claiming the code is defect-free.

For a PR, present the concrete review here first, then ask whether to post those comments to the PR. Follow-ups belong in the summary, not inline comments. If posting is already explicitly authorised, follow that authorisation without asking again. Do not submit an approval, request-changes verdict or merge without explicit instruction. For local or codebase reviews, omit the PR publication question unless a relevant PR is part of the task.
