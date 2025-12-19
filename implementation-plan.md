# TAP Workflow Orchestrator – Implementation Plan  
*(實作計畫｜中英對照)*

## Phase 1 – Shared Contract
**EN** Create `Tap.Shared` with all DTOs. Single source of truth.  
**ZH** 建立 `Tap.Shared`，集中所有 DTO，VB/C# 共用。

## Phase 2 – Minimal Workflow Engine (C#)
**EN** In-memory workflow store; `Start / Resume / RunUntilWait`; no NATS dependency.  
**ZH** `InMemory` workflow store；支援 `Start / Resume / Wait`；不接 NATS。

## Phase 3 – Legacy VB Step Runner
**EN** Single entry: `Execute(stepId, txId, contextJson)`; internal `Select Case` allowed.  
**ZH** 單一入口 `Execute`；內部可先用 `Select Case`。

## Phase 4 – VB Event Hub
**EN** Handle inbound Envelope; decide Start vs Resume.  
**ZH** 接收 inbound 事件；決定啟動或恢復 workflow。

## Phase 5 – NATS JetStream
**EN** Consumer `<machineId>.*.TAP`; Inbox de-dup; Outbox publisher `<machineId>.TAP.<eqp|system>`.  
**ZH** 訂閱 inbound；Inbox 去重；Outbox 發送 outbound。

## Phase 6 – MVP Workflow
**EN** VB + C# mixed steps; Wait → Resume via signal.  
**ZH** VB/C# 混合 step；非阻塞等待與恢復。

## Phase 7 – Hardening
**EN** Replace store with DB; step migration; monitoring / timeout.  
**ZH** Store 持久化；Step 逐步遷移；監控與 timeout。

---

## Monorepo Layout（可直接照建）
```text
tap-orchestrator-monorepo/
  README.md
  build/
    Tap.sln

  src/
    Tap.Shared/
      Tap.Shared.csproj
      Dtos/
        EnvelopeDto.cs
        SignalDto.cs
        StepResultDto.cs
        WaitConditionDto.cs
      Abstractions/
        StepStatus.cs

    Tap.Workflow.Core/
      Tap.Workflow.Core.csproj
      Engine/
        WorkflowEngine.cs
      Model/
        WorkflowInstance.cs
      Store/
        IWorkflowStore.cs
        InMemoryWorkflowStore.cs
      Steps/
        IStepRunner.cs

    Tap.Workflow.Host/
      Tap.Workflow.Host.csproj
      Program.cs
      CompositionRoot.cs

    Tap.Nats.Integration/
      Tap.Nats.Integration.csproj
      Inbound/
        JetStreamConsumer.cs
        InboxStore.cs
      Outbound/
        OutboxStore.cs
        OutboxPublisher.cs
      Mapping/
        SubjectRouter.cs
        EnvelopeParser.cs

    Tap.Runtime.VB/
      Tap.Runtime.VB.vbproj
      EventHub/
        TapEventHub.vb
        TxRegistry.vb
      Interop/
        WorkflowClient.vb

    Tap.Legacy.VBSteps/
      Tap.Legacy.VBSteps.vbproj
      StepRunner/
        LegacyStepRunner.vb
      Steps/
        S10_Precheck.vb
        S20_SendCmd.vb
        S30_WaitReply.vb
        S40_ValidateReply.vb
        S90_End.vb
      Legacy/
        LegacyCommon.vb
        LegacyStateStore.vb

    Tap.Steps.CSharp/
      Tap.Steps.CSharp.csproj
      Steps/
        S40_ValidateReply.cs

  tests/
    Tap.Workflow.Tests/
      Tap.Workflow.Tests.csproj
      EngineTests.cs
    Tap.Integration.Tests/
      Tap.Integration.Tests.csproj

  docker/
    compose.yaml
```

**References（最小）**  
- `Tap.Shared` referenced by all.  
- `Tap.Workflow.Core` → `Tap.Shared`.  
- `Tap.Nats.Integration` → `Tap.Shared`.  
- `Tap.Runtime.VB` → `Tap.Shared`; interop to `Tap.Workflow.Core` via `Tap.Workflow.Host`.  
- `Tap.Legacy.VBSteps` → `Tap.Shared`.  
- `Tap.Workflow.Host` → `Tap.Workflow.Core`, `Tap.Legacy.VBSteps`, `Tap.Nats.Integration` (if C# consumer).

---

## 📊 Sequence Diagram（文字版）
**1️⃣ Start Flow（Inbound → Start）**  
NATS Inbound (`<machineId>.*.TAP`) → JetStream Consumer (parse envelope; inbox de-dup) → VB Event Hub (OnInboundEvent; create / resolve `txId`; `StartWorkflow(txId)`) → C# Workflow Engine (create `WorkflowInstance`; execute `Step S10`).

**2️⃣ Wait → Resume（非阻塞）**  
C# Workflow Engine executes `S30_WaitReply` → returns `StepResult = Wait(signal=EQP.REPLY.S2F41)` → persist wait condition → return (no blocking).

**3️⃣ Resume from External Event**  
NATS Inbound (`EQP.REPLY.*.TAP`) → JetStream Consumer (parse envelope; inbox de-dup) → VB Event Hub (resolve `txId`; `ResumeWorkflow(txId, signal)`) → C# Workflow Engine (validate wait condition; continue with `S40`).

**4️⃣ Outbound Command**  
Workflow Step writes Outbox intent → Outbox Publisher (`<machineId>.TAP.eqp`) → External EQP / System.

## 📈 Mermaid Sequence Diagrams

### Workflow Start（Inbound Event → StartWorkflow）
```mermaid
sequenceDiagram
    autonumber
    participant NATS as NATS JetStream
    participant C as JetStream Consumer (C#)
    participant VB as VB Event Hub
    participant WF as C# Workflow Engine

    NATS-->>C: <machineId>.*.TAP (Inbound Event)
    C->>C: Parse Envelope / Inbox De-dup
    C->>VB: OnInboundEvent(envelope)
    VB->>VB: Resolve or Create txId
    VB->>WF: StartWorkflow(flowName, txId, context)
    WF->>WF: Create WorkflowInstance
    WF->>WF: Execute Step S10
```

### Outbound Command（Outbox Pattern）
```mermaid
sequenceDiagram
    autonumber
    participant Step as Workflow Step
    participant Outbox as Outbox Store
    participant Pub as Outbox Publisher
    participant NATS as NATS JetStream

    Step->>Outbox: Write Outbound Intent
    Pub->>Outbox: Fetch Pending Messages
    Pub->>NATS: Publish <machineId>.TAP.<eqp|system>
    Pub->>Outbox: Mark As Sent
```
