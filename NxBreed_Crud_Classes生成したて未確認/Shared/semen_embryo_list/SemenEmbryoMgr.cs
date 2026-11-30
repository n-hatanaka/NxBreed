using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NxBreed.Shared.semen_embryo_list
{
    public interface ISemenEmbryoMgr : IBaseDataObjMgr<SemenEmbryoList, Guid>
    {

    }

    public interface IsrvSemenEmbryoMgr : IsrvBaseDataObjMgr<SemenEmbryoList, Guid>
    {

    }

    public class SemenEmbryoMgr : BaseDataObjMgr<SemenEmbryoList, Guid>, ISemenEmbryoMgr, IsrvSemenEmbryoMgr
    {
        public SemenEmbryoMgr(IDbConnection db, Guid tenantCode, Guid currUserID)
            : base(db, tenantCode, currUserID)
        {

        }

        public override Guid _GenerateDataID()
        {
            return Guid.CreateVersion7();
        }
    }
}
