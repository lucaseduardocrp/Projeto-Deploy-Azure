namespace DevLearning.Domain.Entities
{
    public sealed class AnswerEntity : Entity
    {
        public string Answer { get; private set; }
        public bool Correct { get; private set; }
        public int QuestionId { get; private set; }
        public QuestionEntity Question { get; private set; }

        public AnswerEntity(int id, string answer, bool correct)
        {
            this.Id = id;
            Answer = answer;
            Correct = correct;
        }

        public AnswerEntity(string answer, bool correct)
        {
            Answer = answer;
            Correct = correct;
        }

        public void Update(string answer, bool correct)
        {
            Answer = answer;
            Correct = correct;
        }
    }
}
