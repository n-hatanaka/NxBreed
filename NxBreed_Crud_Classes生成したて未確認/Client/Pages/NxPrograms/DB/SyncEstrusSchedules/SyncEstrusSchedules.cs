using NxBreed.Shared.estrus_schedule;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncEstrusSchedules
{
    public class SyncEstrusSchedules : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, IEstrusSchedule
    {
        public override string ApiRoute => "EstrusSchedules";
    }
}
