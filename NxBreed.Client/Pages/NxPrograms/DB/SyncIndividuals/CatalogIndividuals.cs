using NxBreed.Client.Pages.NxPrograms.DB.SyncIndividuals;
using NxRebuild.shared;
using System.ComponentModel.DataAnnotations;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncIndividuals
{
    // <summary>
    // カタログ個体のデータを表すクラス
    // ドロップダウンリストなどの選択項目のために使用する。
    // 書き込みなどのメソッドは呼び出してはいけない。
    // 
    // </summary>
    public class CatalogIndividuals : SyncIndividuals
    {
        public bool IsCatalogItem => DataType == NxDataType.Catalog;
    }
}