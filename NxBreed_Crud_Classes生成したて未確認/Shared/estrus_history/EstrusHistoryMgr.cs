using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NxBreed.Shared.estrus_history
{
    public interface IEstrusHistoryMgr : IBaseDataObjMgr<EstrusHistory, Guid>
    {

    }

    public interface IsrvEstrusHistoryMgr : IsrvBaseDataObjMgr<EstrusHistory, Guid>
    {

    }

    public class EstrusHistoryMgr : BaseDataObjMgr<EstrusHistory, Guid>, IEstrusHistoryMgr, IsrvEstrusHistoryMgr
    {
        public EstrusHistoryMgr(IDbConnection db, Guid tenantCode, Guid currUserID)
            : base(db, tenantCode, currUserID)
        {

        }

        public override Guid _GenerateDataID()
        {
            return Guid.CreateVersion7();
        }
    }
}
