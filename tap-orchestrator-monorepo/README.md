# TAP Orchestrator Monorepo

Seed structure for TAP workflow orchestrator (VB runtime + C# orchestrator) with NATS JetStream integration. Start/resume routing lives in VB; workflow state and step order live in C#.

## Projects
- `Tap.Shared` — DTOs and contracts (shared VB/C#).
- `Tap.Workflow.Core` — minimal workflow engine (start/resume/wait).
- `Tap.Workflow.Host` — console host/DI surface for engine + steps.
- `Tap.Nats.Integration` — JetStream consumer/outbox publisher (in-memory stores for now).
- `Tap.Runtime.VB` — VB event hub bridging inbound events to start/resume.
- `Tap.Legacy.VBSteps` — legacy VB steps and step runner.
- `Tap.Steps.CSharp` — new C# steps (optional).
- Tests — engine behavior and integration scaffolds.

## Build
- Solution placeholder at `build/Tap.sln` (to be populated).
- Target framework: `.NET 8`.

## Notes
- Subjects: inbound `<machineId>.*.TAP`; outbound `<machineId>.TAP.<system|eqp>`.
- Workflow never blocks on events; only resumes via `txId + signal`.
