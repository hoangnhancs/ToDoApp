using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Application.Queries.Category;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace API.Controllers
{
    public class CategoryController : BaseApiController
    {
        [HttpGet("all")]
        public async Task<IActionResult> GetAllCategories()
        {
            return HandleAppResult(await Mediator.Send(new GetAllCategoryQuery()));
        }
    }
}