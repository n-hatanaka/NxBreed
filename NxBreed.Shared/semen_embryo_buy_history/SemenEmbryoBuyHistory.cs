using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace NxBreed.Shared.semen_embryo_buy_history
{
    public interface ISemenEmbryoBuyHistory : IBaseDataObj<Guid>
    {
        Guid BuyId { get; }

        DateTime? BuyDay { get; }

        Guid? SemEmbId { get; }

        string SemEmbName { get; }

        int? BuyCount { get; }

        Guid? WrittenBy { get; }

        string BuyDayText { get; }
    }

    [NxObjsMetaData(
        PrimaryTable = "semen_embryo_buy_history",
        PriTblPKColList = new[] { "buy_id", "tenant_code" },
        WorkPriTable = "semen_embryo_buy_history",

        NameCol = "sem_emb_name",
        IdCol = "buy_id",
        UpdatedAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.SemenEmbryoBuyHistory,
        RootName = ""
    )]
    public class SemenEmbryoBuyHistory
    : BaseDataObj<Guid>,
      ISemenEmbryoBuyHistory
    {
        public Guid BuyId => DataID;

        public DateTime? BuyDay =>
            GetRawNullableDateTime("buy_day");

        public Guid? SemEmbId =>
            GetRawNullableGuid("sem_emb_id");

        public string SemEmbName =>
            GetRawString("sem_emb_name");

        public int? BuyCount =>
            GetRawNullableInt("buy_count");

        public Guid? WrittenBy =>
            GetRawNullableGuid("written_by");

        public string BuyDayText =>
            BuyDay?.ToString("yyyy/MM/dd") ?? "-";


        private object? GetRaw(string colName)
        {
            if (_rawData is IDictionary<string, object?> dict &&
                dict.TryGetValue(colName, out var val))
            {
                return val;
            }
            return null;
        }

        private string GetRawString(string colName)
        {
            var val = GetRaw(colName);
            return val is null || val is DBNull ? string.Empty : Convert.ToString(val, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        private int? GetRawNullableInt(string colName)
        {
            var val = GetRaw(colName);
            if (val is null || val is DBNull) return null;
            if (val is int i) return i;
            if (int.TryParse(Convert.ToString(val, CultureInfo.InvariantCulture), out var parsed)) return parsed;
            return null;
        }

        private Guid? GetRawNullableGuid(string colName)
        {
            var val = GetRaw(colName);
            if (val is null || val is DBNull) return null;
            if (val is Guid g) return g == Guid.Empty ? null : g;
            if (Guid.TryParse(Convert.ToString(val, CultureInfo.InvariantCulture), out var parsed) && parsed != Guid.Empty)
                return parsed;
            return null;
        }

        private DateTime? GetRawNullableDateTime(string colName)
        {
            var val = GetRaw(colName);
            if (val is null || val is DBNull) return null;
            if (val is DateTime dt) return dt;
            if (DateTime.TryParse(Convert.ToString(val, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
                return parsed;
            return null;
        }
    }
}
