---
name: "Deal Pipeline — Enterprise Real Estate CRM"
description: "A crisp, light-first enterprise CRM design system inspired by Linear and Attio, built for high-density real estate acquisition workflows."
---

## Overview

Deal Pipeline is an operational real estate acquisition CRM designed for acquisition agents and portfolio managers. The interface prioritizes scan speed, data density, and immediate clarity over decorative flourish. Inspired by Linear and Attio, it pairs a pure white working canvas with pale slate structural chrome, 1px hairline borders, restrained cobalt-blue signal accents, and tight typographic hierarchy. Every surface, badge, and control exists to surface deal momentum, overdue risks, and next actions without visual clutter.

## Colors

The palette is anchored in a high-contrast light-mode utility system: pure white working surfaces, cool slate structural rails, deep navy-slate ink, and a single restrained cobalt accent reserved for primary actions and active navigation states. Functional status colors (red for overdue/act now, amber for watch/slipping, green for on-track/healthy) are strictly semantic and never used decoratively.

- **Primary:** Deep Cobalt (`#0037B0`) used for primary CTAs, active navigation indicators, and focused stage transitions.
- **Surfaces:** Pure White (`#FFFFFF`) for active tables, drawers, and cards over a cool slate canvas (`#F8FAFC`) and subtle container steps (`#F1F5F9`).
- **Semantic Status:** Distinct, accessible foreground/container pairs for `error` (Overdue / Act Now), `warning` (Watch / Slipping), and `success` (On Track / Under Contract).

```yaml
colors:
  success: "#15803D"
  on-success: "#FFFFFF"
  success-container: "#DCFCE7"
  on-success-container: "#14532D"
  warning: "#9A5B00"
  on-warning: "#FFFFFF"
  warning-container: "#FEF3C7"
  on-warning-container: "#78350F"
  light:
    primary: "#0037B0"
    on-primary: "#FFFFFF"
    primary-container: "#EFF4FF"
    on-primary-container: "#002682"
    secondary: "#475569"
    on-secondary: "#FFFFFF"
    secondary-container: "#E2E8F0"
    on-secondary-container: "#1E293B"
    tertiary: "#7F2500"
    on-tertiary: "#FFFFFF"
    tertiary-container: "#FFEDE8"
    on-tertiary-container: "#5C1900"
    error: "#BA1A1A"
    on-error: "#FFFFFF"
    error-container: "#FFEDEA"
    on-error-container: "#93000A"
    background: "#F8FAFC"
    on-background: "#0F172A"
    surface: "#F8FAFC"
    surface-dim: "#E2E8F0"
    surface-bright: "#FFFFFF"
    surface-container-lowest: "#FFFFFF"
    surface-container-low: "#F1F5F9"
    surface-container: "#E2E8F0"
    surface-container-high: "#CBD5E1"
    surface-container-highest: "#94A3B8"
    on-surface: "#0F172A"
    surface-variant: "#F1F5F9"
    on-surface-variant: "#475569"
    outline: "#64748B"
    outline-variant: "#E2E8F0"
    inverse-surface: "#0F172A"
    inverse-on-surface: "#F8FAFC"
    inverse-primary: "#B7C4FF"
  dark:
    primary: "#B7C4FF"
    on-primary: "#002682"
    primary-container: "#1D4ED8"
    on-primary-container: "#EFF4FF"
    secondary: "#94A3B8"
    on-secondary: "#0F172A"
    secondary-container: "#1E293B"
    on-secondary-container: "#E2E8F0"
    tertiary: "#FFB59C"
    on-tertiary: "#5C1900"
    tertiary-container: "#A73400"
    on-tertiary-container: "#FFEDE8"
    error: "#FFB4AB"
    on-error: "#690005"
    error-container: "#93000A"
    on-error-container: "#FFDAD6"
    background: "#0B1120"
    on-background: "#F1F5F9"
    surface: "#0B1120"
    surface-dim: "#0B1120"
    surface-bright: "#1E293B"
    surface-container-lowest: "#070B14"
    surface-container-low: "#111827"
    surface-container: "#1E293B"
    surface-container-high: "#334155"
    surface-container-highest: "#475569"
    on-surface: "#F1F5F9"
    surface-variant: "#1E293B"
    on-surface-variant: "#94A3B8"
    outline: "#64748B"
    outline-variant: "#334155"
    inverse-surface: "#F1F5F9"
    inverse-on-surface: "#0F172A"
    inverse-primary: "#1D4ED8"
```

## Typography

A disciplined three-font system balances clarity and operational density: **Wix Madefor Display** for crisp page and section headings, **Instrument Sans** for UI controls, table cells, and body copy, and **Spline Sans Mono** for deal IDs, property parcel codes, dates, and financial figures. All currency, counts, and timestamps use `tabular-nums` so columns align vertically.

