using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.semen_embryo_buy_history
{
    public interface ISemenEmbryoBuyHistory : IBaseDataObj<Guid>
    {

    }

    [NxObjsMetaData(
        PrimaryTable = "semen_embryo_buy_history",
        PriTblPKColList = new[] { "buy_id", "tenant_code" },
        WorkPriTable = "semen_embryo_buy_history",

        NameCol = "",
        IdCol = "buy_id",
        UpdatedAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.SemenEmbryoBuyHistory,
        RootName = "精液・受精卵購入履歴"
    )]
    public class SemenEmbryoBuyHistory : BaseDataObj<Guid>, ISemenEmbryoBuyHistory
    {
    }
}
