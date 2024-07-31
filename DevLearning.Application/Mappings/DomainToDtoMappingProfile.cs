using AutoMapper;
using DevLearning.API.Models;
using DevLearning.Application.DTOs;
using DevLearning.Application.DTOs.Question;
using DevLearning.Application.DTOs.User;
using DevLearning.Domain.Entities;

namespace DevLearning.Application.Mappings
{
    public class DomainToDtoMappingProfile : Profile
    {
        public DomainToDtoMappingProfile()
        {
            CreateMap<AnswerEntity, AnswerDto>().ReverseMap();
            CreateMap<AnswerEntity, AnswerQuestionResponseDto>().ReverseMap();
            CreateMap<AnswerEntity, AnswerQuestionRequestDto>().ReverseMap();

            CreateMap<CategoryEntity, CategoryDto>().ReverseMap();
            
            CreateMap<CourseEntity, CourseDto>().ReverseMap();
            
            CreateMap<QuestionEntity, QuestionDto>().ReverseMap().ForMember(x => x.Answers, src => src.Ignore());
            CreateMap<QuestionEntity, QuestionResponseDto>().ReverseMap();
            
            CreateMap<RankingEntity, RankingDto>().ReverseMap();
            
            CreateMap<UserEntity, UserDto>().ReverseMap();
            CreateMap<UserEntity, UserRegisterDto>().ReverseMap();
            CreateMap<UserEntity, UserLoginDto>().ReverseMap();
            CreateMap<UserEntity, UserLevelRequirementDto>().ReverseMap();
        }
    }
}
