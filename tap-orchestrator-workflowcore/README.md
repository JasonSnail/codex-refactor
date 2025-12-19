# TAP Orchestrator (Workflow Core版)

Workflow Core 作為內嵌 orchestrator；VB Event Hub 負責 NATS inbound、Start/Resume；C# StepBody 呼叫 VB/C# Step。主旨：Workflow 不等事件，Event 只做 Resume，Step 不決定流程。

## 目錄結構（可直接照建）
```text
tap-orchestrator-workflowcore/
  README.md
  implementation-plan.md
  build/
    Tap.WorkflowCore.sln

  src/
    Tap.Shared/                         # DTO & contracts
      Tap.Shared.csproj
      Dtos/
        EnvelopeDto.cs
        SignalDto.cs
        StepResultDto.cs
        WaitConditionDto.cs
      Abstractions/
        StepStatus.cs

    Tap.WorkflowCore.Engine/            # Workflow Core hosting & definitions
      Tap.WorkflowCore.Engine.csproj
      Workflows/
        TapProcessWorkflow.cs           # 定義 TAP flow（IStepBody）
      Steps/
        S10_PrecheckStep.cs
        S20_SendCmdStep.cs
        S30_WaitReplyStep.cs
        S40_ValidateReplyStep.cs
        S90_EndStep.cs
      Extensions/
        WorkflowCoreRegistration.cs

    Tap.WorkflowCore.Host/              # Console/Worker host
      Tap.WorkflowCore.Host.csproj
      Program.cs
      CompositionRoot.cs

    Tap.Nats.Integration/               # JetStream consumer/outbox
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

    Tap.Runtime.VB/                     # VB Event Hub（Start/Resume 路由）
      Tap.Runtime.VB.vbproj
      EventHub/
        TapEventHub.vb
        TxRegistry.vb
      Interop/
        WorkflowClient.vb               # 直接呼叫 Workflow Core Host API

    Tap.Legacy.VBSteps/                 # VB Step DLL（供 StepBody 呼叫）
      Tap.Legacy.VBSteps.vbproj
      Steps/
        S10_Precheck.vb
        S20_SendCmd.vb
        S30_WaitReply.vb
        S40_ValidateReply.vb
        S90_End.vb

    Tap.Steps.CSharp/                   # 新寫的 C# Steps
      Tap.Steps.CSharp.csproj
      Steps/
        S40_ValidateReply.cs

  tests/
    Tap.Workflow.Tests/                 # Workflow Core 行為測試
      Tap.Workflow.Tests.csproj
      WorkflowRunTests.cs
    Tap.Integration.Tests/
      Tap.Integration.Tests.csproj

  docker/
    compose.yaml                        # nats:2 + jetstream；可加 db for persistence
```

## 專案參考（最小）
- `Tap.Shared` 被所有引用。  
- `Tap.WorkflowCore.Engine` → `Tap.Shared`, `Tap.Legacy.VBSteps`, `Tap.Steps.CSharp`, Workflow Core NuGet。  
- `Tap.WorkflowCore.Host` → `Tap.WorkflowCore.Engine`, `Tap.Nats.Integration`.  
- `Tap.Runtime.VB` → `Tap.Shared`; interop 呼叫 Host API（Start/PublishEvent）。  
- `Tap.Nats.Integration` → `Tap.Shared`.  
- `Tap.Legacy.VBSteps` → `Tap.Shared`.  
- `Tap.Steps.CSharp` → `Tap.Shared`。

## Subject 規則
- Inbound：`<machineId>.*.TAP`
- Outbound：`<machineId>.TAP.<eqp|system>`

## 適用情境
- 高頻事件、重視效能與工程可控性；不需要拖拉式 Designer。

## 可視化補充
- 自建 Monitor API + Grafana/OTel/React Dashboard；Workflow Core 內建 log 先行。
