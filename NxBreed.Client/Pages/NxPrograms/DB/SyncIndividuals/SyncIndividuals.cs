using System.Globalization;
using NxBreed.Shared.individuals;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncIndividuals
{
    public class SyncIndividuals : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, IIndividuals
    {
        public override string ApiRoute => "Individuals";

        public Guid CowId => DataID;

        public string EarTag => GetRawString("ear_tag");

        public int? Sex => GetRawNullableInt("sex");

        public string Nickname => GetRawString("nickname");

        public Guid? FatherId => GetRawNullableGuid("father_id");

        public Guid? MotherId => GetRawNullableGuid("mother_id");

        public DateTime? BirthDate => GetRawNullableDateTime("birth_date");

        public string Remarks => GetRawString("remarks");

        public bool IsDeceased => GetRawBool("is_deceased");

        // 必要であれば画面表示用の整形プロパティもここに置ける
        public string SexLabel => Sex switch
        {
            1 => "メス",
            2 => "オス",
            _ => "未設定"
        };

        public string BirthDateText => BirthDate?.ToString("yyyy/MM/dd") ?? "-";

        private object? GetRaw(string colName)
        {
            // Base._rawdata の実際の構造に合わせてここを調整
            // 例: Base._rawdata が IDictionary<string, object?> の場合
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

        private bool GetRawBool(string colName)
        {
            var val = GetRaw(colName);
            if (val is null || val is DBNull) return false;
            if (val is bool b) return b;
            if (val is int i) return i != 0;
            if (val is long l) return l != 0;
            if (bool.TryParse(Convert.ToString(val, CultureInfo.InvariantCulture), out var parsed)) return parsed;
            return false;
        }
    }
}