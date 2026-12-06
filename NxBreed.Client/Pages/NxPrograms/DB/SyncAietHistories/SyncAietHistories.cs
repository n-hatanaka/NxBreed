using MudBlazor;
using NxBreed.Client.Pages.NxPrograms.DB.SyncAietHistories;
using NxBreed.Shared.aiet_history;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using SQLitePCL;
using System.Data.Common;
using System.Globalization;
using static MudBlazor.CategoryTypes;
using static System.Net.WebRequestMethods;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncAietHistories
{
    public class SyncAietHistories : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, IAietHistory
    {
        public override string ApiRoute => "AietHistories";

        public Guid AihistId => DataID;

        public DateTime? InseminationDate => GetRawNullableDateTime("insemination_date");

        public Guid? CowId => GetRawNullableGuid("cow_id");

        public Guid? WorkerId => GetRawNullableGuid("worker_id");

        public Guid? SemEmbId => GetRawNullableGuid("sem_emb_id");

        public Guid? WorkId => GetRawNullableGuid("work_id");

        public Guid? WrittenBy => GetRawNullableGuid("written_by");

        public string InseminationDateText => InseminationDate?.ToString("yyyy/MM/dd") ?? "-";

        private object? GetRaw(string colName)
        {
            if (DataObj?._rawData is IDictionary<string, object?> dict &&
                dict.TryGetValue(colName, out var val))
            {
                return val;
            }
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

