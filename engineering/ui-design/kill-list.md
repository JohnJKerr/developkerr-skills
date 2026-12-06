# Kill List

Read this file on every design, review and revision pass. Check every screen element and every user-facing string, including page titles, empty states, tooltips, disabled states and metadata. Remove the underlying habit as well as the flagged element.

## The motivated move

Every visual flourish must do a job: communicate state, show hierarchy or guide attention to the next useful action. If it does none of these, cut it. "It looked too plain without it" is not a reason. Neither is showing that something could be built: if a choice exists only to display the maker's skill, delete it.

The items below are common unmotivated moves. A listed pattern can stay only when there is a concrete reason tied to the task, the medium or an established brand. Look especially for clusters: one item may be a choice, several together are a template.

## Typography

- All-caps, letter-spaced eyebrows above every heading, such as “FEATURES” or “HOW IT WORKS”.
- Small monospace labels or tags used as decoration above headings and cards. Keep monospace for real code, terminal output, identifiers or serial numbers.
- Inter or Geist used everywhere without considering typographic character.
- One gradient word in a headline, or an italic serif accent word inside a sans headline.
- Oversized hero headlines followed by muted grey subheads as a default composition.
- Three-beat headings such as “Fast. Secure. Simple.”

Choose type for readability, hierarchy and the product's voice. Do not trade legibility for personality or swap in another fashionable font automatically.

## Colour and surface

- Indigo-to-violet or purple-to-blue gradients, including diagonal gradients on buttons.
- Blurred gradient orbs behind a hero.
- Glassmorphism cards with backdrop blur and white/10 borders.
- Faint grid or dot backgrounds with radial fades.
- Untouched Tailwind palettes, such as indigo-500 and slate-900.
- Dark mode with neon glows around borders and buttons.

Prefer neutrals with one deliberate accent, and flat colour over gradients unless the gradient carries meaning. Keep sufficient contrast.

## Layout

- A centred hero with a pill badge such as “✨ New: …”, followed by primary and ghost buttons.
- Three-column feature grids with rounded-square icons, titles and two-line descriptions.
- Bento grids used regardless of content relationships.
- Every section repeating eyebrow, H2, subhead and grid.
- Grids of identical bordered cards where spacing, dividers and type contrast would structure the content.
- A primary workspace given the same weight as secondary panels; make the main task large and supporting detail compact.
- Generic stats rows such as “10k+ users · 99.9% uptime · 24/7 support”.
- Logo clouds of nonexistent companies.
- Invented testimonials with initial-letter avatars.
- Three-tier pricing with the middle tier labelled “Most popular”.
- An automatic FAQ accordion followed by a four-column footer of dead links.

Include sections because they answer real questions. Pricing emphasis needs a basis in the offer; FAQs need actual questions; links need meaningful destinations. Omit unsupported content rather than filling template slots.

## Components

- The same large radius, such as rounded-2xl, on everything.
- Cards nested inside cards.
- Tabs or labels sticking out of card edges as decoration.
- Cards with coloured left-border accents.
- Pill badges scattered throughout the interface.
- Hover-lift and shadows on every card, including noninteractive ones.
- An arrow “→” appended to every button.
- Gradient or animated shimmer borders.
- shadcn/ui defaults left exactly as shipped.

Use shape and emphasis consistently with their meaning. Interaction cues, such as hover-lift or arrows, must correspond to actual behaviour.

## Icons and emoji

- Emoji in headings, navigation, buttons or bullet points.
- “✨” as shorthand for anything AI.
- Decorative Lucide icons such as Sparkles, Zap, Rocket and Shield.
- Icons mixed from several sets, or added beside labels that are already clear.

Use one consistent icon set, and only where the icon adds meaning or aids scanning.

## Status and telemetry

- Pulsing dots, glowing indicators or always-on badges for normal, permanent states, such as “LIVE”, “ACTIVE”, “VERIFIED”, “SYNCED” or “SYSTEM READY”.
- Fake system readouts, version strings or monitoring chrome that tell the user nothing they can act on.
- Animation on anything other than work genuinely in progress.

Reserve badges for exceptional or changed states, such as an error, a lost connection or a sync with items outstanding. A healthy default needs no announcement.

## Dashboards

- Automatic KPI card rows with green “+12.5%” trend arrows.
- Suspiciously smooth chart data.
- The default sidebar of icons and labels with an avatar pinned at the bottom.
- Every metric boxed in its own card.

Organise around monitoring, comparison or action needs. Explain metric context and whether a change is beneficial; a positive number is not always good.

## Motion

- Fade-up-on-scroll on every section.
- Staggered entrances on every grid item.
- Scroll parallax or ambient animation with no relation to content or state.

Use motion to clarify feedback, continuity or changes of state. Keep content readily available and respect reduced-motion preferences.

## Copy

- Hype verbs and adjectives: supercharge, seamless, unlock, unleash, elevate, empower, streamline, transform, effortless, intuitive, and “everything you need to…”.
- Slogan taglines where a literal description of what the product does would work.
- Implementation or context leakage: copy that explains the stack, build tools, hosting, data pipeline or the prompt that produced the page, such as “Built with …”, “Real services, no mocks” or “Processed locally in your browser”. Keep such a statement only when the user needs it to decide or trust something, and then say it in their terms.
- Hints or helper text that repeat the label of the control beside them.
- Disabled buttons whose label is an instruction; keep the action's name and explain the missing prerequisite nearby.
- Em dashes throughout.
- “Built for X, by Y”.
- Placeholder numbers that are conspicuously round.

Prefer plain, literal labels that name the user's task, such as “Open tasks” rather than “Your productivity hub”. Do not replace round numbers with invented precise figures to create credibility.

## The over-correction trap

Avoiding the items above can produce its own predictable look: cream backgrounds, an editorial serif paired with a coding monospace, terracotta or sage accents, decorative `//` or `§` markers and deliberately “handmade” touches. Treat that combination as another default. Derive the visual language from the product's medium, domain and users rather than from what currently reads as tasteful.

## Updating this list

Propose additions when a review or John's edits reveal a recurring smell, showing the example that supports it. Obtain his approval before updating this file; do not turn a single case into a permanent rule.
