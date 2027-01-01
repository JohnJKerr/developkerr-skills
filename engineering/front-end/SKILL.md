---
name: front-end
description: Build React applications or Astro sites with self-contained components, data access close to the consumer, minimal prop drilling and Storybook stories alongside implementation. Includes preferred TypeScript/Tailwind stacks and requires user permission before introducing useState or useEffect.
---

# Front-End

Build simple, readable components that the user can inspect and test through Storybook. Apply the same component-design principles to React applications and Astro sites, adapting the implementation to the project's runtime and conventions.

## General principles

### Keep components self-contained

Keep responsibility and the data needed to fulfil it close together. Feature components should own their data retrieval and mutations rather than require a chain of ancestors and intermediaries to supply server state or operations.

Keep props minimal. Pass reusable components only the values and callbacks they use. Avoid threading data or handlers through components that only forward them. Do not introduce a global store or context hierarchy solely to eliminate props.

Keep components and control flow readable. Prefer named intermediate variables and clear conditionals or guard clauses over long chains of conditions, heavily nested expressions and ternaries. For functions or callbacks with multiple steps or decisions, prefer a block body with explicit statements or extract a named function rather than a complex expression-bodied arrow function. Simple single-expression functions can remain concise. Write self-documenting code that does not need comments: express intent through clear component, variable and function names and straightforward structure rather than explaining unclear code with comments. Record a non-obvious decision or external constraint in an ADR rather than a comment; see [`remove-comments`](../remove-comments/SKILL.md). Avoid hasty abstractions, excessive DRY and unnecessary dependencies. Follow existing project patterns unless a change is justified and discussed.

### Use state deliberately

Minimise `useState` and `useEffect`. Reserve local state for information that must persist across renders and has no existing owner. Reserve effects for synchronising with external systems. Handle user actions in event handlers.

Prefer ordinary or derived variables when persistent reactive state is unnecessary. Derive values from existing inputs or query results rather than copying them into local state and synchronising them.

Prefer the project's form state for field values, validation and submission status. Derive conditional fields and button availability from that state. Keep unrelated UI state outside the form.

Obtain explicit user permission before introducing `useState` or `useEffect`. The check before `useState` exists to ensure form state has been considered and any departure from that preference is justified. Explain the concrete need and relevant alternatives. Reuse permission already given for the relevant work rather than asking again.

An ordinary variable does not substitute for state that must survive renders or update the UI. If an interaction needs that state, discuss the requirement with the user. Do not bypass the permission requirement through a wrapper hook or substitute another mutable mechanism solely to avoid asking.

### Add stories alongside implementation

Develop Storybook stories alongside the components so the user can inspect and test them as the work progresses. Include a success state and the specific scenarios the component needs, such as loading, empty, error or a particular interaction. Choose useful stories rather than mechanically creating every possible state for every component.

Use the project's established story and data-fixture conventions. Keep states representative of the component's real inputs and data access. Render the relevant stories and exercise important interactions where practical; merely creating a story file does not establish that the UI works.

Verify relevant layout and interactions, including responsive or accessibility behaviour where affected by the change. Scale checks to the component and disclose material limitations. Do not impose strict back-end TDD on UI work. For a front-end bug, first reproduce it in a story, then verify the correction against that story.

### Honour the back-end contract

Read the actual endpoint contracts or verified hand-off before integrating. Handle the relevant request and response shapes, authentication requirements and known error statuses. Ask about material gaps rather than inventing contract details.

Keep business rules in the back end. The UI can present available actions, validate input for usability and explain failures, but must not become the sole enforcer of domain invariants or authorisation.

## Preferred stack conventions

Prefer TypeScript over JavaScript for new front-end code. Use `.tsx` for React components with JSX and `.ts` for code without JSX. Follow existing project conventions in JavaScript-only projects.

### React applications

Prefer React, TypeScript, Tailwind and DaisyUI. Use React Query for server data retrieval and mutations, owned by the components that need them. Avoid duplicating query results in local state or fetching through effects when query mechanisms already express the requirement.

A component with a data dependency can call the project's React Query hook directly. For example, pass a listing ID to a details panel and let it query the listing. Consumers of the same data can share a query key and cache without passing query results through ancestors.

Follow the project's existing query-key, mutation and cache-update conventions. Account for the relevant UI changes after a mutation using the query mechanisms appropriate to that project. Do not add a parallel state or data-fetching framework without a demonstrated need and discussion.

Use DaisyUI components and Tailwind styling consistently with the existing UI. Preserve established visual patterns while keeping component responsibilities clear. Put supplementary information in tooltips or popovers rather than inline; see [`ui-design`](../ui-design/SKILL.md#keep-extra-information-out-of-the-page-flow).

Use the existing UI library's component first. Where it falls short, build a small self-contained component in the project rather than pull in a library. For example, if DaisyUI's tooltip does not meet the need, write a `Tooltip` component instead of adding `@floating-ui/react`. See [Delivery's dependency rule](../delivery/SKILL.md#keep-dependencies-minimal).

#### Conditional rendering

Render optional JSX with a named boolean and `&&`. Avoid ternaries that return `null`.

```tsx
const hasListings = listings.length > 0;
return <>{hasListings && <ListingTable listings={listings} />}</>;
```

Make the left side a boolean. `{count && <Badge />}` renders `0` when the count is zero. Use `{count > 0 && <Badge />}` or name the condition.

For two or more alternatives, prefer separate named conditions such as `{isLoading && <Spinner />}` and `{hasError && <ErrorMessage />}`, early returns or an extracted component. If conditions can overlap and only one view should appear, use early returns to make precedence clear.

Never nest ternaries in JSX. A short ternary for an attribute or text value, such as `className` or a label, is fine.

### Static Astro sites

Prefer Astro, TypeScript and Tailwind. Apply the same self-contained component and Storybook approach, with data access close to the component that needs it. Respect the distinction between static/build-time work and browser interaction.

Do not introduce client-side React or React Query solely to fetch static content. Where the project uses interactive React components, apply the React data and state conventions within those components. Discuss a runtime or component-framework change when the desired behaviour requires one, rather than silently expanding a static site into an application.

### Existing projects

Use the project's established stack and supported integrations. These preferences do not authorise an incidental framework migration or installation of a new dependency. Identify a material mismatch with the desired approach and agree the necessary change with the user.

## Finish

Keep changes small and reviewable. Briefly explain what changed, which stories were added, what was checked and any unresolved contract or UI questions. Identify sketches or unverified behaviour clearly so the user knows what is ready to test.
