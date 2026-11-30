using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NxBreed.Shared.workitems
{
    public interface IWorkItemMgr : IBaseDataObjMgr<WorkItems, Guid>
    {

    }

    public interface IsrvWorkItemMgr : IsrvBaseDataObjMgr<WorkItems, Guid>
    {

    }

    public class WorkItemMgr : BaseDataObjMgr<WorkItems, Guid>, IWorkItemMgr, IsrvWorkItemMgr
    {
        public WorkItemMgr(IDbConnection db, Guid tenantCode, Guid currUserID)
            : base(db, tenantCode, currUserID)
        {

        }

        public override Guid _GenerateDataID()
        {
            return Guid.CreateVersion7();
        }
    }
}
