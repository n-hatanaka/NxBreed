using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.individuals
{
    public interface IIndividuals : IBaseDataObj<Guid>
    {
        string EarTag { get;  }

        int Sex { get;  }

        string SexLabel { get; }

        DateTime? BirthDate { get;  }

        string BirthDateText { get; }

        Guid? FatherId { get;  }

        Guid? MotherId { get;  }

        string Remarks { get;  }

        string Nickname { get;  }

        bool IsDeceased { get;  }
    }

    [NxObjsMetaData(
        PrimaryTable = "individuals",
        PriTblPKColList = new[] {"cow_id", "tenant_code" },
        WorkPriTable = "individuals",

        NameCol = "",
        IdCol = "cow_id",
        UpdatedAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.Cow,
        RootName = ""
     )]
    public class Individuals : BaseDataObj<Guid>, IIndividuals
    {
        public string EarTag =>
            _rawData.TryGetValue("ear_tag", out var value)
                ? value?.ToString() ?? ""
                : "";

        public int Sex =>
            _rawData.TryGetValue("sex", out var value)
                ? Convert.ToInt32(value)
                : 0;

        public string SexLabel =>
            Sex switch
            {
                1 => "雄",
                2 => "雌",
                _ => "-"
            };

        public DateTime? BirthDate =>
            _rawData.TryGetValue("birth_date", out var value)
                ? (DateTime?)value
                : null;

        public string BirthDateText =>
            BirthDate?.ToString("yyyy/MM/dd") ?? "-";

        public Guid? FatherId =>
            _rawData.TryGetValue("father_id", out var value)
                ? (Guid?)value
                : null;

        public Guid? MotherId =>
            _rawData.TryGetValue("mother_id", out var value)
                ? (Guid?)value
                : null;

        public string Remarks =>
            _rawData.TryGetValue("remarks", out var value)
                ? value?.ToString() ?? ""
                : "";

        public string Nickname =>
            _rawData.TryGetValue("nickname", out var value)
                ? value?.ToString() ?? ""
                : "";

        public bool IsDeceased =>
            _rawData.TryGetValue("is_deceased", out var value)
                && Convert.ToBoolean(value);
    }
}
