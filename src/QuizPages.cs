using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Wenyan
{
    internal sealed partial class QuizForm
    {
        private static readonly ContentAlignment Center = ContentAlignment.MiddleCenter;
        private static readonly string[] RoleNames = { "舟客", "山行者", "执卷人", "听松客" };
        private readonly Label[] answerStatus = new Label[2];
        private readonly TouchButton[,] pads = new TouchButton[2, 4];
        private readonly TouchButton[] submitButtons = new TouchButton[2];
        private readonly CharacterDance[] dancers = new CharacterDance[2];

        private void Header(string context, string backText = null, Action back = null)
        {
            Block(52, 34, 44, 44, Red);
            LabelAt("文", 52, 34, 44, 44, 25, Ivory, Red, true, true, Center);
            LabelAt(context, 110, 34, 670, 44, 23, Ink, Paper, true);
            if (back != null)
                ButtonAt(backText, "back", 805, 34, 139, 44, 19, back);
            TouchButton sound = null;
            sound = ButtonAt(SoundLabel(), "sound", 956, 34, 136, 44, 19, delegate
            {
                if (soundUnavailable)
                {
                    muted = false;
                    soundUnavailable = !audio.PlayCorrect(3);
                }
                else
                {
                    muted = !muted;
                    if (muted)
                        audio.StopEffect();
                }
                sound.Text = SoundLabel();
                sound.Invalidate();
            });
            TouchButton music = null;
            music = ButtonAt(MusicLabel(), "music", 1104, 34, 136, 44, 19, delegate
            {
                musicEnabled = musicUnavailable || !musicEnabled;
                musicUnavailable = !audio.SetMusic(inRound && musicEnabled);
                music.Text = MusicLabel();
                music.Invalidate();
            });
            screenMode = ButtonAt(fullScreen ? "退出全屏" : "全屏", "screen", 1252, 34, 136, 44, 19, ToggleFullScreen);
            Block(52, 91, 1336, 1, Line);
        }

        private string SoundLabel()
        {
            return soundUnavailable ? "重试音效" : (muted ? "音效关" : "音效开");
        }

        private string MusicLabel()
        {
            return musicUnavailable ? "重试音乐" : (musicEnabled ? "音乐开" : "音乐关");
        }

        private void ShowHome()
        {
            BeginPage();
            Header("高中语文  /  课堂活动");
            Block(52, 112, 1336, 338, DarkGreen);
            Add(new Artwork(landscape), 687, 112, 701, 338, 0, false, false);
            LabelAt("文言闯关", 90, 146, 580, 94, 69, Ivory, DarkGreen, true, true);
            LabelAt("同题对决，双方提交后一起看解析。", 94, 245, 570, 53, 26, Ivory, DarkGreen);
            var start = ButtonAt("进入《赤壁赋》   →", "start", 94, 332, 290, 64, 24, delegate { OpenChapter(0); });
            start.PaintWith(Gold, DarkGreen, Gold);
            LabelAt("选择课文", 52, 467, 500, 55, 32, Ink, Paper, true);
            for (int index = 0; index < chapters.Length; index++)
            {
                int selected = index;
                Chapter chapter = chapters[index];
                int count = completed[index].Count(score => score != null);
                string text = (index == 0 ? "重点练习" : "拓展练习") + "\n" + chapter.Title +
                    "\n" + chapter.Author + "  /  已完成 " + count + " / " + chapter.Levels.Length + " 关";
                var card = ButtonAt(text, "chapter" + index, 52 + 338 * index, 535, 322, 183, 24,
                    delegate { OpenChapter(selected); });
                card.IsChapter = true;
            }
            LabelAt("每篇课文都有独立的闯关进度。", 52, 739, 1150, 49, 21, Muted, Paper);
            EndPage();
        }

        private void OpenChapter(int index)
        {
            chapterIndex = index;
            ShowLevels();
        }

        private void ShowLevels()
        {
            BeginPage();
            Header("课文选关  /  " + CurrentChapter.Author, "返回课文", ShowHome);
            LabelAt("《" + CurrentChapter.Title + "》", 72, 139, 1296, 101, 63, Ink, Paper, true, true);
            LabelAt("完成一关即可解锁下一关。两位选手每题答对各得 10 分。", 75, 259, 1260, 52, 24, Muted, Paper);
            int[][] chapterScores = completed[chapterIndex];
            int levelWidth = 424;
            for (int index = 0; index < CurrentChapter.Levels.Length; index++)
            {
                int selected = index;
                Level level = CurrentChapter.Levels[index];
                int x = 52 + 456 * index;
                bool unlocked = index == 0 || chapterScores[index - 1] != null;
                string state = chapterScores[index] != null ? "已完成" : (unlocked ? "可挑战" : "未解锁");
                Block(x, 350, levelWidth, 340, Ivory);
                LabelAt("第 " + (index + 1) + " 关  /  " + state, x + 25, 370, 374, 42, 22, Red, Ivory, true);
                LabelAt(level.Title, x + 25, 425, 374, 66, 43, Ink, Ivory, true, true);
                LabelAt(level.Focus, x + 25, 501, 374, 47, 22, Muted, Ivory);
                var button = ButtonAt(unlocked ? level.QuestionCount + " 题  ·  " + (chapterScores[index] == null ? "进入" : "再答") :
                    "完成上一关后解锁", "level" + index, x + 25, 579, 374, 74, 24,
                    delegate { levelIndex = selected; ShowSetup(); }, unlocked);
                button.Enabled = unlocked;
            }
            if (chapterScores.Any(score => score != null))
                ButtonAt("重开本文挑战", "reset", 1138, 727, 250, 57, 20, ResetChapter);
            EndPage();
        }

        private void ResetChapter()
        {
            if (!Confirm("清空《" + CurrentChapter.Title + "》的闯关进度？", "重开本文挑战"))
                return;
            Array.Clear(completed[chapterIndex], 0, completed[chapterIndex].Length);
            ShowLevels();
        }

        private bool Confirm(string message, string title)
        {
            return MessageBox.Show(this, message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private void ShowSetup()
        {
            BeginPage();
            Header("《" + CurrentChapter.Title + "》  /  " + CurrentLevel.Title, "返回选关", ShowLevels);
            LabelAt("选择出场角色", 72, 116, 1296, 95, 56, Ink, Paper, true, true, Center);
            LabelAt("左边是选手 A，右边是选手 B。每人点选一个角色。", 72, 216, 1296, 65, 25, Muted, Paper,
                false, false, Center);
            for (int side = 0; side < 2; side++)
            {
                int player = side;
                int x = side == 0 ? 52 : 735;
                Color accent = side == 0 ? Green : Red;
                Color pale = side == 0 ? PaleGreen : PaleRed;
                Block(x, 310, 653, 338, pale);
                LabelAt("选手 " + Letter(side), x + 30, 329, 593, 59, 34, accent, pale, true);
                var choices = new TouchButton[RoleNames.Length];
                for (int index = 0; index < RoleNames.Length; index++)
                {
                    int role = index;
                    int boxX = x + 30 + (index % 2) * 303;
                    int boxY = 398 + (index / 2) * 113;
                    choices[index] = ButtonAt(RoleNames[index], "role" + side + index,
                        boxX, boxY, 287, 98, 25, delegate
                        {
                            portraits[player] = role;
                            PaintRoles(choices, role, accent);
                        });
                    choices[index].CharacterArt = characters;
                    choices[index].CharacterIndex = index;
                }
                PaintRoles(choices, portraits[side], accent);
            }
            ButtonAt("开始答题   →", "play", 556, 684, 328, 76, 28, StartRound, true);
            TouchButton preview = null;
            preview = ButtonAt("试听音效", "previewSound", 1140, 692, 248, 60, 22, delegate
            {
                soundUnavailable = !audio.PlayCorrect(3);
                preview.Text = soundUnavailable ? "音频输出不可用" : "再次试听";
                preview.Invalidate();
                var sound = Controls.Find("sound", true)[0];
                sound.Text = SoundLabel();
            });
            EndPage();
        }

        private static void PaintRoles(TouchButton[] choices, int selected, Color accent)
        {
            for (int index = 0; index < choices.Length; index++)
            {
                choices[index].PaintWith(index == selected ? accent : Ivory,
                    index == selected ? Color.White : Ink, index == selected ? accent : Line);
                choices[index].AccessibleDescription = index == selected ? "已选择" : "";
            }
        }

        private static string Letter(int index)
        {
            return ((char)('A' + index)).ToString();
        }

        private void StartRound()
        {
            round = new DuelRound(CurrentLevel.Draw(random));
            inRound = true;
            musicUnavailable = !audio.SetMusic(musicEnabled);
            ShowQuestion();
        }

        private void LeaveRound()
        {
            if (Confirm("返回选关？这次还没完成的作答将清空。", "返回选关"))
            {
                StopRoundAudio();
                ShowLevels();
            }
        }

        private void StopRoundAudio()
        {
            inRound = false;
            musicUnavailable = false;
            audio.SetMusic(false);
            audio.StopEffect();
        }

        private void ShowQuestion(int winners = 0)
        {
            BeginPage();
            Array.Clear(dancers, 0, dancers.Length);
            Header("《" + CurrentChapter.Title + "》  /  " + CurrentLevel.Title, "返回选关", LeaveRound);
            DrawPad(0, 52);
            DrawPad(1, 1150);
            Block(306, 111, 828, 663, Ivory);
            LabelAt("第 " + (round.Index + 1) + " / " + round.Questions.Length + " 题", 329, 128, 340, 40,
                22, Red, Ivory, true);
            for (int index = 0; index < round.Questions.Length; index++)
                Block(854 + index * 23, 147, 16, 7, index <= round.Index ? Green : Line);
            if (winners != 0)
            {
                DrawCelebration(winners);
                EndPage();
                return;
            }
            LabelAt(round.Current.Prompt, 329, 179, 782, 115, 32, Ink, Ivory, true);
            for (int index = 0; index < round.Current.Options.Length; index++)
            {
                int y = 304 + index * 66;
                bool correct = round.Revealed && index == round.Current.Answer;
                Color background = correct ? PaleGreen : Paper;
                Color foreground = correct ? Green : Ink;
                Block(329, y, 782, 58, background);
                LabelAt(Letter(index), 343, y + 5, 45, 48, 25, foreground, background, true, false, Center);
                LabelAt(round.Current.Options[index], 404, y + 4, 687, 50, 22, foreground, background);
            }
            if (round.Revealed)
            {
                Block(329, 569, 782, 116, PaleGreen);
                LabelAt("正确答案  " + Letter(round.Current.Answer), 349, 576, 739, 38, 23, Green, PaleGreen, true);
                LabelAt(round.Current.Explanation, 349, 618, 739, 58, 21, Ink, PaleGreen);
                ButtonAt(round.IsLast ? "查看本关成绩" : "下一题   →", "next", 841, 701, 270, 58, 23, NextQuestion, true);
            }
            else
            {
                LabelAt("在各自答题板选好选项，再点「提交答案」。", 329, 578, 782, 64, 21, Muted, Ivory);
            }
            EndPage();
        }

        private void DrawCelebration(int winners)
        {
            const int width = 378;
            for (int player = 0; player < dancers.Length; player++)
            {
                if ((winners & (1 << player)) == 0)
                    continue;
                int x = winners == 3 ? 329 + player * 404 : 531;
                Color pale = player == 0 ? PaleGreen : PaleRed;
                Color accent = player == 0 ? Green : Red;
                Block(x, 179, width, 182, pale);
                var dancer = new CharacterDance(characters, portraits[player], pale) { Name = "dance" + player };
                dancers[player] = dancer;
                Add(dancer, x + 12, 183, 170, 174, 0, false, false);
                LabelAt("选手 " + Letter(player) + " 答对", x + 186, 221, 178, 51, 25, accent, pale, true);
                LabelAt("+10 分", x + 186, 275, 178, 45, 25, accent, pale, true);
            }
            LabelAt(round.Current.Prompt, 329, 382, 782, 112, 31, Ink, Ivory, true);
            Block(329, 514, 782, 135, PaleGreen);
            int answer = round.Current.Answer;
            LabelAt("正确答案  " + Letter(answer), 351, 522, 736, 48, 23, Green, PaleGreen, true);
            LabelAt(round.Current.Options[answer], 351, 574, 736, 63, 24, Ink, PaleGreen);
            ButtonAt(round.IsLast ? "查看本关成绩" : "下一题   →", "next", 841, 701, 270, 58, 23, NextQuestion, true).Enabled = false;
        }

        private void DrawPad(int player, int x)
        {
            int width = 238;
            Color accent = player == 0 ? Green : Red;
            Color pale = player == 0 ? PaleGreen : PaleRed;
            int role = portraits[player];
            Block(x, 111, width, 663, pale);
            var portrait = new CharacterPortrait(characters, role, Ivory) { BackColor = pale, AccessibleName = RoleNames[role] };
            Add(portrait, x + 67, 122, 104, 94, 0, false, false);
            LabelAt("选手 " + Letter(player) + "  ·  " + RoleNames[role], x + 7, 212, 224, 45, 22, accent, pale, true, false, Center);
            LabelAt(round.Scores[player] + " 分", x + 11, 262, 216, 64, 40, accent, pale, true, false, Center);
            bool correct = round.Revealed && round.Choices[player] == round.Current.Answer;
            string status = round.Revealed ? (correct ? "答对  +10 分" : "答错") :
                (round.Choices[player] < 0 ? "等待作答" : "已提交");
            answerStatus[player] = LabelAt(status, x + 16, 335, 206, 45, 21, accent, pale, true, false, Center);
            for (int index = 0; index < 4; index++)
            {
                int option = index;
                var choice = ButtonAt(Letter(index), "pad" + player + index, x + 20 + index % 2 * 103,
                    397 + index / 2 * 98, 95, 87, 37, delegate { SelectChoice(player, option); });
                pads[player, index] = choice;
                choice.AccessibleName = "选手 " + Letter(player) + " 答案 " + Letter(index);
                if (round.Revealed)
                {
                    choice.KeepColorsWhenDisabled = true;
                    choice.Enabled = false;
                    if (round.Choices[player] == index)
                    {
                        Color outcome = correct ? Green : Red;
                        choice.PaintWith(outcome, Color.White, outcome);
                    }
                }
                else if (round.Choices[player] >= 0)
                    choice.Enabled = false;
            }
            var submit = ButtonAt(round.Choices[player] < 0 ? "提交答案" : "已提交", "submit" + player,
                x + 20, 602, 198, 64, 25, delegate { Submit(player); }, true);
            submit.AccessibleName = "选手 " + Letter(player) + " " + submit.Text;
            submit.PaintWith(accent, Color.White, accent);
            submit.Enabled = round.Choices[player] < 0 && round.Selections[player] >= 0;
            submitButtons[player] = submit;
            streakLabels[player] = null;
            if (round.Streaks[player] >= 2)
            {
                streakLabels[player] = LabelAt("连对 " + round.Streaks[player] + " 题", x + 22, 687, 194, 53,
                    23, DarkGreen, Gold, true, false, Center);
            }
        }

        private void SelectChoice(int player, int option)
        {
            if (round.Choices[player] >= 0)
                return;
            round.Select(player, option);
            Color accent = player == 0 ? Green : Red;
            for (int index = 0; index < round.Current.Options.Length; index++)
            {
                var pad = pads[player, index];
                bool selected = index == option;
                pad.PaintWith(selected ? accent : Ivory, selected ? Color.White : Ink, selected ? accent : Line);
                pad.AccessibleDescription = selected ? "已选中，等待提交" : "";
            }
            answerStatus[player].Text = "已选 " + Letter(option);
            submitButtons[player].Enabled = true;
        }

        private void Submit(int player)
        {
            if (round.Choices[player] >= 0 || round.Selections[player] < 0)
                return;
            round.Submit(player);
            if (!round.Revealed)
            {
                answerStatus[player].Text = "已提交";
                submitButtons[player].Text = "已提交";
                submitButtons[player].AccessibleName = "选手 " + Letter(player) + " 已提交";
                submitButtons[player].Enabled = false;
                for (int index = 0; index < round.Current.Options.Length; index++)
                {
                    pads[player, index].Enabled = false;
                    pads[player, index].AccessibleDescription = "";
                }
                return;
            }
            int winners = 0;
            for (int side = 0; side < round.Choices.Length; side++)
                if (round.Choices[side] == round.Current.Answer)
                    winners |= 1 << side;
            if (winners != 0 && !muted)
                soundUnavailable = !audio.PlayCorrect(winners);
            ShowQuestion(winners);
            if (winners != 0)
            {
                danceClock.Restart();
                danceTimer.Start();
            }
            bool combo = round.Streaks.Any(value => value >= 2);
            if (combo)
            {
                pulseTick = 0;
                pulse.Start();
            }
        }

        private void AnimateDance(object sender, EventArgs args)
        {
            int elapsed = (int)danceClock.ElapsedMilliseconds;
            if (elapsed < CharacterDance.DurationMilliseconds)
            {
                foreach (var dancer in dancers)
                    if (dancer != null)
                        dancer.Seek(elapsed);
                return;
            }
            ShowQuestion();
        }

        private void AnimateStreak(object sender, EventArgs args)
        {
            pulseTick++;
            foreach (var label in streakLabels)
                if (label != null)
                    label.BackColor = pulseTick % 2 == 0 ? Gold : Ivory;
            if (pulseTick >= 4)
                pulse.Stop();
        }

        private void NextQuestion()
        {
            if (!round.Revealed || danceClock.IsRunning)
                return;
            if (!round.IsLast)
            {
                round.Advance();
                ShowQuestion();
                return;
            }
            completed[chapterIndex][levelIndex] = (int[])round.Scores.Clone();
            ShowResult();
        }

        private void ShowResult()
        {
            StopRoundAudio();
            BeginPage();
            Header("《" + CurrentChapter.Title + "》  /  " + CurrentLevel.Title, "返回选关", ShowLevels);
            bool final = levelIndex == CurrentChapter.Levels.Length - 1;
            LabelAt(final ? "本文关卡全部完成" : "本关完成", 72, 126, 1296, 100, 61, Ink, Paper, true, true, Center);
            int winner = round.Scores[0] == round.Scores[1] ? -1 : (round.Scores[0] > round.Scores[1] ? 0 : 1);
            LabelAt(winner < 0 ? "本关平局" : "选手 " + Letter(winner) + " 赢得本关", 72, 243, 1296, 61, 29,
                Muted, Paper, true, false, Center);
            for (int side = 0; side < 2; side++)
            {
                int x = 52 + 683 * side;
                Color accent = side == 0 ? Green : Red;
                Color pale = side == 0 ? PaleGreen : PaleRed;
                int score = round.Scores[side];
                int maximum = round.Questions.Length * DuelRound.PointsPerAnswer;
                Block(x, 349, 653, 235, pale);
                LabelAt("选手 " + Letter(side) + "  ·  " + RoleNames[portraits[side]], x + 35, 367, 583, 55, 31, accent, pale, true);
                LabelAt(score + " / " + maximum + " 分", x + 35, 431, 583, 121, 63, accent, pale, true);
            }
            ButtonAt("重答本关", "replay", 52, 655, 260, 74, 25, ShowSetup);
            ButtonAt(final ? "返回课文   →" : "进入下一关   →", "continue", 1056, 655, 332, 74, 25, delegate
            {
                if (final)
                    ShowHome();
                else
                {
                    levelIndex++;
                    ShowSetup();
                }
            }, true);
            EndPage();
        }
    }
}
