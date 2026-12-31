---
name: ui-design
description: Design or review websites and applications with deliberate visual choices, clear hierarchy and manageable content density. Use for layout, typography, colour, component appearance and interaction hierarchy; framework and component implementation conventions belong to front-end.
---

# UI Design

Create interfaces shaped by their content, audience and tasks. Avoid the recognisable combination of unchanged defaults, perfect symmetry and decoration used to fill space. Aim for a considered interface that users can understand and act on without feeling overwhelmed.

Apply this guidance when designing new interfaces and reviewing existing ones. The kill list names unmotivated defaults to remove; a listed pattern can stay only with a concrete reason tied to the task, the medium or an established brand. Do not replace a useful convention merely to appear different, or turn these preferences into another fixed template.

## Ground the design

Establish the audience, primary task, essential content and existing brand or design system from available context. Ask about material gaps; make modest assumptions explicit when they allow useful progress. For an existing interface, inspect the relevant screens and patterns before proposing changes. Preserve useful consistency and keep redesigns within the requested scope.

Choose typography, colour, layout and component treatment for reasons specific to the product. Briefly explain consequential choices in terms of content, readability, brand or user action. Personality can come from proportion, type, imagery, language or composition; it does not require novel controls, unusual navigation or more decoration.

Treat framework and component-library styles as starting points. Use the project's implementation conventions alongside this skill when building the design; this guidance does not prescribe a stack or authorise a migration.

## Control density and hierarchy

Decide what users need to understand or do first. Give that content and action clear priority; reduce competing headings, badges, metrics and calls to action. Use meaningful grouping, whitespace and a readable type scale to make relationships apparent.

Show essential information where it is needed. Move genuinely secondary detail out of the main flow without hiding information users need to compare, decide or complete a task. Avoid making every item a card: headings, lists, tables, dividers and unboxed content often express relationships more clearly.

Match density to the task. An operational table may need many visible records; a first-use screen may need very little. Reduce visual noise before removing useful data. Generous spacing should clarify grouping, not scatter related information across an unnecessarily long page.

Let content determine section structure and length. Keep alignment and spacing coherent without forcing identical section rhythms, equal-length copy, three-item groups or perfect symmetry. Do not impose asymmetry as a replacement formula.

## Keep extra information out of the page flow

Present supplementary information, such as explanations, help text, how-it-works notes and caveats, in a tooltip or popover anchored to an info icon or the relevant control. It must overlay the page without shifting the layout.

Do not expand it inline, repeat it in always-visible helper paragraphs, or use disclosure widgets that reflow content, such as `details`/`summary` or accordions. Inline explanatory content is the exception, only when the person requesting the design explicitly asks for it.

Keep the tooltip or popover accessible: give it a keyboard-focusable trigger with an accessible name, show it on hover and focus, dismiss it with Escape, and open it on tap so it is readable on touch.

## Use credible content

Write concrete labels and copy that explain actual behaviour, benefits and decisions in the user's terms. Do not fill a layout with generic claims, or with details of how the product was built that users do not need. Never invent customers, company logos, testimonials, people, usage figures, uptime claims or other evidence. If sample content is necessary for a mockup, identify it as sample content and use plausible variation; do not pass it off as verified product data.

Represent chart data honestly. Preserve real variability, gaps and unfavourable outcomes. Choose charts, tables and metrics because they answer a user question, rather than to make a dashboard look complete.

## Check the kill list

Read [kill-list.md](kill-list.md) when choosing a direction and on every review and revision pass. Apply its central test to each element: a flourish stays only if it communicates state, shows hierarchy or guides attention to a useful action. Then review every element and every user-facing string from the user's point of view, and decide what to keep, rewrite or remove. Do not treat a clean pass against the list as proof that the design is right.

## Review and deliver

For a review, identify the specific screen or element, explain its effect on comprehension or use, and recommend a practical change. Prioritise problems with task completion, hierarchy and density before cosmetic differences. Distinguish observed issues from assumptions; do not diagnose a rendered layout solely from class names.

For a new design, deliver the requested artifact and a short explanation of the main choices. Check the relevant responsive layouts, long or missing content, interaction states and accessibility where practical. Preserve legible text, contrast, keyboard access, visible focus, meaningful labels and usable targets as styling changes. Report what was actually inspected and any material limitations.

Finish by checking that the primary task is apparent, related content reads as a group, decoration earns its space, and the result fits this product rather than a generic showcase. Avoid claiming that removing these smells alone establishes good design.
