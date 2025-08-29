using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Core;
using Domain.Interface.Repositories;
using MediatR;

namespace Application.Queries.Category
{
    public class GetAllCategoryHandler : IRequestHandler<GetAllCategoryQuery, AppResult<IEnumerable<Domain.Entity.Category>>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetAllCategoryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<AppResult<IEnumerable<Domain.Entity.Category>>> Handle(GetAllCategoryQuery request, CancellationToken cancellationToken)
        {
            return AppResult<IEnumerable<Domain.Entity.Category>>.Success(await _categoryRepository.GetAllAsync());
        }
    }
}