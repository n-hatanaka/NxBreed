using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NxBreed.Shared.estrus_schedule
{
    public interface IEstrusScheduleMgr : IBaseDataObjMgr<EstrusSchedule, Guid>
    {

    }

    public interface IsrvEstrusScheduleMgr : IsrvBaseDataObjMgr<EstrusSchedule, Guid>
    {

    }

    public class EstrusScheduleMgr : BaseDataObjMgr<EstrusSchedule, Guid>, IEstrusScheduleMgr, IsrvEstrusScheduleMgr
    {
        public EstrusScheduleMgr(IDbConnection db, Guid tenantCode, Guid currUserID)
            : base(db, tenantCode, currUserID)
        {

        }

        public override Guid _GenerateDataID()
        {
            return Guid.CreateVersion7();
        }
    }
}