```yaml
typography:
  headline-lg:
    fontFamily: "Wix Madefor Display"
    fontSize: 24px
    fontWeight: 600
    lineHeight: 32px
    letterSpacing: -0.4px
  headline-md:
    fontFamily: "Wix Madefor Display"
    fontSize: 20px
    fontWeight: 600
    lineHeight: 28px
    letterSpacing: -0.3px
  headline-sm:
    fontFamily: "Wix Madefor Display"
    fontSize: 16px
    fontWeight: 600
    lineHeight: 24px
    letterSpacing: -0.2px
  title-md:
    fontFamily: "Instrument Sans"
    fontSize: 15px
    fontWeight: 600
    lineHeight: 22px
    letterSpacing: -0.1px
  title-sm:
    fontFamily: "Instrument Sans"
    fontSize: 13px
    fontWeight: 600
    lineHeight: 18px
    letterSpacing: 0px
  body-md:
    fontFamily: "Instrument Sans"
    fontSize: 14px
    fontWeight: 400
    lineHeight: 20px
    letterSpacing: 0px
  body-sm:
    fontFamily: "Instrument Sans"
    fontSize: 13px
    fontWeight: 400
    lineHeight: 18px
    letterSpacing: 0px
  label-lg:
    fontFamily: "Instrument Sans"
    fontSize: 13px
    fontWeight: 500
    lineHeight: 18px
    letterSpacing: 0px
  label-md:
    fontFamily: "Instrument Sans"
    fontSize: 12px
    fontWeight: 500
    lineHeight: 16px
    letterSpacing: 0.1px
  label-sm:
    fontFamily: "Instrument Sans"
    fontSize: 12px
    fontWeight: 500
    lineHeight: 14px
    letterSpacing: 0.2px
  mono-sm:
    fontFamily: "Spline Sans Mono"
    fontSize: 12px
    fontWeight: 500
    lineHeight: 16px
    letterSpacing: 0px
```

## Layout & Spacing

The application uses a persistent left navigation rail (`240px` on desktop, collapsible drawer on mobile) paired with a fluid main workspace bounded by a sticky 52px top bar. All spacing adheres to a strict 4px/8px grid. Compact density is the default for data tables and action queues so agents and managers can scan 10–15 deals without excessive scrolling.

```yaml
spacing:
  gutter-xs: 4px
  gutter-sm: 8px
  gutter-md: 12px
  gutter-lg: 16px
  gutter-xl: 24px
  section: 32px
  page-margin: 24px
```

## Elevation & Depth

Surfaces are flat and shadowless, relying on 1px hairline borders (`outline-variant`) and subtle tonal contrast (`surface` `#F8FAFC` vs `surface-container-lowest` `#FFFFFF`) to establish hierarchy. Drop shadows are avoided except for a subtle crisp border-and-shadow separation on the contextual slide-over Deal Details drawer.

## Shapes

Corner radii are intentionally restrained—sharp enough to feel like a precision enterprise tool, avoiding pillowy or overly rounded consumer cards.

```yaml
rounded:
  xs: 2px
  sm: 4px
  DEFAULT: 6px
  md: 8px
  lg: 10px
  full: 9999px
```

## Motion & Micro-interaction

Interactions are immediate and mechanical. Hover states and filter transitions complete in 100ms; the contextual Deal Details side panel slides in over 200ms with a crisp deceleration curve. Nothing bounces or loops.

```yaml
motion:
  state-change:
    duration: 100ms
    delay: 0ms
    timingFunction: ease-out
  surface-enter:
    duration: 200ms
    delay: 0ms
    timingFunction: cubic-bezier(0.2, 0, 0, 1)
  surface-exit:
    duration: 150ms
    delay: 0ms
    timingFunction: cubic-bezier(0.3, 0, 1, 1)
```

## Voice & Content Strategy

Copy is direct, factual, and free of marketing fluff.
- **Tone:** Calm, operational, and precise.
- **Capitalisation:** Sentence case for headings, labels, and buttons ("Advance to Under Contract", "Log follow-up note").
- **Terminology:** Consistent real estate acquisition stages (`Lead`, `Contacted`, `Underwriting`, `Offer Sent`, `Under Contract`, `Due Diligence`, `Closing`).
- **Numbers & Dates:** Exact dollar amounts (`$485,000`, `$5,027,500`), explicit relative urgency (`3d overdue`, `Due today`, `In 2d`), and ISO-clear short dates (`Dec 23`).

## Components

Component implementations live as individual HTML sticker sheet files in
`components/`. Each file contains the canonical, styled HTML components with
`<!-- COMPONENT: name -->` comment markers. Read each file before use.

- **Badge** → `@components/badge.html` — `badge-numeric`, `badge-dot`
- **Button** → `@components/button.html` — `button-primary`, `button-icon`, `button-with-icon`
- **Card** → `@components/card.html` — `card-elevated`, `card-action`, `card-interactive`, `card-interactive-2`
- **Drawer** → `@components/drawer.html` — `drawer-left`
- **Input Field** → `@components/input-field.html` — `input-field-text`, `input-field-icon`
- **Table** → `@components/table.html` — `table-standard`, `table-interactive`, `table-selectable`
