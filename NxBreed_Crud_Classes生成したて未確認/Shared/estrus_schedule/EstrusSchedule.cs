using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.estrus_schedule
{
    public interface IEstrusSchedule : IBaseDataObj<Guid>
    {

    }

    [NxObjsMetaData(
        PrimaryTable = "estrus_schedule",
        PriTblPKColList = new[] { "est_sche_id", "tenant_code" },
        WorkPriTable = "estrus_schedule",

        NameCol = "est_sche_date",
        IdCol = "est_sche_id",
        UpdateAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.Cow,
        RootName = "発情診療予定"
    )]
    public class EstrusSchedule : BaseDataObj<Guid>, IEstrusSchedule
    {
    }
}
