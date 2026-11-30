using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.pregnancy_history
{
    public interface IPregnancyHistory : IBaseDataObj<Guid>
    {

    }

    [NxObjsMetaData(
        PrimaryTable = "pregnancy_history",
        PriTblPKColList = new[] { "pregnancy_id", "tenant_code" },
        WorkPriTable = "pregnancy_history",

        NameCol = "record_date",
        IdCol = "pregnancy_id",
        UpdateAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.Cow,
        RootName = "妊娠鑑定記録"
    )]
    public class PregnancyHistory : BaseDataObj<Guid>, IPregnancyHistory
    {
    }
}
