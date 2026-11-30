using NxBreed.Shared.bcs_records;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncBcsRecords
{
    public class SyncBcsRecords : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, IBcsRecord
    {
        public override string ApiRoute => "BcsRecords";
    }
}
