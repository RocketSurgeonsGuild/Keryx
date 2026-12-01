# Open questions

This file collects questions raised while writing or implementing [ADR 0001](0001-keryx-mediator.md). Each entry states the gap, what the
implementation does until it is decided (the safest option), and a proposed answer. The ADR stays authoritative. When an entry is
decided, fold the answer into the ADR and move the entry to **Decided** with the date.

Implementers: add new entries at the end of **Open**, tell the user, and continue with the stated interim behavior. Do not change the ADR
on your own. Every open entry has an **Interim** line; that is what the code does until the entry is decided.

Entries that were Open with Interim and Proposal text keep it as a record and end with a **Decision** line; earlier entries
state the decision directly. Where the two disagree, the Decision line and the ADR win.

The entries decided during the v1 work, up to the v0.1.0 tag (OQ-1 to OQ-92 and the owner decisions recorded without an OQ number,
up to and including PR #3), are archived in [open-questions-v1.md](open-questions-v1.md), unchanged and with their numbers; a
reference to OQ-1 to OQ-92, or to one of those entries' headings, is to an entry there, and references elsewhere name that file as
"open-questions-v1". This file keeps the **Open** section and the entries decided after v0.1.0, and numbering continues here: the
next new entry is OQ-93. They were split on 2026-12-01, when this file outgrew the 500 KB limit of the pre-commit large-files check.

## Open

No question is open.

## Decided

Nothing has been decided since v0.1.0. The v1 decisions are in [open-questions-v1.md](open-questions-v1.md).
