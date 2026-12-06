CREATE TABLE "individuals" (
  "cow_id" uuid PRIMARY KEY,
  "ear_tag" varchar,
  "sex" int,
  "nickname" varchar,
  "father_id" uuid,
  "mother_id" uuid,
  "birth_date" timestamp,
  "remarks" varchar,
  "is_deceased" boolean,
  "updated_at" timestamp,
  "locked_by" uuid,
  "locked_at" timestamp,
  "tenant_code" uuid
);

CREATE TABLE "cow_status" (
  "cow_id" uuid PRIMARY KEY,
  "parity" int,
  "is_dry" boolean,
  "is_pregnant" boolean,
  "is_excluded" boolean,
  "last_insemination_date" timestamp,
  "last_ai_record_id" uuid,
  "last_delivery_date" timestamp,
  "next_estrus_date" timestamp,
  "bcs_score" decimal(3,2),
  "updated_at" timestamp,
  "locked_by" uuid,
  "locked_at" timestamp,
  "tenant_code" uuid
);

CREATE TABLE "bcs_record" (
  "bcs_rec_id" uuid PRIMARY KEY,
  "cow_id" uuid,
  "record_date" timestamp,
  "bcs_score" decimal(3,2),
  "remarks" varchar,
  "written_by" uuid,
  "updated_at" timestamp,
  "locked_by" uuid,
  "locked_at" timestamp,
  "tenant_code" uuid
);

CREATE TABLE "workitems" (
  "work_category" int,
  "work_id" uuid PRIMARY KEY,
  "work_name" varchar,
  "updated_at" timestamp,
  "locked_by" uuid,
  "locked_at" timestamp,
  "tenant_code" uuid
);

CREATE TABLE "workerlist" (
  "worker_id" uuid PRIMARY KEY,
  "worker_name" varchar,
  "updated_at" timestamp,
  "locked_by" uuid,
  "locked_at" timestamp,
  "tenant_code" uuid
);

CREATE TABLE "semen_embryo_list" (
  "sem_emb_id" uuid PRIMARY KEY,
  "sem_emb_name" varchar,
  "stock_count" int,
  "updated_at" timestamp,
  "locked_by" uuid,
  "locked_at" timestamp,
  "tenant_code" uuid
);

CREATE TABLE "semen_embryo_buy_history" (
  "buy_id" uuid PRIMARY KEY,
  "buy_day" timestamp,
  "sem_emb_id" uuid,
  "sem_emb_name" varchar,
  "buy_count" int,
  "written_by" uuid,
  "updated_at" timestamp,
  "locked_by" uuid,
  "locked_at" timestamp,
  "tenant_code" uuid
);

CREATE TABLE "aiet_history" (
  "aihist_id" uuid PRIMARY KEY,
  "insemination_date" timestamp,
  "cow_id" uuid,
  "worker_id" uuid,
  "sem_emb_id" uuid,
  "work_id" uuid,
  "written_by" uuid,
  "updated_at" timestamp,
  "locked_by" uuid,
  "locked_at" timestamp,
  "tenant_code" uuid
);

CREATE TABLE "pregnancy_history" (
  "pregnancy_id" uuid PRIMARY KEY,
  "record_date" timestamp,
  "cow_id" uuid,
  "ai_record_id" uuid,
  "is_pregnant" boolean,
  "remarks" varchar,
  "written_by" uuid,
  "updated_at" timestamp,
  "locked_by" uuid,
  "locked_at" timestamp,
  "tenant_code" uuid
);

CREATE TABLE "estrus_schedule" (
  "est_sche_id" uuid PRIMARY KEY,
  "est_sche_date" timestamp,
  "cow_id" uuid,
  "record_id" uuid,
  "work_id" uuid,
  "treatment_note" varchar,
  "planned_date" timestamp,
  "planned_note" varchar,
  "written_by" uuid,
  "updated_at" timestamp,
  "locked_by" uuid,
  "locked_at" timestamp,
  "tenant_code" uuid
);

CREATE TABLE "estrus_history" (
  "est_his_id" uuid PRIMARY KEY,
  "est_his_date" timestamp,
  "cow_id" uuid,
  "work_id" uuid,
  "next_estrus_date" timestamp,
  "remarks" varchar,
  "written_by" uuid,
  "updated_at" timestamp,
  "locked_by" uuid,
  "locked_at" timestamp,
  "tenant_code" uuid
);

CREATE TABLE "delivery_history" (
  "delivery_id" uuid PRIMARY KEY,
  "delivery_date" timestamp,
  "cow_id" uuid,
  "work_id" uuid,
  "calf_ear_tag" varchar,
  "sex" int,
  "remarks" varchar,
  "written_by" uuid,
  "updated_at" timestamp,
  "locked_by" uuid,
  "locked_at" timestamp,
  "tenant_code" uuid
);

COMMENT ON COLUMN "individuals"."cow_id" IS '個体ID';

COMMENT ON COLUMN "individuals"."ear_tag" IS '耳標';

COMMENT ON COLUMN "individuals"."sex" IS '性別';

COMMENT ON COLUMN "individuals"."nickname" IS '名号';

