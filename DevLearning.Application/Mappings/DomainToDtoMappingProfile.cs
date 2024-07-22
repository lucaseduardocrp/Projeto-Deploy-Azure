using AutoMapper;
using DevLearning.Application.DTOs;
using DevLearning.Domain.Entities;

namespace DevLearning.Application.Mappings
{
    public class DomainToDtoMappingProfile : Profile
    {
        public DomainToDtoMappingProfile()
        {
            CreateMap<AnswerEntity, AnswerDto>().ReverseMap();
            CreateMap<CategoryEntity, CategoryDto>().ReverseMap();
            CreateMap<CourseEntity, CourseDto>().ReverseMap();
            CreateMap<QuestionEntity, QuestionDto>().ReverseMap();
            CreateMap<RankingEntity, RankingDto>().ReverseMap();
            CreateMap<UserEntity, UserDto>().ReverseMap();
        }
    }
}
