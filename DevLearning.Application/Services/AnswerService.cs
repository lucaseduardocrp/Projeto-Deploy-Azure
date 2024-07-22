using AutoMapper;
using DevLearning.Application.DTOs;
using DevLearning.Application.Interfaces;
using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces;

namespace DevLearning.Application.Services
{
    public class AnswerService : IAnswerService
    {
        private readonly IAnswerRepository _answerRepository;
        private readonly IMapper _mapper;

        public AnswerService(IAnswerRepository repository, IMapper mapper)
        {
            _answerRepository = repository;
            _mapper = mapper;
        }

        public async Task Create(AnswerDto answerDto)
        {
            var answerEntity = _mapper.Map<AnswerEntity>(answerDto);
            await _answerRepository.Create(answerEntity);
        }

        public async Task Delete(int id)
        {
            var answerEntity = await _answerRepository.GetAnswerById(id);
            await _answerRepository.Delete(answerEntity);
        }

        public async Task<AnswerDto> GetAnswerById(int id)
        {
            var answerEntity = await _answerRepository.GetAnswerById(id);
            return _mapper.Map<AnswerDto>(answerEntity);
        }

        public async Task<IEnumerable<AnswerDto>> GetAnswers()
        {
            var answerEntity = await _answerRepository.GetAnswers();
            return _mapper.Map<IEnumerable<AnswerDto>>(answerEntity);
        }

        public async Task Update(AnswerDto answerDto)
        {
            var answerEntity = _mapper.Map<AnswerEntity>(answerDto);
            await _answerRepository.Update(answerEntity);
        }
    }
}
