---
name: EduGuard
description: Hồ sơ Khảo thí Niêm phong — Hệ thống khảo thí trực tuyến chuẩn đại học với giám sát AI 3 kênh và đo lường CTT.
colors:
  archival-paper: "oklch(97.6% 0.004 95)"
  print-sheet: "oklch(99.6% 0.002 95)"
  ledger-tint: "oklch(94.8% 0.008 248)"
  carbon-ink: "oklch(16.5% 0.014 252)"
  secondary-ink: "oklch(34% 0.018 250)"
  muted-registry: "oklch(48% 0.016 250)"
  rule-hairline: "oklch(86.5% 0.012 248)"
  rule-control: "oklch(72% 0.020 252)"
  rule-dossier: "oklch(22% 0.022 254)"
  prussian-board: "oklch(24.5% 0.068 256)"
  prussian-stamp: "oklch(34% 0.115 258)"
  prussian-hover: "oklch(27% 0.105 258)"
  prussian-soft: "oklch(94.5% 0.022 256)"
  compliant-seal: "oklch(44% 0.115 156)"
  compliant-soft: "oklch(95.5% 0.020 156)"
  caution-ochre: "oklch(54% 0.130 70)"
  caution-soft: "oklch(96.5% 0.024 70)"
  violation-crimson: "oklch(48% 0.190 24)"
  violation-soft: "oklch(96% 0.024 24)"
typography:
  display:
    fontFamily: "'Noto Serif', 'Times New Roman', serif"
    fontSize: "2.625rem"
    fontWeight: 700
    lineHeight: 1.08
    letterSpacing: "-0.02em"
  section:
    fontFamily: "'Noto Serif', 'Times New Roman', serif"
    fontSize: "1.875rem"
    fontWeight: 700
    lineHeight: 1.15
    letterSpacing: "-0.02em"
  title:
    fontFamily: "'Be Vietnam Pro', ui-sans-serif, system-ui, sans-serif"
    fontSize: "1.125rem"
    fontWeight: 600
    lineHeight: 1.3
    letterSpacing: "-0.015em"
  body:
    fontFamily: "'Be Vietnam Pro', ui-sans-serif, system-ui, sans-serif"
    fontSize: "0.9375rem"
    fontWeight: 400
    lineHeight: 1.55
  figure:
    fontFamily: "'JetBrains Mono', ui-monospace, monospace"
    fontSize: "0.875rem"
    fontWeight: 600
    lineHeight: 1.3
rounded:
  dossier: "2px"
  control: "4px"
  card: "4px"
  pill: "9999px"
spacing:
  xs: "8px"
  sm: "12px"
  md: "16px"
  lg: "24px"
  xl: "40px"
  2xl: "64px"
components:
  button-primary:
    backgroundColor: "{colors.prussian-stamp}"
    textColor: "{colors.print-sheet}"
    rounded: "{rounded.control}"
    padding: "10px 20px"
  button-primary-hover:
    backgroundColor: "{colors.prussian-hover}"
  button-secondary:
    backgroundColor: "{colors.print-sheet}"
    textColor: "{colors.carbon-ink}"
    rounded: "{rounded.control}"
    padding: "10px 20px"
  dossier-sheet:
    backgroundColor: "{colors.print-sheet}"
    textColor: "{colors.carbon-ink}"
    rounded: "{rounded.dossier}"
    padding: "24px"
  masthead-nav:
    backgroundColor: "{colors.prussian-board}"
    textColor: "{colors.print-sheet}"
    height: "64px"
---

## Overview

**Creative North Star: "Hồ sơ Khảo thí Niêm phong"**

EduGuard adopts the visual authority of a Vietnamese university examination office (*Phòng Khảo thí & Đảm bảo chất lượng*). Rather than imitating dark cyber-security SaaS dashboards or generic pastel EdTech cards, every surface reads like a printed institutional exam dossier: bleached archival bond paper, dense carbon typography, official Prussian Indigo university-seal ink for structural authority, and red-pencil grading crimson reserved exclusively for confirmed proctoring violations.

**Key Characteristics:**
- Bleached archival bond paper (`--color-paper`) paired with crisp 1px and 2px ruled structural borders rather than soft drop-shadow cards.
- Deep Institutional Prussian Indigo (`--color-board`) anchors top mastheads, dark inspection stages, and sidebar shells, uniting marketing and app screens in one continuous world.
- Native Vietnamese serif editorial display (`Noto Serif`) establishes academic permanence, while `Be Vietnam Pro` delivers crisp operational legibility and `JetBrains Mono` aligns room PINs, timers, MSSV codes, and CTT figures.
- Signature tactile detail: tilted double-bordered rubber-stamp seals (`.registry-stamp`) marking live session compliance (`ĐẠT QUY CHẾ` in archival green) versus disciplinary escalation (`LẬP BIÊN BẢN` in red-pencil crimson).

## Colors

**The Seal-and-Ink Rule.** Neutral bleached bond paper and carbon print carry 90% of the viewport; Prussian Indigo owns the institutional masthead, sidebar shell, and primary action controls; crimson red is strictly forbidden for decoration and appears only on violation counters, destructive actions, and disciplinary stamps.

