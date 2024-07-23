using AutoMapper;
using DevLearning.Application.DTOs;
using DevLearning.Application.DTOs.Question;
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
            CreateMap<QuestionEntity, QuestionDto>().ReverseMap().ForMember(x => x.Answers, src => src.Ignore());
            CreateMap<QuestionEntity, QuestionResponseDto>().ReverseMap();
            CreateMap<RankingEntity, RankingDto>().ReverseMap();
            CreateMap<UserEntity, UserDto>().ReverseMap();
        }
    }
}
