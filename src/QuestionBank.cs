using System;
using System.Linq;

namespace Wenyan
{
    internal sealed class Question
    {
        public readonly string Prompt;
        public readonly string[] Options;
        public readonly string Explanation;
        public readonly int Answer;

        public Question(string prompt, string[] options, string explanation, int answer = 0)
        {
            Prompt = prompt;
            Options = options;
            Explanation = explanation;
            Answer = answer;
        }

        public Question Shuffle(Random random)
        {
            int[] indices = Enumerable.Range(0, Options.Length).OrderBy(index => random.Next()).ToArray();
            return new Question(Prompt, indices.Select(index => Options[index]).ToArray(),
                Explanation, Array.IndexOf(indices, Answer));
        }
    }

    internal sealed class Level
    {
        public readonly string Title;
        public readonly string Focus;
        public readonly int QuestionCount;
        public readonly Question[] Pool;

        public Level(string title, string focus, int questionCount, params Question[] pool)
        {
            Title = title;
            Focus = focus;
            QuestionCount = questionCount;
            Pool = pool;
        }

        public Question[] Draw(Random random)
        {
            return Pool.OrderBy(question => random.Next()).Take(QuestionCount)
                .Select(question => question.Shuffle(random)).ToArray();
        }
    }

    internal sealed class Chapter
    {
        public readonly string Title;
        public readonly string Author;
        public readonly Level[] Levels;

        public Chapter(string title, string author, params Level[] levels)
        {
            Title = title;
            Author = author;
            Levels = levels;
        }
    }

    internal static partial class QuestionBank
    {
        private static Question Q(string prompt, string correct, string wrong1, string wrong2, string wrong3, string explanation)
        {
            return new Question(prompt, new[] { correct, wrong1, wrong2, wrong3 }, explanation);
        }

        public static readonly Chapter[] Chapters = { RedCliff(), Study(), Teacher(), Taishan() };
    }
}