- **Paper Surfaces:** `archival-paper` (`--color-paper`), `print-sheet` (`--color-paper-card`), `ledger-tint` (`--color-paper-2`).
- **Ink Hierarchy:** `carbon-ink` (`--color-ink`, WCAG AAA > 14:1), `secondary-ink` (`--color-ink-2`), `muted-registry` (`--color-muted`).
- **Brand & Institutional Authority:** `prussian-board` (`--color-board`) for full-bleed header/sidebar/dark bands; `prussian-stamp` (`--color-accent`) for primary controls, links, and focus outlines.
- **Proctoring Stamps:** `compliant-seal` (`--color-ok`), `caution-ochre` (`--color-warn`), `violation-crimson` (`--color-bad`).

## Typography

**The Vietnamese Clarity Rule.** Every typeface ships full native Vietnamese diacritic coverage at every used weight — never mix non-Vietnamese display fonts that cause broken tone marks.

- **Display & Section Headings (`Noto Serif` 600–700):** Editorial titles on Landing and major section statements (`--font-display`, `-0.02em` tracking, `text-wrap: balance`).
- **Operational UI & Body (`Be Vietnam Pro` 400–700):** Navigation, table headers, forms, exam questions, and dashboard labels (`--font-body`, `15px` base, `1.55` line-height).
- **Data, Codes & Timers (`JetBrains Mono` 400–600):** Applied exclusively via `.num` (`font-variant-numeric: tabular-nums`) to room PINs, countdown timers, MSSV identifiers, percentages, and CTT P/D metrics — never as decoration on plain text labels.

## Layout

- **Max container:** `1360px` centered (`--container`) with responsive gutters (`32px` desktop, `24px` tablet, `16px` mobile).
- **Horizontal overflow:** `overflow-x: clip` on `html` and `body`.
- **Persuade pages (`Landing.vue`):** Double-ruled cover header pairing display headline + primary actions with an institutional specification `<dl>`, followed immediately above the fold by the live interactive Exam Dossier sheet, a 3-column ruled monograph breakdown, and one full-bleed Prussian Indigo countdown band.
- **Operate screens (`TeacherDashboard.vue`, `StudentDashboard.vue`):** Horizontal analytics strip above a 100%-width ruled data table so exam lists never leave unbalanced empty columns.

## Elevation & Depth

**The Print-Rule Hierarchy Rule.** Structure comes from crisp `1px` hairlines (`--color-rule`) and `2px` heavy dossier borders (`--color-rule-heavy`), not layered drop shadows or translucent glass blur. Shadows are limited to a subtle `1px–2px` contact edge (`--shadow-card`, `--cast-stock`).

## Shapes

- Sharp document corners (`2px`–`4px`: `rounded-sm` / `--radius-card: 4px`) across dossier sheets, buttons, tables, and inputs.
- Full-circle pills are reserved solely for status indicator dots or avatar badges, never primary CTA buttons.

## Components

- **Primary Action Button (`.dossier-btn-primary` / `.dossier-btn-primary`):** Solid `prussian-stamp` fill, `print-sheet` text, `4px` radius, `1px` crisp border, shifts to `prussian-hover` on hover and translates `1px` down on `:active`.
- **Secondary Action Button (`.dossier-btn-secondary` / `.dossier-btn-secondary`):** `print-sheet` fill, `1px` `rule-control` border, darkens border to `carbon-ink` on hover.
- **Exam Dossier Sheet (`.dossier-sheet`):** `print-sheet` surface with `2px` `rule-dossier` outer border on featured inspection panels, internal `1px` hairline grid dividers (zero nested rounded cards).
- **Registry Rubber Stamp (`.registry-stamp`):** Double-bordered `2px` badge rotated `-3deg` in `compliant-seal` or `violation-crimson`.
- **Print-Ruled Switcher:** Adjacent segmented buttons sharing a single `1px` `rule-dossier` outer frame, active stop filled in `prussian-board` / semantic stamp color.

## Do's and Don'ts

### Do:
- **Do** use CSS custom properties from [tokens.css](file:///c:/DATN%20-%202027/frontend/src/tokens.css) for every surface, border, and ink value.
- **Do** wrap reset rules inside `@layer base` in [base.css](file:///c:/DATN%20-%202027/frontend/src/base.css) so Tailwind v4 utility classes always win.
- **Do** use tables and ruled multi-column dividers for exam lists and evidence breakdowns rather than nested cards.
- **Do** reserve `.num` (`JetBrains Mono`, `tabular-nums`) for real codes, countdowns, scores, and CTT indices.
- **Do** verify rendered Vietnamese double-diacritics (`ế`, `ắ`, `ằ`, `ầ`, `ữ`) at desktop (`1440px`) and mobile (`390px`) breakpoints.

### Don't:
- **Don't** add kickers/eyebrows, uppercase tracked micro-labels, or decorative section numbers (`01 / 02 / 03`) above headings.
- **Don't** use purple-to-blue gradients, blurred background orbs (`blur-3xl`), glassmorphism (`backdrop-blur`), or spinning neon borders.
- **Don't** place a card inside a card or use one-sided colored accent stripes (`border-l-4`) on rounded boxes.
- **Don't** invent fake university partner logos, student counts, or customer testimonials.
- **Don't** use emojis as UI icons; draw consistent stroke SVGs with `aria-hidden="true"`.
