#!/bin/bash

# --- 設定項目 ---
PGUSER="akino_user"
PGPASSWORD="your_password"
PGHOST="192.168.12.145"
PGPORT="5432"
DBNAME="nx_breed"
CONTAINER_NAME="postgres_srv"

cd "$(dirname "$0")"

export PGPASSWORD=$PGPASSWORD

echo "--- 1. 初期化 (postgres DB経由) ---"
docker exec -e PGPASSWORD=$PGPASSWORD $CONTAINER_NAME psql -U $PGUSER -d postgres -c "DROP DATABASE IF EXISTS $DBNAME;"
docker exec -e PGPASSWORD=$PGPASSWORD $CONTAINER_NAME psql -U $PGUSER -d postgres -c "CREATE DATABASE $DBNAME ENCODING 'UTF8';"

echo "--- 2. スキーマ流し込み ---"
# NAS上のファイルをコンテナのpsqlへ
docker exec -i -e PGPASSWORD=$PGPASSWORD $CONTAINER_NAME psql -U $PGUSER -d $DBNAME < "Tables.sql"

echo "--- 3. 構築完了 ---"