# TAP Workflow Orchestration Architecture  
*(Codex / AI Agent Spec｜中英對照)*

## 1. System Goal｜系統目標
**EN**  
This system orchestrates TAP workflows for a single-machine, monolithic runtime. VB.NET handles events and runtime integration; C# owns workflow orchestration. Steps can be implemented in VB.NET (legacy) or C# (new). All external/equipment communication uses NATS JetStream.

**ZH**  
本系統用於單機台、單體架構的 TAP workflow 編排：VB.NET：事件接收與 runtime event hub；C#：workflow orchestration（流程順序、等待、重試）；Step 可為 VB（既有）或 C#（新）；所有對外與機台通訊皆透過 NATS JetStream。

## 2. Responsibility Split｜責任分工
### VB.NET – Event Hub / Runtime
**EN**  
- Subscribe inbound NATS events  
- Convert events into workflow Start / Resume  
- Maintain txId / correlation mapping  
- **NOT allowed:** decide step order; hold workflow state machine; block waiting for events

**ZH**  
- 訂閱 NATS inbound 事件  
- 將事件轉為 workflow 的 Start / Resume  
- 管理 txId 與對應關係  
- **禁止：**控制流程順序；保存 workflow 狀態機；進行 blocking wait

### C# – Workflow Engine / Orchestrator
**EN**  
- Owns workflow lifecycle  
- Executes steps  
- Persists workflow state  
- Handles Wait / Resume / Retry  
- **NOT allowed:** subscribe to NATS; wait for events directly

**ZH**  
- 負責 workflow 生命週期  
- 執行 step  
- 保存 workflow 狀態  
- 處理 Wait / Resume / Retry  
- **禁止：**直接接 NATS；直接等待外部事件

## 3. Messaging Model｜訊息模型（NATS）
**Subject Rules（固定）**  
- Inbound：`<machineId>.*.TAP`  
- Outbound：`<machineId>.TAP.<eqp|system>`

**EN** Subjects are routing-only. Business semantics live in payload.  
**ZH** Subject 僅用於路由，業務語意一律放在 payload。

## 4. Message Envelope｜訊息封裝（必須）
```json
{
  "messageId": "uuid",
  "machineId": "EQP-A",
  "source": "EQP | SYSTEM | MES",
  "type": "EQP.REPLY.S2F41",
  "txId": "workflow-correlation-id",
  "causationId": "optional",
  "timestamp": "ISO-8601",
  "payload": {}
}
```
**Rules｜規則**  
- `messageId`：去重（Inbox）  
- `txId`：workflow correlation（Resume 必備）  
- `type`：對應 workflow signal

## 5. Step Contract｜Step 合約
`Execute(stepId, txId, contextJson) -> StepResultDto`

**EN** Steps must be non-blocking; steps never control workflow order; steps return explicit status.  
**ZH** Step 不可阻塞；Step 不可控制流程順序；Step 必須回傳明確結果。

## 6. Shared DTOs｜共用資料結構
- **StepStatus**: `Success | Retry | Wait | Fail`
- **StepResultDto**: `status`, `currentStepId`, `nextStepId`, `contextJson`, `waitCondition?`, `retryDelay?`, `errorCode?`, `errorMessage?`
- **WaitConditionDto**: `signalName`, `predicateJson?`, `timeout?`, `timeoutStepId?`
- **SignalDto**: `txId`, `name`, `machineId`, `messageId`, `timestamp`, `payloadJson`

## 7. Wait / Resume Rules｜等待與恢復規則（嚴格）
**EN** Workflow waits only via `StepResult = Wait`; resume only via `ResumeWorkflow(txId, signal)`; resume must match `txId + signalName`.  
**ZH** Workflow 只能透過 Wait 進入等待；Resume 只能透過 `txId + signal`；VB Event Hub 是唯一可呼叫 Resume 的元件。

## 8. Reliability Rules｜可靠性規則
- Inbox de-dup (`messageId`)
- Outbox for outbound commands
- Workflow state must be restart-safe
- No hidden shared state dependency

## 9. Migration Rule｜遷移規則
**EN** Legacy VB steps are wrapped as-is; steps can be migrated VB → C# incrementally.  
**ZH** VB 舊 step 直接包裝即可；可逐步將 step 改寫為 C#，不影響流程。

