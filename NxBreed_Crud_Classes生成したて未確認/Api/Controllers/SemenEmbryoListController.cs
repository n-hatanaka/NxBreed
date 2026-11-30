using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NxBreed.Shared.semen_embryo_list;
using NxRebuild.Api.Controllers;
using NxRebuild.Api.Models;
using NxRebuild.Api.Schema;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Api.Controllers
{
    [ApiController]
    [Route("SemenEmbryoList")]
    public class SemenEmbryoListController : NxDataController<SemenEmbryoList, Guid>
    {
        public SemenEmbryoListController(
            IConfiguration config,
            UserManager<ApplicationUser> userManager,
            IDatabaseSchemaProvider schemaProvider)
            : base(config, userManager, schemaProvider)
        {

        }

        protected override IsrvBaseDataObjMgr<SemenEmbryoList, Guid> CreateMgrInstance(Guid userId)
        {
            return new SemenEmbryoMgr(_db, _tenantCode, userId);
        }
    }
}
