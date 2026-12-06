using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NxBreed.Shared.semen_embryo_buy_history
{
    public interface ISemenEmbryoBuyHistoryMgr : IBaseDataObjMgr<SemenEmbryoBuyHistory, Guid>
    {

    }

    public interface IsrvSemenEmbryoBuyHistoryMgr : IsrvBaseDataObjMgr<SemenEmbryoBuyHistory, Guid>
    {

    }

    public class SemenEmbryoBuyHistoryMgr : BaseDataObjMgr<SemenEmbryoBuyHistory, Guid>, ISemenEmbryoBuyHistoryMgr, IsrvSemenEmbryoBuyHistoryMgr
    {
        public SemenEmbryoBuyHistoryMgr(IDbConnection db, Guid tenantCode, Guid currUserID)
            : base(db, tenantCode, currUserID)
        {

        }

        public override Guid _GenerateDataID()
        {
            return Guid.CreateVersion7();
        }
    }
}
