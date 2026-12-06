using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.delivery_history
{
    public interface IDeliveryHistory : IBaseDataObj<Guid>
    {

    }

    [NxObjsMetaData(
        PrimaryTable = "delivery_history",
        PriTblPKColList = new[] { "delivery_id", "tenant_code" },
        WorkPriTable = "delivery_history",

        NameCol = "",
        IdCol = "delivery_id",
        UpdatedAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.Delivery,
        RootName = "分娩履歴"
    )]
    public class DeliveryHistory : BaseDataObj<Guid>, IDeliveryHistory
    {
    }
}
