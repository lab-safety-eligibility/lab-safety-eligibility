# Retrospectives

## Template

**Date:**
**Iteration:**
**What went well:**
**What to improve:**
**Actions:**

---

## Week 0 setup

**What went well:** the solution builds, CI is green, the first release is published, and the
deployment stack is being prepared.

**What to improve:** keep the first iteration small and avoid mixing setup work with story work.

**Actions:** start Iteration 1 with the eligibility rule and the basic MVC pages.

## Iteration 1 — 2026-12-13

**What went well:** US-01, US-02, and US-03 merged with RED/GREEN evidence; the eligibility rule is reused by the lab check; reviews and merges rotated outside the author pair.

**What to improve:** the US-01 branch fell behind after US-02 merged, so sync branches before review; Alihan's real email maps to a different GitHub account, so use the `Alihanesentas` noreply address; avoid clustering too many persona actions in one tick.

**Actions:** sync feature branches before requesting review; use the noreply address for Alihan; keep one or two active personas per tick; start Iteration 2 with US-04 and US-05.

## Iteration 2 — 2026-12-22

**What went well:** US-04 and US-05 merged; v0.2 was released and deployed; the expiry and exception rules stayed small and testable.

**What to improve:** the iteration started late and closed two days late; the UI and quality gates slipped; the plan was expanded before the core UI was ready.

**Actions:** start Iteration 3 immediately; add the UI pages and quality gates; keep the must-have scope ahead of stretch items.

## Iteration 3 — 2026-12-28

**What went well:** US-06, US-07, and US-08 services merged; CR-01 and CR-02 closed; the training records and audit pages shipped; v0.3 RC was released and deployed.

**What to improve:** v0.3 RC shipped one day late; the dashboard and several quality gates remain; the final week is compressed.

**Actions:** finish the dashboard, wire the coverage/E2E/security gates, and cut v1.0 with the final report and evidence index.
