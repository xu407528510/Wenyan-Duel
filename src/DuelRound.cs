namespace Wenyan
{
    internal sealed class DuelRound
    {
        public const int PointsPerAnswer = 10;
        public readonly int[] Selections = { -1, -1 };
        public readonly int[] Choices = { -1, -1 };
        public readonly int[] Scores = new int[2];
        public readonly int[] Streaks = new int[2];
        public readonly Question[] Questions;
        public int Index { get; private set; }

        public DuelRound(Question[] questions)
        {
            Questions = questions;
        }

        public Question Current { get { return Questions[Index]; } }
        public bool Revealed { get { return Choices[0] >= 0 && Choices[1] >= 0; } }
        public bool IsLast { get { return Index + 1 == Questions.Length; } }

        public void Select(int player, int option)
        {
            if (Choices[player] < 0)
                Selections[player] = option;
        }

        public void Submit(int player)
        {
            if (Choices[player] >= 0 || Selections[player] < 0)
                return;
            Choices[player] = Selections[player];
            if (!Revealed)
                return;
            for (int side = 0; side < Choices.Length; side++)
            {
                if (Choices[side] == Current.Answer)
                {
                    Scores[side] += PointsPerAnswer;
                    Streaks[side]++;
                }
                else
                    Streaks[side] = 0;
            }
        }

        public void Advance()
        {
            if (!Revealed || IsLast)
                return;
            Index++;
            Choices[0] = Choices[1] = -1;
            Selections[0] = Selections[1] = -1;
        }
    }
}
