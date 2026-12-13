using System.Globalization;
using NxBreed.Shared.individuals;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncIndividuals
{

    public class SyncIndividuals : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, IIndividuals
    {
        public override string ApiRoute => "Individuals";

        public Guid CowId => DataID;

        public string EarTag => ((Individuals)_dataObj).EarTag;

        public int Sex => ((Individuals)_dataObj).Sex;

        public string Nickname => ((Individuals)_dataObj).Nickname;

        public Guid? FatherId => ((Individuals)_dataObj).FatherId;

        public Guid? MotherId => ((Individuals)_dataObj).MotherId;

        public DateTime? BirthDate => ((Individuals)_dataObj).BirthDate;

        public string BirthDateText => ((Individuals)_dataObj).BirthDateText;

        public string Remarks => ((Individuals)_dataObj).Remarks;

        public bool IsDeceased => ((Individuals)_dataObj).IsDeceased;

        // 必要であれば画面表示用の整形プロパティもここに置ける
        public string SexLabel => ((Individuals)_dataObj).SexLabel;

    }
}