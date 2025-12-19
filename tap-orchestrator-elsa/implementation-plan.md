# Elsa 版 TAP Orchestrator – Implementation Plan

## Phase 0 – Foundations
- 建立 `Tap.Shared` DTO/StepStatus；共用給 VB/C#。
- 確立 Subject 規則：Inbound `<machineId>.*.TAP`；Outbound `<machineId>.TAP.<eqp|system>`。

## Phase 1 – Elsa Host + Storage
- 建 ASP.NET Core host (`Tap.Workflow.Host.Elsa`)；啟用 Elsa Server + Dashboard。
- 設定持久層（先 InMemory，後續 Postgres）。

## Phase 2 – Workflow 定義
- 在 `Tap.Elsa.Workflows` 定義 TAP Flow（S10→S20→S30 Wait→S40→S90）。
- 建立 Activity 封裝 VB/C# Steps；S30 使用 `WaitForSignal`。

## Phase 3 – VB Event Hub
- `Tap.Runtime.VB`：JetStream inbound handler → Start/TriggerSignal 呼叫 Elsa API。
- `TxRegistry` 確保 txId；Start vs Resume 判斷。

## Phase 4 – Outbox / NATS
- Outbox intent Activity（S20）。  
- `OutboxPublisher` 發佈 `<machineId>.TAP.<eqp|system>`。
- `InboxStore` 去重 `messageId`。

## Phase 5 – Observability
- 啟用 Elsa Dashboard；增補 Activity log 到 Grafana/OTel（可選）。

## Phase 6 – Hardening
- 切換 Elsa 持久層到 Postgres。  
- Step/Activity retry + timeout 策略化。  
- 引入版本控管，允許 flow 變更。

## Mermaid（Elsa 掛點）
```mermaid
sequenceDiagram
    autonumber
    participant NATS
    participant VB as VB Event Hub
    participant Elsa as Elsa Server
    participant Outbox

    NATS-->>VB: <machineId>.*.TAP (Inbound)
    VB->>Elsa: StartWorkflow / TriggerSignal
    Elsa->>Elsa: Execute Activities (S10..S90)
    Elsa-->>Outbox: Write Outbox intent (S20)
    Outbox-->>NATS: Publish <machineId>.TAP.<eqp|system>
```
