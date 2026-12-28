---
name: ddd
description: Model and implement back-end business behaviour using domain-driven design, including aggregate roots, invariants, value objects, repositories and domain services. Confirm aggregate boundaries before coding. Includes general principles and preferred .NET/MongoDB conventions.
---

# Domain-Driven Design

Keep business rules in the domain model and express them in the language of the business. Develop the model through small changes rather than extensive upfront design. The general principles apply across stacks; the .NET/MongoDB conventions describe the preferred implementation.

## General principles

### Establish the language and boundaries

Read the relevant code, requirements, tests and existing domain terminology. Use the same business terms in conversations, code, tests and concise documentation. Resolve ambiguous terms with the user rather than inventing generic names that conceal the uncertainty. Distinct bounded contexts may give the same term different meanings; keep their models separate and translate at their boundaries where needed. Do not introduce services or projects merely to represent hypothetical contexts.

Name every abstraction you introduce or rename, including interfaces, services, repositories, handlers and documents, after the domain concept it represents. A technical suffix is fine when it qualifies a domain term: prefer `AccountRepository` over `DataRepository`. If no domain term fits, ask the user instead of inventing a technical name. Keep names that external consumers, configuration or stored data depend on unless the user agrees to change them.

Before establishing or changing aggregate boundaries, present a small domain sketch covering:

- Relevant business terms and their meanings.
- Proposed aggregate roots, owned entities and value objects.
- Invariants each root enforces.
- Cross-aggregate relationships and any coordination needed.

Wait for the user's confirmation before coding those boundaries. Reuse explicit agreement already given for the current change. If the model needs a material boundary change, update the sketch and obtain confirmation before proceeding. Keep the discussion scoped to the current feature rather than designing the entire system.

### Encapsulate business behaviour

An aggregate root owns a consistency boundary and enforces its invariants through behaviour methods. Callers ask it to perform domain actions, rather than setting properties and reconstructing its rules elsewhere. For example, prefer `account.AddUser(...)` over an application service directly modifying an account's user collection.

- Keep business rules in Domain, including when application orchestration initially lives in a controller.
- Move behaviour that mostly uses another object's data onto the object that receives the action: adding a user to an account belongs on the account. Inlining a previously extracted method or variable is a normal refactoring step when it makes the next move clearer.
- Expose only the public behaviour needed by callers. Keep supporting domain logic internal or private as appropriate; do not make internals public for tests.
- Protect child entities and mutable collections from external mutation that bypasses the root. Read access must not leak a mutable backdoor. In .NET, expose owned collections as `IReadOnlyCollection<T>` through `AsReadOnly()`; callers can cast a list returned as `IEnumerable<T>` back to `List<T>` and mutate it. If MongoDB mapping makes this awkward, check with the user rather than exposing the collection or writing obscure mapping.
- Take values fixed at creation through the constructor. Behaviour methods alongside public setters do not encapsulate a model; make each setter private once only the type itself uses it.
- Reference other aggregates by identity rather than retaining mutable object graphs across roots.
- Use entities where identity matters and immutable value objects where equality is defined by values.
- Provide a repository per aggregate root, rather than one per owned child entity. Repository operations should express domain needs without exposing database query internals.
- Prefer composition over inheritance. Extract abstractions when a demonstrated need justifies them; avoid generic repositories, base entities or service frameworks introduced speculatively.

Keep aggregates focused on the invariants they actually own. Do not make an aggregate large merely because objects are related in storage.

When an aggregate can be written concurrently, decide how a collision is caught and handled: for example, a bounded retry, an error the caller can act on, or a model that avoids the conflict. Do not let one write silently overwrite another.

### Make modules deep

Give each module a simple interface that hides substantial behaviour. A module earns its place when deleting it would push its complexity back onto its callers. If deleting it would lose nothing, merge it into its caller or owner rather than keeping a pass-through layer.

- Put each concept in the one module that owns it. Pull its special cases, ordering rules, validation and derived values inside so callers never need to know them.
- Shrink the interface until there is one obvious way to call it. Remove any parameter, flag or option that the module can work out itself, that every caller passes the same way, or that nobody reads.
- When the interface changes, move every caller to the new shape and delete the old path completely. Do not leave overloads, optional legacy parameters or compatibility shims behind for internal callers.

Discuss the change with the user before removing a path that external consumers or persisted data depend on, such as a published HTTP contract or stored document shape.

### Coordinate multiple aggregates

Use a domain service when multiple aggregates need to be updated in one unit of work. It owns the business coordination, works through domain behaviour, and preserves each root's invariants. Do not use it as a collection of rules that naturally belong on a root.

