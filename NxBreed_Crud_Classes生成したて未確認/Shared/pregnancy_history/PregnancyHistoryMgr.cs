using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NxBreed.Shared.pregnancy_history
{
    public interface IPregnancyHistoryMgr : IBaseDataObjMgr<PregnancyHistory, Guid>
    {

    }

    public interface IsrvPregnancyHistoryMgr : IsrvBaseDataObjMgr<PregnancyHistory, Guid>
    {

    }

    public class PregnancyHistoryMgr : BaseDataObjMgr<PregnancyHistory, Guid>, IPregnancyHistoryMgr, IsrvPregnancyHistoryMgr
    {
        public PregnancyHistoryMgr(IDbConnection db, Guid tenantCode, Guid currUserID)
            : base(db, tenantCode, currUserID)
        {

        }

        public override Guid _GenerateDataID()
        {
            return Guid.CreateVersion7();
        }
    }
}
