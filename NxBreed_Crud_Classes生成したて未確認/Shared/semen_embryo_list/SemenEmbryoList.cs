using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.semen_embryo_list
{
    public interface ISemenEmbryoList : IBaseDataObj<Guid>
    {

    }

    [NxObjsMetaData(
        PrimaryTable = "semen_embryo_list",
        PriTblPKColList = new[] { "sem_emb_id", "tenant_code" },
        WorkPriTable = "semen_embryo_list",

        NameCol = "sem_emb_name",
        IdCol = "sem_emb_id",
        UpdateAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.Master,
        RootName = "精液・受精卵リスト"
    )]
    public class SemenEmbryoList : BaseDataObj<Guid>, ISemenEmbryoList
    {
    }
}
