# TAP Orchestrator (Elsa Workflow版)

Elsa 擔任流程引擎與可視化層；VB Event Hub 仍負責 NATS inbound、Start/Resume 路由；C# Activity 內呼叫 VB/C# Step。主旨：Workflow 不等事件，Event 只做 Resume，Step 不決定流程。

## 目錄結構（可直接照建）
```text
tap-orchestrator-elsa/
  README.md
  implementation-plan.md
  build/
    Tap.Elsa.sln

  src/
    Tap.Shared/                         # DTO & contracts (共用 VB/C#)
      Tap.Shared.csproj
      Dtos/
        EnvelopeDto.cs
        SignalDto.cs
        StepResultDto.cs
        WaitConditionDto.cs
      Abstractions/
        StepStatus.cs

    Tap.Elsa.Workflows/                 # Elsa Workflow definitions + Activities
      Tap.Elsa.Workflows.csproj
      Workflows/
        TapProcessWorkflow.cs           # 定義 TAP flow
      Activities/
        S10_PrecheckActivity.cs         # 呼叫 VB DLL
        S20_SendCmdActivity.cs          # Outbox intent
        S30_WaitReplyActivity.cs        # WaitForSignal
        S40_ValidateReplyActivity.cs    # C# 驗證
        S90_EndActivity.cs
      Extensions/
        ElsaRegistrationExtensions.cs   # Elsa builder wiring

    Tap.Workflow.Host.Elsa/             # ASP.NET Core Host + Elsa Dashboard
      Tap.Workflow.Host.Elsa.csproj
      Program.cs
      Startup.cs                        # Elsa server, storage, dashboard
      CompositionRoot.cs

    Tap.Nats.Integration/               # JetStream consumer/outbox (共用)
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
        ElsaClient.vb                   # 呼叫 Elsa API：Start/TriggerSignal

    Tap.Legacy.VBSteps/                 # VB Step 包裝給 Elsa Activity
      Tap.Legacy.VBSteps.vbproj
      Steps/
        S10_Precheck.vb
        S20_SendCmd.vb
        S30_WaitReply.vb
        S40_ValidateReply.vb
        S90_End.vb

    Tap.Steps.CSharp/                   # 新寫的 C# Activity/Step
      Tap.Steps.CSharp.csproj
      Activities/
        S40_ValidateReply.cs

  tests/
    Tap.Workflows.Tests/                # Elsa workflow 行為測試
      Tap.Workflows.Tests.csproj
      TapProcessWorkflowTests.cs
    Tap.Integration.Tests/
      Tap.Integration.Tests.csproj

  docker/
    compose.yaml                        # nats:2 + jetstream；可加 postgres 給 Elsa persistence
```

## 專案參考（最小）
- `Tap.Shared` 被所有專案引用。  
- `Tap.Elsa.Workflows` → `Tap.Shared`, `Tap.Legacy.VBSteps`, `Tap.Steps.CSharp`.  
- `Tap.Workflow.Host.Elsa` → `Tap.Elsa.Workflows`, `Tap.Nats.Integration`, `Tap.Shared`.  
- `Tap.Runtime.VB` → `Tap.Shared`; 以 API/HTTP 呼叫 Elsa Start/TriggerSignal。  
- `Tap.Nats.Integration` → `Tap.Shared`。  
- `Tap.Legacy.VBSteps` → `Tap.Shared`。  
- `Tap.Steps.CSharp` → `Tap.Shared`。

## Subject 規則
- Inbound：`<machineId>.*.TAP`
- Outbound：`<machineId>.TAP.<eqp|system>`

## 適用情境
- 需要可視化、版本控管、Dashboard；跨部門共用流程視覺。

## 注意
- Elsa pipeline 較重，高頻事件請用前置批次/排程進 Elsa；Outbox/NATS consumer 仍非阻塞。***
