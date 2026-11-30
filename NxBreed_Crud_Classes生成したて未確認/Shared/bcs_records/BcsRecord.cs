using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.bcs_records
{
    public interface IBcsRecord : IBaseDataObj<Guid>
    {

    }

    [NxObjsMetaData(
        PrimaryTable = "bcs_record",
        PriTblPKColList = new[] { "bcs_rec_id", "tenant_code" },
        WorkPriTable = "bcs_record",

        NameCol = "record_date",
        IdCol = "bcs_rec_id",
        UpdateAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.Cow,
        RootName = "BCS記録"
    )]
    public class BcsRecord : BaseDataObj<Guid>, IBcsRecord
    {
    }
}
