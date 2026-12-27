# DevelopKerr Skills

A fresh collection of portable skills for agents, authored in this repository. Earlier Launch AI notes in Notion can inform new skills; each skill's requirements are established independently.

## Skills

| Skill | Category | Purpose | Example |
| --- | --- | --- | --- |
| [add-skill](misc/add-skill/SKILL.md) | Misc | Establish intent through probing questions, gather requirements, confirm a brief, and author a new skill with a README entry. | "Use add-skill to create a skill for reviewing API designs." |
| [tdd](engineering/tdd/SKILL.md) | Engineering | Agree test seams, then develop back-end behaviours with strict red-green-refactor, scenario-based tests, and preferred .NET/xUnit conventions. | "Use tdd to add account licence checks before adding a user." |
| [ddd](engineering/ddd/SKILL.md) | Engineering | Confirm aggregate boundaries and model business behaviour with protected invariants, inward dependencies, and preferred .NET/MongoDB conventions. | "Use ddd to model account licences and user allocation." |
| [pull-request](engineering/pull-request/SKILL.md) | Engineering | Write succinct PR descriptions, led by an Illustrate sketch, explaining decisions, pattern departures, new abstractions, blast radius, agreed criteria and validation. | "Use pull-request to create a PR for the completed account licence changes." |
| [illustrate](engineering/illustrate/SKILL.md) | Engineering | Sketch Miro-style ASCII diagrams of a changeset, a plan or the whole project, showing data flow, change markers and short attached notes instead of long text. | "/illustrate the changes" or "/illustrate the plan" |
| [code-review](engineering/code-review/SKILL.md) | Engineering | Review PRs, local changes or codebases for simplicity, correctness, performance, maintainability, security and engineering conventions; present findings before publishing. | "Use code-review to review these changes and highlight new conventions." |
| [security-review](engineering/security-review/SKILL.md) | Engineering | Review a PR, commit or codebase for ways someone hostile could misuse it, even when it works as asked; report severity, abuse path, mitigations and the smallest fix. Applied in every code-review. | "Use security-review to check how this invite endpoint could be abused." |
| [add-endpoints](engineering/add-endpoints/SKILL.md) | Engineering | Add ASP.NET endpoints through staged TDD: a success-status smoke test, separate domain/storage prerequisites, controller hand-off and mapping, and handler orchestration. | "Use add-endpoints to add an endpoint for allocating an account licence." |
| [pair-programming](engineering/pair-programming/SKILL.md) | Engineering | Let the agent drive while you steer, using interactive implementation slices, concise reasoning, alternatives and senior engineering judgement. | "Use pair-programming to work through this licence allocation problem with me." |
| [hand-off](engineering/hand-off/SKILL.md) | Engineering | Prepare a destination-specific inline hand-off, including endpoint contracts and known errors for front-end consumers, for you to send. | "Use hand-off to prepare the completed licence endpoint details for the front-end agent." |
| [bug-fixing](engineering/bug-fixing/SKILL.md) | Engineering | Form a hypothesis, reproduce the issue in a behaviour test or Storybook story, then fix and verify it; discuss failed reproduction before proceeding. | "Use bug-fixing to investigate why licence allocation fails for this account." |
| [front-end](engineering/front-end/SKILL.md) | Engineering | Build self-contained React or Astro components with data access close to the consumer, minimal prop drilling and Storybook stories alongside implementation. | "Use front-end to build the account licence screen and its relevant stories." |
| [ui-design](engineering/ui-design/SKILL.md) | Engineering | Design and review websites and applications with clear hierarchy, manageable density and deliberate visual choices; check every element against a kill list of unmotivated UI smells. | "Use ui-design to review this dashboard for visual noise and improve its hierarchy." |
| [document](writing/document/SKILL.md) | Writing | Create succinct, persistent concept documentation in the project's `/docs` folder that users and agents can understand without reading code. | "Use document to explain account licensing in /docs, with a diagram if useful." |
| [feature-map](writing/feature-map/SKILL.md) | Writing | Map proposed or existing features in `/docs`, explaining whole-feature user-facing behaviour and scope without implementation details or delivery planning. | "Use feature-map to document the existing account licensing feature." |
| [explain](writing/explain/SKILL.md) | Writing | Explain a concept, the agent's approach, or how something is implemented in the project, inline with succinct reasoning, tradeoffs, examples or diagrams, and code excerpts when recalling an implementation. | "Use explain to remind me how we're handling user licensing in this project." |
| [writing-in-my-voice](writing/writing-in-my-voice/SKILL.md) | Writing | Draft blogs and X Articles in John Kerr's voice; obtain approval for changes to meaning, argument or tone, and review short X wording unless he asks for an example. | "Use writing-in-my-voice to agree an outline and draft a blog from these notes." |
| [copywriting](writing/copywriting/SKILL.md) | Writing | Draft or revise marketing copy using customer language, concrete claims, credible proof and a review in the intended layout. | "Use copywriting to sharpen this sales page and show where the headline needs proof." |
| [self-host](engineering/self-host/SKILL.md) | Engineering | Prepare repository files for Coolify with Docker packaging, external-service configuration, secret-leakage checks and concise setup notes; no deployment. | "Use self-host to prepare this API for Coolify with MongoDB hosted separately." |
| [remove-comments](engineering/remove-comments/SKILL.md) | Engineering | Categorise comments as Tautology, Excuse, Stale or Decision Record. After approval, delete them, file issues for hacks and move decisions into ADRs. Add a ratcheted no-comments lint rule and estimate lines shed. | "Use remove-comments on src/billing and estimate how many lines we'll shed." |
| [delivery](engineering/delivery/SKILL.md) | Engineering | Deliver small, tested, shippable changesets; separate prerequisite concerns and hand back for agreement when scope expands. | "Use delivery to break this feature into shippable slices and stop after the first." |
| [where-were-we](engineering/where-were-we/SKILL.md) | Engineering | Recap a thread on return: state verified against the repo and PR, decisions made, decisions awaiting you (blockers first) and remaining steps; then wait. | "Use where-were-we to catch me up on this licence allocation thread." |

