using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NxBreed.Shared.aiet_history
{
    public interface IAietHistoryMgr : IBaseDataObjMgr<AietHistory, Guid>
    {

    }

    public interface IsrvAietHistoryMgr : IsrvBaseDataObjMgr<AietHistory, Guid>
    {

    }

    public class AietHistoryMgr : BaseDataObjMgr<AietHistory, Guid>, IAietHistoryMgr, IsrvAietHistoryMgr
    {
        public AietHistoryMgr(IDbConnection db, Guid tenantCode, Guid currUserID)
            : base(db, tenantCode, currUserID)
        {

        }

        public override Guid _GenerateDataID()
        {
            return Guid.CreateVersion7();
        }
    }
}
