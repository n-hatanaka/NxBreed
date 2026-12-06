using System;
using System.Collections.Generic;
using System.Text;

namespace NxRebuild.shared
{
    [Flags]
    public enum NxDataType
    {
        root = 0,
        Folder = 1,
        Catalog = 2,

        Cow = 4,
        AietHistory = 8,
        bcs = 16,
        Delivery = 32,
        sem_emb_Master = 64,
        SemenEmbryoBuyHistory = 128,
        HeatVetSchedule = 256,//発情（Heat）＋ 診療（Vet / Veterinary）＋ 予定（Schedule）をそのまま表す
        HeatVetHistory =512,
        WorkList = 1024,
        OperatorList = 2048,
        PregnancyHistory = 4096



    }
}
