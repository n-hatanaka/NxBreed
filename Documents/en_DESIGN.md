# NxBreed Requirements & Design Overview

## 1. Overview & Purpose
A web application for dairy cattle reproductive management. Rebuilt as a reference and sample application for the **Nx Architecture (Nexus UI–DB Transformation Architecture / Divergence Oscillation(Polymorphic Projection) Model)**, drawing on concepts from a reproductive management system originally built in PHP in 2008.

Designed as a "digital field notebook" for small-scale farms, while also serving as a practical proof of concept for how **Nx Architecture** handles large-scale data. It keeps the mapping between entity definitions, synchronization managers, and UI (Razor forms) straightforward so contributors learning or evaluating the codebase can follow the structure easily.

---

## 2. Key Requirements
- **Target Device & Field Use (Digital Field Notebook):**
  - Smartphones are the primary device, prioritizing UI and usability that are easy to operate with one hand and in short bursts in barns or fields.
  - Simple enough for everyday recording as a digital field notebook on small-scale farms.
- **Network Conditions & Save Retry Behavior:**
  - Assumes "fair to poor" network conditions (unstable connections and brief dropouts).
  - If a dropout lasting a few seconds occurs during save, the app continues retrying the save operation in the background while the browser remains open.
- **Herd List & Individual Status Management:**
  - The herd list displays each cow's status.
  - A dedicated status table is used for status management.
  - Status evaluation and updates are performed on the client side.
- **Large-Scale Data Handling (Proof of Concept):**
  - Assumes large data volumes across historical, individual, and master records, using page-based synchronization by default so data fetched, transferred, expanded in memory, and rendered in lists stays small.
- **Multi-Tenancy:**
  - Assumes tenant isolation via `tenant_code` and update/lock control via `updated_at`, `locked_at`, and `locked_by`.
- **Individual & Reproductive Lifecycle Management:**
  - Individual master data (ear tag, name, sex, birth date, deceased/culled flag, sire/dam references, remarks).
  - Unified management of estrus/vet schedules and history, AI/ET (artificial insemination / embryo transfer) history, pregnancy diagnosis records, calving/delivery history, and BCS (Body Condition Score) records.
- **Master & Supply Management:**
  - Management of work categories (`workitems`), workers (`workerlist`), and semen/embryo lists along with purchase history.
- **Offline / Local Cache & Sync Policy:**
  - Synchronization between the client local/in-memory DB (e.g., SQLite) and server DB (e.g., PostgreSQL) keeps only the minimum data needed for UI rendering and status evaluation, avoiding holding onto large datasets longer than necessary.

---

## 3. Directory Structure & Dependencies
Assumes placement in the same parent directory as `NxR_source_New`, which provides the base classes and shared foundation.

```text
parent-dir/
├── NxR_source_New/   # Base classes & core foundation
└── NxBreed/          # This repository (reproductive management domain implementation)
```

 * Entity classes in NxBreed.Shared inherit from BaseDataObj<Guid> and define table names, primary keys, column mappings, lock timeouts, and types (NxDataType) via [NxObjsMetaData(...)].
 * Screens and the sync layer in NxBreed.Client fetch, create, and save entities through their corresponding Sync*Mgr.

## 4. Main Entities (Tables)
| Entity / Class | Primary Table | Main Role |
|---|---|---|
| Individuals | individuals | Individual cow info (parent links, sex, birth date, culled/deceased status, etc.) |
| (Individual Status Entity) | (Status Table) | Per-cow reproductive/management status (evaluated & updated on client side) |
| EstrusSchedule | estrus_schedule | Estrus/vet schedules and next planned actions |
| EstrusHistory | estrus_history | Estrus/vet history and next observation dates |
| AietHistory | aiet_history | AI/ET history (linked to cow, work item, semen/embryo, and worker) |
| PregnancyHistory | pregnancy_history | Pregnancy check records (linked AI/ET record, pregnancy result, remarks) |
| DeliveryHistory | delivery_history | Calving/delivery history (dam, calving date, calf ear tag, calf sex, remarks) |
| BcsRecord | bcs_record | Body Condition Score (BCS) records |
| SemenEmbryoList | semen_embryo_list | Semen/embryo master data and stock counts |
| SemenEmbryoBuyHistory | semen_embryo_buy_history | Semen/embryo purchase history |
| WorkItems | workitems | Work category / task name master |
| WorkerList | workerlist | Worker master |
5. UI (CRUD Forms) & Client Processing Design
 ** Lifecycle Flow: **
   * When the route ID parameter is Guid.Empty, create a new entity (CreateNewDataObj); otherwise fetch it via Sync*Mgr.Get(...) (falling back to SyncOnDemandAsync if not yet loaded).
   * Open with DataOpenAsync() and expand the working buffer via CreateWorkingMemory(WorkingRaw).
   * Bind form inputs through WorkingRaw column keys, and call Obj.SaveAsync(WorkingRaw) on save.
 ** Page-Based Sync & Minimal Retention: **
   * Use page-based sync by default to keep payloads small for list views and sync operations, retaining only the minimum data required for UI display and status evaluation without hoarding data on the client.
 ** Save Retry on Network Dropouts:**
   * When a brief network dropout of a few seconds occurs during save, keep retrying the save operation in the background while the browser stays open.
 ** Client-Side Status Evaluation & Updates: **
   * Evaluate each cow's status on the client side based on reproductive events and history, write it to the status table, and display it on the herd list.
 ** Reference Selection: **
   * Populate dropdown options for foreign keys (cows, work items, workers, semen/embryos, AI/ET records, etc.) from the DataList held by each domain's Sync*Mgr.

