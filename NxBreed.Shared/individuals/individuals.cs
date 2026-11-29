using System;
using System.Collections.Generic;
using System.Text;
using NxRebuild.shared;

namespace NxBreed.Shared.individuals
{
    public interface IIndividuals : IBaseDataObj<Guid>
    {

    }
    [NxObjsMetaData(
        PrimaryTable = "individuals",
        PriTblPKColList = new[] {"cow_id", "tenant_code" },
        WorkPriTable = "individuals",

        NameCol = "nickname",
        IdCol = "cow_id",
        UpdateAtCol = "updated_at",
        LockedAtCol = "locked_at",
        LockedByCol = "locked_by",
        TenantCodeCol = "tenant_code",

        LockTimeOutSec = 600,

        DataType = NxDataType.Cow,
        RootName = "個体情報"
     )]
    public class Individuals : BaseDataObj<Guid>, IIndividuals
    {
    }
}
