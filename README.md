# Wenyan Duel · 文言闯关

A local two-player Classical Chinese quiz game for high-school classrooms.

**文言闯关（Wenyan Duel）**是一款面向高中语文课堂的双人文言文答题游戏。教师可以邀请两名学生来到希沃白板前，同屏作答、闯关并即时复习课文知识。程序采用 Windows 桌面应用形式，内含题库、古风卡通角色、音乐和音效，可离线运行。

![文言闯关首页](docs/screenshots/01-home.png)

## 功能特色

- **双人同屏竞赛** — 屏幕中间展示题目，左右两侧分别为选手 A、B 的 ABCD 答题板。两位选手独立选择并提交，双方提交后统一判题，公布答案和解析。
- **多关闯关与随机抽题** — 每篇课文独立设置三关，从关卡题库随机抽题，题目选项也会随机排列。完成一关后解锁下一关，支持重答和重置本篇进度。
- **古风角色与奖励动画** — 四个原创古风卡通角色可任选作为头像。每答对一道题得 10 分，答对的角色在题目上方跳舞 2 秒。连对两题及以上会获得连对提示。
- **游戏音乐与成绩反馈** — 背景音乐和音效可独立开关，答对音效会区分 A、B 或双方答对的情况。一关结束后展示两位选手的得分和胜负。
- **面向课堂大屏** — 默认全屏显示，支持触屏点击和鼠标操作。图像、题库、音乐及音效都打包进一个 EXE，无需联网。

## 内置课文

当前共收录 4 篇课文、12 个关卡和 90 道四选一题目。从第一关依次完成全部篇目时，共会抽取 75 道题。

| 课文 | 作者 | 关卡 | 每关抽题数 | 题库总量 |
| --- | --- | ---: | ---: | ---: |
| 《赤壁赋》 | 苏轼 | 3 | 10 | 36 |
| 《劝学》 | 荀子 | 3 | 5 | 18 |
| 《师说》 | 韩愈 | 3 | 5 | 18 |
| 《登泰山记》 | 姚鼐 | 3 | 5 | 18 |

覆盖重点实词、虚词、古今异义、通假字、一词多义、特殊句式、句意翻译和篇章理解等考点。《赤壁赋》是目前的重点练习篇目。

## 界面展示

### 双人答题

学生各自在一侧选择答案，确认后提交。系统等待双方提交后统一计分。

![双人同屏答题界面，左右各有独立的提交按钮](docs/screenshots/04-duel.png)

### 答对奖励

答对的角色在中央题干上方跳舞 2 秒，显示对应选手与加分信息。

![两位选手同时答对时角色的庆祝动画](docs/screenshots/05-celebration.png)

### 关卡与角色

| 课文关卡 | 角色选择 |
| --- | --- |
| ![赤壁赋的三个关卡](docs/screenshots/02-levels.png) | ![四个古风卡通角色供双方选择](docs/screenshots/03-characters.png) |

### 解析与结算

| 正确答案及解析 | 本关成绩 |
| --- | --- |
| ![公布正确答案及解析](docs/screenshots/06-explanation.png) | ![本关成绩和下一关入口](docs/screenshots/07-results.png) |

## 快速开始

**运行环境**

- Windows 10 / 11，或配有 Windows 系统的希沃一体机。运行需要 Windows .NET Framework 4.x。
- 全屏触屏操作建议使用支持 Windows 触控的教学一体机或外接触屏。

**课堂使用**

1. 从 GitHub 仓库的 Releases 页面获取 `文言闯关.exe`（发布后可下载），或按下方步骤从源码构建。
2. 双击运行程序，选择课文和关卡。
3. 两名学生选择角色并开始答题，各自点击选项和「提交答案」。
4. 回答完本关题目后，查看成绩并选择重答或进入下一关。

按 `F11` 可切换全屏，按 `Esc` 可退出全屏。角色选择页提供「试听音效」，答题页右上角可单独切换音乐和音效。当前闯关进度只保存在本次运行期间，退出程序后清空。

仅有 Android 系统的白板可以通过连接 Windows 电脑投屏展示游戏。如需直接在白板上操作，触控信号也需要接入该电脑。

更多操作细节见 [使用说明](使用说明.md)。

## 从源码构建

项目使用 C#、Windows Forms 和 .NET Framework 编写，音频通过 Windows WinMM 播放和混音。构建脚本只需要 Windows 上的 .NET Framework C# 编译器，无需额外的 NuGet 依赖。

在项目根目录打开 PowerShell 并运行以下命令。

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

构建成功后会在根目录生成 `WenyanQuiz.exe`，双击即可运行。上述命令的执行策略参数只对本次启动的 PowerShell 进程生效。

## 项目目录

```text
wenyan-duel/
├── src/                  # C# 源码、程序入口、应用清单与题库
│   ├── Program.cs        # 应用程序入口
│   ├── QuizForm.cs       # 窗体布局和全屏控制
│   ├── QuizPages.cs      # 选课、选关、角色、答题与结算页面
│   ├── DuelRound.cs      # 双人提交和计分规则
│   ├── QuestionBank.cs   # 课文、关卡和随机抽题模型
│   ├── RedCliffQuestions.cs
│   ├── CompanionQuestions.cs
│   ├── CharacterArt.cs   # 人物头像及动画
│   ├── GameAudio.cs      # 背景音乐与答对音效混音
│   ├── WaveOutput.cs     # Windows 音频播放
│   ├── Controls.cs       # 触屏按钮与界面控件
│   └── app.manifest      # Windows 应用清单
├── assets/               # 山水插图、人物素材和 WAV 音频
├── docs/screenshots/     # 实际程序的界面截图
├── build.ps1             # Windows 编译打包脚本
├── 使用说明.md
├── .gitignore
└── README.md
```

《赤壁赋》题目保存在 `src/RedCliffQuestions.cs`，其余三篇保存在 `src/CompanionQuestions.cs`。可在修改题目后重新编译程序。

## 内容及素材

- 题库参考 [普通高中教科书《语文》必修上册](https://v1.ykt.cbern.com.cn/65/document/7a69755810bb492c9e44f94a213b7e5e/pdf.pdf#page=125)，问题和解析围绕课文知识编写。
- 古风山水封面及卡通人物图像使用 ImageGen 生成，背景音乐和答对提示音为项目制作的音频资源。

欢迎语文教师和开发者通过 GitHub Issues 反馈课堂使用体验、题目勘误和功能建议。
