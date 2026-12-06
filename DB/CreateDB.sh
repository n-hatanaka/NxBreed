#!/bin/bash

# --- 設定項目 ---
PGUSER="akino_user"
PGPASSWORD="your_password"
PGHOST="192.168.12.145"
PGPORT="5432"
DBNAME="nx_breed"
CONTAINER_NAME="postgres_srv"
IMPORT_CSV="./個体情報.csv"

cd "$(dirname "$0")"

export PGPASSWORD=$PGPASSWORD

echo "--- 1. 初期化 (postgres DB経由) ---"
docker exec -e PGPASSWORD=$PGPASSWORD $CONTAINER_NAME psql -U $PGUSER -d postgres -c "DROP DATABASE IF EXISTS $DBNAME;"
docker exec -e PGPASSWORD=$PGPASSWORD $CONTAINER_NAME psql -U $PGUSER -d postgres -c "CREATE DATABASE $DBNAME ENCODING 'UTF8';"

echo "--- 2. スキーマ流し込み ---"
# NAS上のファイルをコンテナのpsqlへ
docker exec -i -e PGPASSWORD=$PGPASSWORD $CONTAINER_NAME psql -U $PGUSER -d $DBNAME < "Tables.sql"

echo "--- 3. 個体情報 力業インサート ---"
set -e
export DOCKER_CONFIG=/tmp/docker_cfg
mkdir -p "$DOCKER_CONFIG"

echo "--- 3. 個体情報 力業インサート ---"

# 1. 通常テーブルとして作成（セッション跨ぎでも消えないようにする）
docker exec -i -e PGPASSWORD=$PGPASSWORD $CONTAINER_NAME psql -v ON_ERROR_STOP=1 -U $PGUSER -d $DBNAME <<'EOF'
DROP TABLE IF EXISTS tmp_individuals;
CREATE TABLE tmp_individuals (
  legacy_no   varchar,
  ear_tag     varchar,
  sex         varchar,
  nickname    varchar,
  father_raw  varchar,
  mother_raw  varchar,
  birth_date  varchar,
  remarks     varchar,
  is_deceased varchar
);
EOF

# 2. CSVを流し込む
sed '/^[[:space:]]*$/d' "$IMPORT_CSV" | \
docker exec -i -e PGPASSWORD=$PGPASSWORD $CONTAINER_NAME psql -v ON_ERROR_STOP=1 -U $PGUSER -d $DBNAME \
  -c "\copy tmp_individuals FROM STDIN WITH (FORMAT csv, HEADER false)"

# 3. 本番 individuals へ投入＆父母を紐づけ＆後片付け
docker exec -i -e PGPASSWORD=$PGPASSWORD $CONTAINER_NAME psql -v ON_ERROR_STOP=1 -U $PGUSER -d $DBNAME <<'EOF'
DELETE FROM tmp_individuals WHERE COALESCE(trim(ear_tag), '') = '';

INSERT INTO "individuals" (
  "cow_id", "ear_tag", "sex", "nickname", "father_id", "mother_id",
  "birth_date", "remarks", "is_deceased", "updated_at", "locked_by", "locked_at", "tenant_code"
)
SELECT
  gen_random_uuid(),
  NULLIF(trim(ear_tag), ''),
  COALESCE(NULLIF(trim(sex), '')::int, 0),
  NULLIF(trim(nickname), ''),
  NULL,
  NULL,
  NULLIF(trim(birth_date), '')::timestamp,
  remarks,
  COALESCE(NULLIF(trim(is_deceased), ''), '0') = '1',
  NULLIF(trim(birth_date), '')::timestamp,
  NULL,
  NULL,
  '00000000-0001-7000-8000-000000000000'::uuid
FROM tmp_individuals;

UPDATE "individuals" AS child
SET "father_id" = parent_f."cow_id"
FROM tmp_individuals AS raw
JOIN "individuals" AS child_match
  ON trim(raw.ear_tag) = child_match."ear_tag"
JOIN "individuals" AS parent_f
  ON trim(raw.father_raw) = parent_f."ear_tag"
WHERE child."cow_id" = child_match."cow_id"
  AND raw.father_raw IS NOT NULL
  AND trim(raw.father_raw) <> '';

UPDATE "individuals" AS child
SET "mother_id" = parent_m."cow_id"
FROM tmp_individuals AS raw
JOIN "individuals" AS child_match
  ON trim(raw.ear_tag) = child_match."ear_tag"
JOIN "individuals" AS parent_m
  ON trim(raw.mother_raw) = parent_m."ear_tag"
WHERE child."cow_id" = child_match."cow_id"
  AND raw.mother_raw IS NOT NULL
  AND trim(raw.mother_raw) <> '';

DROP TABLE IF EXISTS tmp_individuals;
EOF

echo "--- 4. 構築完了 ---"