Keep storage sessions, transaction mechanics and other infrastructure outside Domain. When a use case requires several updates to succeed together, establish how the unit of work provides the required consistency and handles failure. Calling several repository saves does not by itself guarantee atomicity. Do not substitute eventual consistency for a required atomic operation without discussing the change with the user.

### Introduce events for an actual need

Introduce domain events only when a concrete side effect or cross-aggregate workflow warrants them. Express an event as an immutable fact in the domain's language. Name it for the fact its receivers care about, not an internal step of the aggregate that raised it: prefer `UserJoinedAccount` over `InvitationStatusUpdated`. Keep knowledge of subscribers and delivery infrastructure outside the aggregate.

Decide dispatch timing, persistence ordering and failure handling for the actual use case. Do not introduce an event bus, outbox or other event infrastructure speculatively, and do not assume an event automatically provides a unit of work across aggregates.

## Preferred .NET/MongoDB conventions

### Prefer non-nullable types

Prefer non-nullable properties, parameters and return types in .NET code. Justify each nullable type by explaining what absence means in the domain or contract and when it is valid. Construction or deserialisation convenience alone is insufficient justification.

When adding a required parameter or property, update constructors, callers, mappings, fixtures and affected persisted data as needed to supply a valid value, even when that requires a larger refactor. Do not make the value nullable merely to preserve existing call sites or minimise the diff. Keep the refactor focused on the new requirement and account for compatibility and existing data. Preserve genuine optionality; do not replace meaningful absence with invented defaults, sentinel values or null-forgiving operators.

### Dependency direction and ownership

Domain is the innermost project. Application depends on Domain; API, Storage/Database and External adapters look inward to Application/Domain. Domain must not depend on those outer projects.

Repository and external-service interfaces belong in Domain by default. An interface needed only by Application can live in Application. Place concrete MongoDB and external-service implementations in their respective adapters. Keep HTTP contracts and response mapping outside Domain.

Start with a simple application structure. Controllers can initially coordinate domain calls and persistence. Introduce MediatR and a CQRS application layer when refactoring warrants them, rather than scaffolding handlers and dispatch infrastructure for every new project. Moving orchestration should not move business rules out of Domain.

### Inject dependencies; do not locate them

In ASP.NET projects, supply each class's dependencies through its constructor and register them with the built-in container in the composition root (`Program.cs` or registration extension methods). Depend on the interface the class actually uses so its dependencies stay visible and fakes can be substituted in tests.

Do not use service location: no `IServiceProvider`, `GetService`/`GetRequiredService` or `HttpContext.RequestServices` calls inside controllers, handlers, domain services, repositories or adapters, and no static or ambient service accessors. Domain types must not reach for services at all; pass what a domain operation needs as an argument or through its owning service.

Resolving from the container is limited to composition: registration factory delegates, and boundaries that must create their own scope, such as a hosted service using `IServiceScopeFactory` per unit of work. There, resolve one entry-point service from the scope and let constructor injection supply everything beneath it.

### Report expected rule failures

Check for malformed or missing input at the API edge. Keep rules that depend on current state in domain behaviour, not in validation frameworks or attributes.

Use FluentResults for expected business-rule failures so the rest of the platform can identify why an operation failed. Follow the project's established result and error conventions. Do not reduce distinct business failures to an unexplained boolean or invent a large error taxonomy without need.

Map domain results to HTTP responses in the API layer. Keep HTTP status codes and controller concerns out of the domain model. Distinguish expected domain rejection from unexpected infrastructure or programming failures rather than disguising every failure as a business-rule result.

### Keep persistence outside the model

Keep MongoDB queries, mapping attributes and other persistence concerns outside Domain. Use separate class maps for persistence mapping in the storage adapter.

The following pragmatic accommodations are permitted:

- `ObjectId` identifiers in the domain model.
- Private property setters needed for MongoDB deserialisation.

These exceptions do not permit database access inside Domain or public mutation shortcuts. Keep invariants enforced through domain behaviour and keep other persistence details in the adapter.

## Develop and review the change

Apply the repository's TDD conventions to back-end behaviour: agree the public test seams before writing tests, then use strict red-green-refactor. The aggregate sketch and test seams answer different questions; they can be confirmed together when useful. Consult the `tdd` skill when available. Its repository source is [../tdd/SKILL.md](../tdd/SKILL.md); installed agents may need that skill installed separately.

Review the result against the agreed sketch: new and renamed abstractions use the domain's language, business rules remain in Domain, roots protect their invariants, modules hide their rules behind narrow interfaces with no lingering old paths, dependencies point inward, and persistence does not bypass the model. Check any concrete cross-aggregate consistency requirement through the relevant behaviour and integration coverage. Use proportionate review rather than imposing an unrelated checklist on every change.

Finish with a concise explanation of the model decisions, behaviour changed and checks actually performed. Highlight material unresolved domain questions or consistency limitations.
