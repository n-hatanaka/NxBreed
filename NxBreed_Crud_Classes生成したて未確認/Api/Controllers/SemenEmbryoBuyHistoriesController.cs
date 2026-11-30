using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NxBreed.Shared.semen_embryo_buy_history;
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
    }
}
