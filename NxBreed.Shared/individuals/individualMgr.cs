using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NxBreed.Shared.individuals
{
    public interface IindividualMgr : IBaseDataObjMgr<Individuals, Guid>
    {

    }
    public interface IsrvindividualMgr : IsrvBaseDataObjMgr<Individuals, Guid>
    {

    }
    public class IndividualMgr : BaseDataObjMgr<Individuals, Guid>, IindividualMgr, IsrvindividualMgr
    {
        public IndividualMgr(IDbConnection db, Guid tenantCode, Guid currUserID)
                        : base(db, tenantCode, currUserID)
        {

        }

        public override Guid _GenerateDataID()
        {
            return Guid.CreateVersion7();
        }
    }
}
