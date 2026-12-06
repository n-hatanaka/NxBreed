using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NxBreed.Shared.workerlist
{
    public interface IWorkerMgr : IBaseDataObjMgr<WorkerList, Guid>
    {

    }

    public interface IsrvWorkerMgr : IsrvBaseDataObjMgr<WorkerList, Guid>
    {

    }

    public class WorkerMgr : BaseDataObjMgr<WorkerList, Guid>, IWorkerMgr, IsrvWorkerMgr
    {
        public WorkerMgr(IDbConnection db, Guid tenantCode, Guid currUserID)
            : base(db, tenantCode, currUserID)
        {

        }

        public override Guid _GenerateDataID()
        {
            return Guid.CreateVersion7();
        }
    }
}
