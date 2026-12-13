using NxBreed.Shared.semen_embryo_list;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using NxBreed.Shared.semen_embryo_list;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncSemenEmbryoList
{
    public class SyncSemenEmbryoList : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, ISemenEmbryoList
    {
        public override string ApiRoute => "SemenEmbryoList";
        public int StockCount => ((SemenEmbryoList)_dataObj).StockCount;
    }
}
