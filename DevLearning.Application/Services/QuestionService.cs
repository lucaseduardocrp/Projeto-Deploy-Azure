using AutoMapper;
using DevLearning.Application.DTOs.Question;
using DevLearning.Application.Interfaces;
using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces;

namespace DevLearning.Application.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly IQuestionRepository _questionRepository;
        private readonly IMapper _mapper;

        public QuestionService(IQuestionRepository questionRepository, IMapper mapper)
        {
            _questionRepository = questionRepository;
            _mapper = mapper;
        }

        public async Task Create(QuestionDto questionDto)
        {
            var questionEntity = _mapper.Map<QuestionEntity>(questionDto);
            await _questionRepository.Create(questionEntity);
        }

        public async Task<QuestionResponseDto> Delete(int id)
        {
            var questionEntity = await _questionRepository.GetQuestionById(id);
         
            if(questionEntity is null) return default!;

            await _questionRepository.Delete(questionEntity);

            return _mapper.Map<QuestionResponseDto>(questionEntity);
        }

        public async Task<QuestionResponseDto> GetQuestionById(int id)
        {
            var questionEntity = await _questionRepository.GetQuestionById(id);
            return _mapper.Map<QuestionResponseDto>(questionEntity);
        }

        public async Task<IEnumerable<QuestionResponseDto>> GetQuestions()
        {
            var questionEntity = await _questionRepository.GetQuestions();
            return _mapper.Map<IEnumerable<QuestionResponseDto>>(questionEntity);
        }

        public async Task Update(QuestionDto questionDto)
        {
            var questionEntity = _mapper.Map<QuestionEntity>(questionDto);
            await _questionRepository.Update(questionEntity);
        }
    }
}
