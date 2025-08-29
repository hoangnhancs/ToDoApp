using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using AutoMapper;
using Domain.Entity;

namespace Application.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<TodoItem, TodoItemDto>()
                .ForMember(dest => dest.PriorityLevel, opt => opt.MapFrom(src => src.PriorityLevel))
                .ReverseMap();
            CreateMap<Category, CategoryDto>().ReverseMap();
        }
    }
}