using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.aiet_history
{
    public interface IAietHistory : IBaseDataObj<Guid>
    {

    }

    [NxObjsMetaData(
        PrimaryTable = "aiet_history",
        PriTblPKColList = new[] { "aihist_id", "tenant_code" },
        WorkPriTable = "aiet_history",

        NameCol = "",
        IdCol = "aihist_id",
        UpdatedAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.AietHistory,
        RootName = "AI・ET履歴"
    )]
    public class AietHistory : BaseDataObj<Guid>, IAietHistory
    {
    }
}
