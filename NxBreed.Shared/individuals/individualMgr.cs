using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NxBreed.Shared.individuals
{
    public interface IindividualMgr : IBaseDataObjMgr<Individuals, Guid>
    {

    }
    public interface IsrvindividualMgr : IsrvBaseDataObjMgr<Individuals, Guid>
    {

    }
    public class IndividualMgr : BaseDataObjMgr<Individuals, Guid>, IindividualMgr, IsrvindividualMgr
    {
        public IndividualMgr(IDbConnection db, Guid tenantCode, Guid currUserID)
                        : base(db, tenantCode, currUserID)
        {

        }

        public override Guid _GenerateDataID()
        {
            return Guid.CreateVersion7();
        }

        //デフォルトで生年月日降順、淘汰済みフラグ昇順でソートする
        public override string _BuildSql(RecordQuery? q)
        {
            var sql = base._BuildSql(q);
            // すでにORDER BYがあれば何もしない
            if (sql.Contains("ORDER BY", StringComparison.OrdinalIgnoreCase)) return sql;

            const string order = @" ORDER BY ""is_deceased"" ASC, ""birth_date"" DESC";

            // LIMIT/OFFSET があるなら、その手前に差し込む
            var limitIndex = sql.IndexOf(" LIMIT ", StringComparison.OrdinalIgnoreCase);
            
            sql= limitIndex >= 0
                ? sql.Insert(limitIndex, order)
                : sql + order;

            return sql;
        }
        public override string _BuildCountSql(RecordQuery? q)
        {
            var sql = base._BuildCountSql(q);

            // サブクエリ包み(cnt_sub)の場合は、中のORDER BYは有効なので触らない
            if (sql.Contains("cnt_sub", StringComparison.OrdinalIgnoreCase)) return sql;

            // 件数取得に並び順は不要。COUNT(*) と ORDER BY は併用できないので末尾を切る
            var i = sql.LastIndexOf(" ORDER BY ", StringComparison.OrdinalIgnoreCase);
            return i >= 0 ? sql[..i] : sql;
        }
    }


}
