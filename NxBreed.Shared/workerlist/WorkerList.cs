using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.workerlist
{
    public interface IWorkerList : IBaseDataObj<Guid>
    {

    }

    [NxObjsMetaData(
        PrimaryTable = "workerlist",
        PriTblPKColList = new[] { "worker_id", "tenant_code" },
        WorkPriTable = "workerlist",

        NameCol = "worker_name",
        IdCol = "worker_id",
        UpdatedAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.OperatorList,
        RootName = "作業者リスト"
    )]
    public class WorkerList : BaseDataObj<Guid>, IWorkerList
    {
    }
}
