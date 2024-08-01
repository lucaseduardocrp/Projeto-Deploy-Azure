using AutoMapper;
using DevLearning.Application.DTOs.Question;
using DevLearning.Application.Interfaces;
using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces;
using DevLearning.Domain.Interfaces.User;

namespace DevLearning.Application.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly IQuestionRepository _questionRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public QuestionService(IQuestionRepository questionRepository, IUserRepository userRepository,
           ICourseRepository courseRepository, IMapper mapper)
        {
            _questionRepository = questionRepository;
            _courseRepository = courseRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<AnswerQuestionResponseDto> AnswerQuestion(int questionId, int userId, int answerId)
        {
            var question = await _questionRepository.GetQuestionById(questionId) ??
                throw new Exception("Question not found");

            var answer = question.Answers.FirstOrDefault(answer => answer.Id == answerId)
                ?? throw new Exception("Answer not found");

            var isCorrect = answer.Correct;

            var user = await _userRepository.GetById(userId);

            if (isCorrect)
            {
                user.Experience += 10;
                user.Score += 50;

                await _userRepository.Update(user);
            }
            else
            {
                user.PlayChances--;
            }

            var response = new AnswerQuestionResponseDto
            {
                Message = isCorrect ? "Congratulations, you got the answer right" : "You got the answer wrong",
                Correct = isCorrect,
            };

            return response;
        }

        public async Task Create(QuestionDto questionDto)
        {
            var course = await _courseRepository.GetCourseById(questionDto.CourseId);
            var questionEntity = _mapper.Map<QuestionEntity>(questionDto);
            await _questionRepository.Create(questionEntity);
        }

        public async Task<QuestionResponseDto> Delete(int id)
        {
            var questionEntity = await _questionRepository.GetQuestionById(id);

            if (questionEntity is null) return default!;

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