## Roadmap

These skills are planned; their requirements and briefs will be established before authoring.

### Misc

- **Revise Skill** (`revise-skill`): Improve an existing skill after experience using it. First capture what is wrong with the current skill, then follow a process similar to `add-skill`: probe the required changes, confirm a revised brief, and update the skill and its documentation. Use acceptance criteria and validation where meaningful.

### Engineering

- Refactor — discovery in progress.
- New Project
- Start Task

### Writing

- Editor

## Adding a skill

Use `add-skill` to work through the idea in small themed question batches. It challenges assumptions and resolves material gaps before presenting a brief for confirmation. Once confirmed, it authors the skill under `<category>/<skill-name>/SKILL.md` and updates this catalogue.

Acceptance criteria and validation are used where they provide a meaningful check. Qualitative skills can be reviewed against their intent without artificial tests. Completion means a fully authored skill in the repository; installation is a separate, explicit request.

## Using skills

Connect to the MCP server to get every skill at once, or install individual skills manually.

### Connect over MCP

The server in `src/Api` exposes every skill in this repository through the [MCP Skills extension](https://modelcontextprotocol.io/extensions/skills/overview). It is live at `https://mcp.developkerr.com/mcp`, with no sign-in. Add it to Claude Code (v2.1.331 or later) with:

```shell
claude mcp add --transport http developkerr https://mcp.developkerr.com/mcp
```

Skills then appear as `developkerr:<skill>`, for example `/developkerr:tdd`. Clients without MCP skills support, including `claude -p` and the Claude Agent SDK, can use the server's tools instead:

| Tool | Purpose |
| --- | --- |
| `list_skills` | List every skill with its category, description and file fingerprints (SHA-256). |
| `get_skill` | Get a skill's instructions and supporting files by name. |
| `check_for_updates` | Compare the skills you have with the current ones and list those missing, changed or unrecognised. |

To check for updates, an agent sends the fingerprints it saved from `list_skills` or `get_skill`. Without saved ones, or to detect local edits, it can calculate them with `sha256sum` on each skill file. Where skills are installed in more than one place, it checks each copy separately, following symlinks.

To run the server locally with the .NET 10 SDK, then connect to `http://localhost:5000/mcp`:

```shell
dotnet run --project src/Api --urls http://localhost:5000
```

Skills are packaged when the server is built, so rebuild and restart it after editing one. Any `<category>/<skill>/SKILL.md` is picked up automatically.

See [hosting](docs/hosting.md) for how the server is built and deployed.

### Install manually

Each skill has a `SKILL.md` entrypoint with its name, description, and instructions. Supporting resources are included only where useful. Use the installation and invocation mechanism supported by your agent.

For Codex, link each individual skill directory into `$CODEX_HOME/skills/`, or `~/.codex/skills/` when `CODEX_HOME` is unset. Name each link after the skill, without the category directory. Link individual skills rather than replacing the whole skills directory, which may contain other installations.

For example, in PowerShell on Windows (with symbolic-link creation enabled):

```powershell
New-Item -ItemType SymbolicLink -Path "$env:USERPROFILE\.codex\skills\tdd" -Target "C:\Code\projects\developkerr-skills\engineering\tdd"
```

Use the actual checkout and Codex skills paths on your machine, and inspect an existing destination before replacing it. Repository edits are reflected through these links; the checkout must remain available at the linked location. A copied installation is also possible, but must be refreshed explicitly after repository changes. Invoke skills by name, for example `$add-skill` or `$tdd`, once available.
