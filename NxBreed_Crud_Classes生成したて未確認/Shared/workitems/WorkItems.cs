using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.workitems
{
    public interface IWorkItems : IBaseDataObj<Guid>
    {

    }

    [NxObjsMetaData(
        PrimaryTable = "workitems",
        PriTblPKColList = new[] { "work_id", "tenant_code" },
        WorkPriTable = "workitems",

        NameCol = "work_name",
        IdCol = "work_id",
        UpdateAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.Master,
        RootName = "作業リスト"
    )]
    public class WorkItems : BaseDataObj<Guid>, IWorkItems
    {
    }
}
