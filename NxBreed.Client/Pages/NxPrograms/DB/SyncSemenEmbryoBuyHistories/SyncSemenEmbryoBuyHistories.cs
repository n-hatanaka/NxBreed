using System.Globalization;
using NxBreed.Shared.semen_embryo_buy_history;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncSemenEmbryoBuyHistories
{
    public class SyncSemenEmbryoBuyHistories : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, ISemenEmbryoBuyHistory
    {
        public override string ApiRoute => "SemenEmbryoBuyHistories";

        public Guid BuyId => DataID;

        public DateTime? BuyDay => GetRawNullableDateTime("buy_day");

        public Guid? SemEmbId => GetRawNullableGuid("sem_emb_id");

        public string SemEmbName => GetRawString("sem_emb_name");

        public int? BuyCount => GetRawNullableInt("buy_count");

        public Guid? WrittenBy => GetRawNullableGuid("written_by");

        public string BuyDayText => BuyDay?.ToString("yyyy/MM/dd") ?? "-";

        private object? GetRaw(string colName)
        {
            if (DataObj?._rawData is IDictionary<string, object?> dict &&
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