## 10. Non-Goals｜非目標
- No distributed workflow  
- No UI designer  
- No direct NATS usage inside workflow engine

## Mermaid Sequence Diagrams｜序列圖
Workflow 永遠不等待事件；事件只會 Resume Workflow。

### Wait / Resume（Non-blocking）
```mermaid
sequenceDiagram
    autonumber
    participant WF as C# Workflow Engine
    participant Store as Workflow Store
    participant NATS as NATS JetStream
    participant C as JetStream Consumer (C#)
    participant VB as VB Event Hub

    WF->>WF: Execute S30_WaitReply
    WF-->>Store: Persist WaitCondition
    Note right of WF: Status = Wait\n(No blocking)

    NATS-->>C: <machineId>.*.TAP (Reply Event)
    C->>C: Parse Envelope / Inbox De-dup
    C->>VB: OnInboundEvent(envelope)
    VB->>VB: Resolve txId
    VB->>WF: ResumeWorkflow(txId, signal)
    WF->>Store: Load WorkflowInstance
    WF->>WF: Validate WaitCondition
    WF->>WF: Continue Execution (Next Step)
```

### End-to-End TAP Flow（整體）
```mermaid
sequenceDiagram
    autonumber
    participant NATS
    participant Consumer
    participant VB
    participant WF
    participant Step
    participant Outbox

    NATS-->>Consumer: <machineId>.*.TAP (Start)
    Consumer->>VB: OnInboundEvent
    VB->>WF: StartWorkflow
    WF->>Step: Execute S10
    Step-->>WF: Success

    WF->>Step: Execute S20 (Send Cmd)
    Step->>Outbox: Write Command
    Step-->>WF: Success

    WF->>Step: Execute S30 (Wait)
    Step-->>WF: Wait
    Note right of WF: Persist wait state

    NATS-->>Consumer: <machineId>.*.TAP (Reply)
    Consumer->>VB: OnInboundEvent
    VB->>WF: ResumeWorkflow

    WF->>Step: Execute S40
    Step-->>WF: Success

    WF->>WF: End Workflow
```

## TAP Flow Example（Start → Command → Reply）
**Subject 規則**  
- Inbound：`<machineId>.*.TAP`  
- Outbound：`<machineId>.TAP.<system|eqp>`

**事件與信號**  
- Inbound trigger：`EQP-A.SYSTEM.TAP` with `type=SYSTEM.START_REQUEST` → VB Event Hub calls `StartWorkflow(txId)`  
- Outbound command：`EQP-A.TAP.eqp` with `type=EQP.CMD.S2F41_START` (via Outbox)  
- Inbound reply：`EQP-A.EQP.TAP` with `type=EQP.REPLY.S2F41` → VB Event Hub calls `ResumeWorkflow(txId, signal=EQP.REPLY.S2F41)`

**Step 列表**  
| StepId | 名稱 | 語言 | 功能 | 結果 |
| --- | --- | --- | --- | --- |
| S10_Precheck | 前置檢查 | VB | 檢查狀態/參數完整性（pure/查詢） | Success / Fail |
| S20_SendCmd | 發送命令 | VB | Outbox 寫入：`subject=<machineId>.TAP.eqp`, `type=EQP.CMD.S2F41_START` | Success / Fail / Retry |
| S30_WaitReply | 等回覆 | VB 或 C# | 回傳 WaitCondition(`SignalName=EQP.REPLY.S2F41`, `Timeout=30s`) | Wait |
| S40_ValidateReply | 驗證回覆 | C# | 讀 `context.lastSignal` / payload 判斷 OK/NG，必要時補償 | Success / Fail / Retry |
| S90_End | 結束/收尾 | VB | 記錄結果、狀態清理 | Success |

**Wait / Resume 規則（實例）**  
- `S30_WaitReply` returns `Status=Wait`, `Wait.SignalName="EQP.REPLY.S2F41"`, optional `Wait.PredicateJson` (e.g., `{"cmd":"S2F41_START"}`)  
- VB Event Hub receives inbound: subject `EQP-A.EQP.TAP`, `type=EQP.REPLY.S2F41`, matching `txId` → calls `ResumeWorkflow(SignalDto{TxId, Name="EQP.REPLY.S2F41", PayloadJson=...})`

## 一句總結（給 Codex / 人）
VB 管事件世界，C# 管流程世界；Workflow 不等事件，只等 Signal。
