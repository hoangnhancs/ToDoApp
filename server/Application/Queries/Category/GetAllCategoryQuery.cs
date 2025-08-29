using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Application.Core;

namespace Application.Queries.Category
{
    public class GetAllCategoryQuery : IRequest<AppResult<IEnumerable<Domain.Entity.Category>>>
    {
        
    }
}