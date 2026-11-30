using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NxBreed.Shared.bcs_records
{
    public interface IBcsRecordMgr : IBaseDataObjMgr<BcsRecord, Guid>
    {

    }

    public interface IsrvBcsRecordMgr : IsrvBaseDataObjMgr<BcsRecord, Guid>
    {

    }

    public class BcsRecordMgr : BaseDataObjMgr<BcsRecord, Guid>, IBcsRecordMgr, IsrvBcsRecordMgr
    {
        public BcsRecordMgr(IDbConnection db, Guid tenantCode, Guid currUserID)
            : base(db, tenantCode, currUserID)
        {

        }

        public override Guid _GenerateDataID()
        {
            return Guid.CreateVersion7();
        }
    }
}
