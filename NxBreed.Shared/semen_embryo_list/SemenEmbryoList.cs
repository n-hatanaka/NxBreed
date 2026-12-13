using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.semen_embryo_list
{
    public interface ISemenEmbryoList : IBaseDataObj<Guid>
    {
        int StockCount { get; }
    }

    [NxObjsMetaData(
        PrimaryTable = "semen_embryo_list",
        PriTblPKColList = new[] { "sem_emb_id", "tenant_code" },
        WorkPriTable = "semen_embryo_list",

        NameCol = "sem_emb_name",
        IdCol = "sem_emb_id",
        UpdatedAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.sem_emb_Master,
        RootName = ""
    )]
    public class SemenEmbryoList : BaseDataObj<Guid>, ISemenEmbryoList
    {

        public int StockCount =>
            _rawData.TryGetValue("stock_count", out var value)
                ? int.Parse(value?.ToString() ?? "0")
                : 0;
    }
}
