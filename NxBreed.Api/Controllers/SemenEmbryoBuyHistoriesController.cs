using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NxBreed.Shared.semen_embryo_buy_history;
using NxBreed.Shared.semen_embryo_list;
using NxRebuild.Api.Controllers;
using NxRebuild.Api.Models;
using NxRebuild.Api.Schema;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Api.Controllers
{
    [ApiController]
    [Route("SemenEmbryoBuyHistories")]
    public class SemenEmbryoBuyHistoriesController : NxDataController<SemenEmbryoBuyHistory, Guid>
    {
        public SemenEmbryoBuyHistoriesController(
            IConfiguration config,
            UserManager<ApplicationUser> userManager,
            IDatabaseSchemaProvider schemaProvider)
            : base(config, userManager, schemaProvider)
        {

        }

        protected override IsrvBaseDataObjMgr<SemenEmbryoBuyHistory, Guid> CreateMgrInstance(Guid userId)
        {
            return new SemenEmbryoBuyHistoryMgr(_db, _tenantCode, userId);
        }

        private int _prevBuyCount = 0;

        //保存時、在庫レコードを作成する
        //ここではトランザクション中の行ロックに排他制御を委ね、自前のロックは行わない
        protected override async Task<NxOperationResult<Guid>>
        BeforeSaveProcess(
            IBaseDataObj<Guid> obj,
            List<TableJson> workingRaw,
            IDbTransaction tran)
        {
            var row = workingRaw
                .First(x => x.Table == "semen_embryo_buy_history")
                .Rows.First();
            
            _prevBuyCount = row.TryGetValue("buy_count", out var buyCount) && buyCount != null
                ? Convert.ToInt32(buyCount)
                : 0;

            var semEmbId =
                row.TryGetValue("sem_emb_id", out var id)
                    ? id?.ToString()
                    : null;

            if (semEmbId == "FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF")
            {
                var newId = Guid.NewGuid();

                await _db.ExecuteAsync(
                    """
                    INSERT INTO semen_embryo_list
                    (
                        sem_emb_id,
                        sem_emb_name,
                        stock_count,
                        tenant_code,
                        updated_at
                    )
                    VALUES
                    (
                        @Id,
                        @Name,
                        0,
                        @TenantCode,
                        @Now
                    )
                    """,
                    new
                    {
                        Id = newId,
                        Name = row["sem_emb_name"],
                        TenantCode = _tenantCode,
                        Now = DateTime.UtcNow
                    },
                    tran);

                row["sem_emb_id"] = newId;
            }

            return new NxOperationResult<Guid>();
        }

        //保存時、在庫数の更新を行う
        protected override async Task<NxOperationResult<Guid>>
            AfterSaveProcess(
                IBaseDataObj<Guid> obj,
                List<TableJson> workingRaw,
                IDbTransaction tran)
        {
            var buy = (SemenEmbryoBuyHistory)obj;

            var affectedRows =
                await _db.ExecuteAsync(
                    """
                    UPDATE semen_embryo_list
                    SET stock_count = stock_count + (@BuyCount - @PrevValue),
                        updated_at = @Now
                    WHERE sem_emb_id = @SemEmbId
                    AND tenant_code = @TenantCode
                    """,
                    new
                    {
                        BuyCount = buy.BuyCount ?? 0,
                        PrevValue = _prevBuyCount,
                        SemEmbId = buy.SemEmbId,
                        TenantCode = _tenantCode,
                        Now = DateTime.UtcNow 
                    },
                    tran);

            if (affectedRows != 1)
            {
                return new NxOperationResult<Guid>
                {
                    OperationErrorCode =
                        NxOperationErrorCode.TransactionFailed,
                    Message =
                        "精液・受精卵の在庫数更新に失敗しました"
                };
            }

            return new NxOperationResult<Guid>();
        }
    }
}
