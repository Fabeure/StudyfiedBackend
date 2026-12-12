using FluentAssertions;
using StudyfiedBackend.Models;

namespace StudyfiedBackendUnitTests.Tests.Models
{
    public class QuizTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(Quiz.MaxQuestions + 1)]
        public void QuizRejectsInvalidNumberOfQuestions(int numberOfQuestions)
        {
            Action create = () => new Quiz("history", "easy", numberOfQuestions);

            create.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void QuestionWithoutCorrectAnswerIsRejected()
        {
            var quiz = new Quiz("history", "easy", 1);
            var answers = new List<Answer> { new Answer("1789", false), new Answer("1815", false) };

            Action add = () => quiz.AddQuestion("When did the French Revolution start?", answers);

            add.Should().Throw<ArgumentException>();
        }
    }
}
