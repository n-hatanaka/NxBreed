using System.Globalization;
using NxBreed.Shared.semen_embryo_buy_history;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncSemenEmbryoBuyHistories
{
    public class SyncSemenEmbryoBuyHistories
        : SyncBaseDataObj<Guid>,
          IBaseDataObj<Guid>,
          ISemenEmbryoBuyHistory
    {
        public override string ApiRoute
            => "SemenEmbryoBuyHistories";

        public Guid BuyId
            => ((ISemenEmbryoBuyHistory)DataObj!).BuyId;

        public DateTime? BuyDay
            => ((ISemenEmbryoBuyHistory)DataObj!).BuyDay;

        public Guid? SemEmbId
            => ((ISemenEmbryoBuyHistory)DataObj!).SemEmbId;

        public string SemEmbName
            => ((ISemenEmbryoBuyHistory)DataObj!).SemEmbName;

        public int? BuyCount
            => ((ISemenEmbryoBuyHistory)DataObj!).BuyCount;

        public Guid? WrittenBy
            => ((ISemenEmbryoBuyHistory)DataObj!).WrittenBy;

        public string BuyDayText
            => ((ISemenEmbryoBuyHistory)DataObj!).BuyDayText;
    }
}