using NxRebuild.shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NxBreed.Shared.delivery_history
{
    public interface IDeliveryHistoryMgr : IBaseDataObjMgr<DeliveryHistory, Guid>
    {

    }

    public interface IsrvDeliveryHistoryMgr : IsrvBaseDataObjMgr<DeliveryHistory, Guid>
    {

    }

    public class DeliveryHistoryMgr : BaseDataObjMgr<DeliveryHistory, Guid>, IDeliveryHistoryMgr, IsrvDeliveryHistoryMgr
    {
        public DeliveryHistoryMgr(IDbConnection db, Guid tenantCode, Guid currUserID)
            : base(db, tenantCode, currUserID)
        {

        }

        public override Guid _GenerateDataID()
        {
            return Guid.CreateVersion7();
        }
    }
}
