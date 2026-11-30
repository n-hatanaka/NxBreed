using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NxBreed.Shared.delivery_history;
using NxRebuild.Api.Controllers;
using NxRebuild.Api.Models;
using NxRebuild.Api.Schema;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Api.Controllers
{
    [ApiController]
    [Route("DeliveryHistories")]
    public class DeliveryHistoriesController : NxDataController<DeliveryHistory, Guid>
    {
        public DeliveryHistoriesController(
            IConfiguration config,
            UserManager<ApplicationUser> userManager,
            IDatabaseSchemaProvider schemaProvider)
            : base(config, userManager, schemaProvider)
        {

        }

        protected override IsrvBaseDataObjMgr<DeliveryHistory, Guid> CreateMgrInstance(Guid userId)
        {
            return new DeliveryHistoryMgr(_db, _tenantCode, userId);
        }
    }
}