COMMENT ON COLUMN "individuals"."father_id" IS '父';

COMMENT ON COLUMN "individuals"."mother_id" IS '母';

COMMENT ON COLUMN "individuals"."birth_date" IS '生年月日';

COMMENT ON COLUMN "individuals"."remarks" IS '備考';

COMMENT ON COLUMN "individuals"."is_deceased" IS '死亡・転出';

COMMENT ON COLUMN "cow_status"."cow_id" IS '個体ID';

COMMENT ON COLUMN "cow_status"."parity" IS '産次';

COMMENT ON COLUMN "cow_status"."is_dry" IS '乾乳中';

COMMENT ON COLUMN "cow_status"."is_pregnant" IS '受胎';

COMMENT ON COLUMN "cow_status"."is_excluded" IS '除外フラグ（死亡・転出・対象外）';

COMMENT ON COLUMN "cow_status"."last_insemination_date" IS '最終受精日（受胎したらその日が入る、その前の授精で受胎しているケースもある）';

COMMENT ON COLUMN "cow_status"."last_ai_record_id" IS '最終授精記録ID（受胎したらそのIDが入る)';

COMMENT ON COLUMN "cow_status"."last_delivery_date" IS '最終分娩日';

COMMENT ON COLUMN "cow_status"."next_estrus_date" IS '次回発情予定日';

COMMENT ON COLUMN "cow_status"."bcs_score" IS 'BCS(最新の)';

COMMENT ON COLUMN "bcs_record"."bcs_score" IS 'BCS';

COMMENT ON COLUMN "workitems"."work_category" IS '作業区分';

COMMENT ON COLUMN "workitems"."work_id" IS 'ID';

COMMENT ON COLUMN "workitems"."work_name" IS '作業名';

COMMENT ON COLUMN "workerlist"."worker_id" IS '作業者ID';

COMMENT ON COLUMN "workerlist"."worker_name" IS '作業者名';

COMMENT ON COLUMN "semen_embryo_list"."sem_emb_id" IS 'ID';

COMMENT ON COLUMN "semen_embryo_list"."sem_emb_name" IS '精液名';

COMMENT ON COLUMN "semen_embryo_list"."stock_count" IS '在庫';

COMMENT ON COLUMN "semen_embryo_buy_history"."buy_id" IS '購入記録ID';

COMMENT ON COLUMN "aiet_history"."aihist_id" IS 'No';

COMMENT ON COLUMN "aiet_history"."insemination_date" IS '日';

COMMENT ON COLUMN "aiet_history"."cow_id" IS '個体ID';

COMMENT ON COLUMN "aiet_history"."worker_id" IS '作業者ID';

COMMENT ON COLUMN "aiet_history"."sem_emb_id" IS 'sem_emb_id';

COMMENT ON COLUMN "aiet_history"."work_id" IS 'workItemsID';

COMMENT ON COLUMN "pregnancy_history"."pregnancy_id" IS 'ID';

COMMENT ON COLUMN "pregnancy_history"."record_date" IS '日';

COMMENT ON COLUMN "pregnancy_history"."cow_id" IS '個体ID';

COMMENT ON COLUMN "pregnancy_history"."ai_record_id" IS 'AI/ET記録ID';

COMMENT ON COLUMN "pregnancy_history"."is_pregnant" IS '妊娠';

COMMENT ON COLUMN "pregnancy_history"."remarks" IS '備考';

COMMENT ON COLUMN "estrus_schedule"."est_sche_id" IS 'データID';

COMMENT ON COLUMN "estrus_schedule"."est_sche_date" IS '日';

COMMENT ON COLUMN "estrus_schedule"."cow_id" IS '個体ID';

COMMENT ON COLUMN "estrus_schedule"."record_id" IS '記録ID';

COMMENT ON COLUMN "estrus_schedule"."work_id" IS '作業ID';

COMMENT ON COLUMN "estrus_schedule"."treatment_note" IS '詳細';

COMMENT ON COLUMN "estrus_schedule"."planned_date" IS '予定';

COMMENT ON COLUMN "estrus_schedule"."planned_note" IS '次回作業';

COMMENT ON COLUMN "estrus_history"."est_his_id" IS 'ID';

COMMENT ON COLUMN "estrus_history"."est_his_date" IS '日';

COMMENT ON COLUMN "estrus_history"."cow_id" IS '個体ID';

COMMENT ON COLUMN "estrus_history"."work_id" IS '作業ID';

COMMENT ON COLUMN "estrus_history"."next_estrus_date" IS '次回注視日';

COMMENT ON COLUMN "estrus_history"."remarks" IS '備考';

COMMENT ON COLUMN "delivery_history"."delivery_id" IS 'ID';

COMMENT ON COLUMN "delivery_history"."delivery_date" IS '日';

COMMENT ON COLUMN "delivery_history"."cow_id" IS '個体ID';

COMMENT ON COLUMN "delivery_history"."work_id" IS '作業ID';

COMMENT ON COLUMN "delivery_history"."calf_ear_tag" IS '子牛耳票';

COMMENT ON COLUMN "delivery_history"."sex" IS '雌雄';

COMMENT ON COLUMN "delivery_history"."remarks" IS '備考';
