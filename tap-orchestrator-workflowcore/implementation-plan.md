# Workflow Core 版 TAP Orchestrator – Implementation Plan

## Phase 0 – Foundations
- 建立 `Tap.Shared` DTO/StepStatus；Subject 規則：Inbound `<machineId>.*.TAP`，Outbound `<machineId>.TAP.<eqp|system>`。

## Phase 1 – Host + Workflow Core Setup
- 新建 `Tap.WorkflowCore.Engine`，加入 Workflow Core NuGet，註冊 persistence（先 InMemory）。  
- `Tap.WorkflowCore.Host` 設定 DI + HostedService，暴露 Start/PublishEvent API。

## Phase 2 – Workflow 定義
- 在 `TapProcessWorkflow` 中定義 S10→S20→S30 Wait→S40→S90。  
- StepBody 封裝 VB/C# Step；Context 強型別化。

## Phase 3 – VB Event Hub
- `Tap.Runtime.VB`：JetStream inbound → `TxRegistry` → StartWorkflow / PublishEvent。  
- 確保 Resume 僅靠 `txId + signalName`。

## Phase 4 – Outbox / NATS
- `S20_SendCmdStep` 寫 Outbox intent；`OutboxPublisher` 發 `<machineId>.TAP.<eqp|system>`。  
- `InboxStore` 去重 `messageId`，避免重複 Resume。

## Phase 5 – Persistence & Reliability
- 切換 Workflow Core persistence 至 DB（Postgres/Mongo/SQLServer）。  
- 啟用 retry / compensation；Wait timeout Step。

## Phase 6 – Observability
- 增加 Workflow Instance/Step log API；匯出至 Grafana/OTel。  
- （可選）React Dashboard。

## Mermaid（Workflow Core 掛點）
```mermaid
sequenceDiagram
    autonumber
    participant NATS
    participant VB as VB Event Hub
    participant WF as Workflow Core Host
    participant Outbox

    NATS-->>VB: <machineId>.*.TAP (Inbound)
    VB->>WF: StartWorkflow / PublishEvent
    WF->>WF: Execute StepBody (S10..S90)
    WF-->>Outbox: Write Outbox intent (S20)
    Outbox-->>NATS: Publish <machineId>.TAP.<eqp|system>
```
