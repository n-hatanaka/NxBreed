using NxBreed.Shared.pregnancy_history;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncPregnancyHistories
{
    public class SyncPregnancyHistories : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, IPregnancyHistory
    {
        public override string ApiRoute => "PregnancyHistories";
    }
}
