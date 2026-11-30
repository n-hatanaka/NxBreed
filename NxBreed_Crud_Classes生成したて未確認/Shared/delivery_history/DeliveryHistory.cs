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

        NameCol = "delivery_date",
        IdCol = "delivery_id",
        UpdateAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.Cow,
        RootName = "分娩履歴"
    )]
    public class DeliveryHistory : BaseDataObj<Guid>, IDeliveryHistory
    {
    }
}
