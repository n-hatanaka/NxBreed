using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.estrus_history
{
    public interface IEstrusHistory : IBaseDataObj<Guid>
    {

    }

    [NxObjsMetaData(
        PrimaryTable = "estrus_history",
        PriTblPKColList = new[] { "est_his_id", "tenant_code" },
        WorkPriTable = "estrus_history",

        NameCol = "est_his_date",
        IdCol = "est_his_id",
        UpdateAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.Cow,
        RootName = "発情診療履歴"
    )]
    public class EstrusHistory : BaseDataObj<Guid>, IEstrusHistory
    {
    }
}
