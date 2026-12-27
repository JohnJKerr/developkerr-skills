---
name: security-review
description: Review a pull request, commit or codebase for security issues by asking how someone hostile could misuse it, including when the code does exactly what the ticket asked. Use on its own or as part of every Code Review. Reports findings with severity, abuse path, mitigations and a proportionate fix. Does not edit code, rotate credentials or post comments unless asked.
---

# Security Review

Ask how someone hostile could misuse this, even when the code does exactly what the ticket asked. Look for the issues other reviewers miss because they only check that the feature works.

Review and report. Do not edit code, rotate credentials or post comments unless asked. Infrastructure monitoring, CVE news triage, backups and incident response are out of scope.

## Establish what is exposed

Determine whether the subject is a PR, a commit or a codebase, and read the applicable repository instructions. For a PR, review its current head and read earlier review comments, so that fixed issues are not raised again. When a fix landed on one path, check sibling paths for the same flaw.

For each entry point the change adds or alters, establish:

- **Who can call it:** anonymous visitors, any signed-in user, another tenant, an agent, or a workflow triggered by an outsider.
- **What they control:** every field, header, identifier, file and quantity, plus how often they can send it.
- **What it costs:** storage, compute, money or reputation for the system, and harm or nuisance to other people.

For a codebase, start with the most exposed entry points and state what you did not cover.

## Think like the attacker

- Assume callers hit the API directly, ignore client-side checks, and rotate IP addresses or identities.
- Check the default configuration, not just the strictest one. A protection that is off until someone sets an option does not protect a default deployment.
- Trace each finding from what the attacker sends to a concrete consequence. If you cannot trace it, investigate further or present it as an open question.
- State what already mitigates the finding, so that its severity reflects real exposure.
- Skip an accepted exception only when it is written down in the repository or given in the task. Do not assume that a risk was accepted because it looks deliberate.
- Do not infer a leak from a filename alone. Check that the file actually holds a secret, without printing its value.

## Apply the relevant checks

Cover only the checks relevant to the change. Do not report on the ones that do not apply.

### Abuse of legitimate features

Ask whether a working feature can be turned against third parties. Look closely at emails, webhooks and notifications sent to unverified recipients, especially when they carry text the sender wrote and have no per-recipient limit or opt-out. For example, an "invite a colleague" form with a personal message lets anyone send abuse or phishing from your domain.

### Unbounded growth and cost

- Arrays or maps that gain an entry per request, especially on a MongoDB document with its 16 MB limit. For example, storing every visitor's reaction on the post document lets one script fill it until writes to that post fail.
- Expensive anonymous reads with no cache or rate limit.
- Caller-supplied values written to the database without a limit on their size, number or distinct values.

### Rate limits that miss the real risk

- Check what the limit is keyed on. A per-client limit does not protect a single recipient or document from many clients.
- Check that a breach has a consequence. A limit that only logs a warning stops nothing.
- Check that the limit runs before the costly work, not after it.

### Validation that only looks finite

A format check can still allow an effectively unlimited set of values. For example, "must be an emoji" accepts arbitrary joined emoji combinations, so a map keyed by emoji has no real bound; an allowlist does. Flag placeholders for future features that already accept arbitrary input.

### Trusted identity and origin

Flag a host, tenant, user or role taken from the request and trusted without verification. For example, building a password-reset link from the `Host` header can send the token to an attacker's domain. Check that development exceptions, such as allowing `localhost`, are off in production.

### Authorisation and isolation

- Scope lookups by tenant or owner in the query itself, rather than loading the record and checking it afterwards.
- Return the same response for missing and forbidden resources, so that callers cannot discover which ones exist.
- Check anonymous endpoints and MCP tools as carefully as the signed-in API.

### Injection and output handling

Follow untrusted input into queries, regular expressions, shell commands, `sed` expressions, HTML, emails, chat messages, redirects and outbound URLs. Treat data from upstream services as untrusted too. For example, a display name fetched from another service can carry markup into an email, and a caller-supplied callback URL can reach internal services.

### Secrets and local configuration

Look for credentials in code, images, logs and command-line arguments, where other processes can read them. Check for local agent settings, such as `.claude/settings.local.json`, that are committed or not ignored.

Never reproduce a secret's value in findings, tool output or comments. Give its location and credential type. Where exposure is confirmed, explain that it needs revoking or rotating, because deleting it does not undo the exposure.

### CI workflows

- Grant the minimal `permissions` and pin actions to a full commit SHA.
- Do not interpolate untrusted values, such as a PR title or branch name, into `run:`. Pass them through `env` and quote them.
- Use a random delimiter for multiline `$GITHUB_OUTPUT` values, so that the content cannot close the block and set other outputs.
- Take care with `pull_request_target` and comment-triggered workflows. Check who can trigger them, and whether they run an outsider's code with secrets or write access.

### Containers and hosting

Check that base images are supported and still get security fixes, and that containers run as a non-root user. Flag `privileged`, host mounts, unauthenticated Docker sockets and secrets baked into images.

### Dependencies

For changed packages and runtimes, check authoritative advisories, including those for transitive dependencies. Do not assert a vulnerability from memory or a package name. When a change patches a vulnerability, note whether sibling projects on the same stack are likely to need it too.

### Agent configuration

Flag new hooks, MCP servers and broad tool permissions in agent configuration files, because they can run on the machine of anyone who opens the repository. Look for untrusted content that can steer an agent with write access. For example, an agent that triages public issues and can push code will read instructions written by strangers.

## Rate the severity

Rate real exposure after existing mitigations, not the worst case in theory:

- **Critical:** an outsider can readily take control, or read or destroy other people's data or live credentials.
- **High:** serious harm to users, data, cost or availability, with a realistic path and few conditions.
- **Medium:** real harm that needs particular conditions or access, or is limited in reach.
- **Low:** hardening. Little harm on its own, or existing mitigations already contain it.

## Report the findings

List findings from most to least severe. For each, give:

- **Severity:** critical, high, medium or low.
- **Location:** the file and line, or the configuration setting.
- **Abuse:** who does what, step by step where that helps.
- **Impact:** the consequence, and who bears it.
- **Existing mitigations:** what already limits it, or "none found".
- **Fix:** the smallest proportionate change that closes the path.

Report a repeated flaw once and list its locations. Leave out generic best-practice advice: every finding needs an abuse path in this code. If there are no findings, say so without claiming that the code is secure. State any material limits, such as advisories or configuration you could not check.

When this review is part of a Code Review, hand the findings to that review instead of presenting a separate report. [Code Review](../code-review/SKILL.md) covers how they are classified.
