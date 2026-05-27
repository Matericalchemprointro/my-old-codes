using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace MusicPlayer
{
    public partial class Form1 : Form
    {
        // 控件声明
        private ListBox lstPlaylist;
        private Label lblCurrentSong;
        private Label lblArtist;
        private Label lblTimeInfo;
        private Label lblPlayMode;
        private TrackBar trackBarProgress;
        private TrackBar trackBarVolume;
        private Button btnPlay;
        private Button btnPrev;
        private Button btnNext;
        private Button btnStop;
        private Button btnMute;
        private Button btnChangeMode;

        private List<string> playlist;
        private int currentSongIndex;
        private bool isPlaying;
        private bool isPaused;
        private Timer progressTimer;
        private SoundPlayer currentPlayer;
        private string currentFile;
        private Random random;
        private PlayMode playMode;

        private enum PlayMode
        {
            Sequential,
            Random,
            RepeatOnce,
            RepeatAll
        }

        public Form1()
        {
            InitializeComponents();
            InitializeCustomComponents();
            SetupEventHandlers();
            InitializeTimer();
            LoadInitialData();
        }

        private void InitializeComponents()
        {
            this.Text = "C# 音乐播放器";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AllowDrop = true;
            this.DragEnter += MusicPlayer_DragEnter;
            this.DragDrop += MusicPlayer_DragDrop;
        }

        private void InitializeCustomComponents()
        {
            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(40, 40, 40)
            };

            Label titleLabel = new Label
            {
                Text = "我的音乐播放器",
                Font = new Font("微软雅黑", 16, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 50,
                Dock = DockStyle.Top
            };

            Panel infoPanel = new Panel
            {
                Height = 80,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(50, 50, 50)
            };

            Label lblCurrentSong = new Label
            {
                Text = "请选择歌曲...",
                Font = new Font("微软雅黑", 12),
                ForeColor = Color.White,
                Location = new Point(10, 10),
                Size = new Size(560, 25),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblArtist = new Label
            {
                Text = "未知艺术家",
                Font = new Font("微软雅黑", 10),
                ForeColor = Color.Gray,
                Location = new Point(10, 40),
                Size = new Size(560, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            infoPanel.Controls.AddRange(new Control[] { lblCurrentSong, lblArtist });

            Panel progressPanel = new Panel
            {
                Height = 60,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(45, 45, 45)
            };

            TrackBar trackBarProgress = new TrackBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                TickStyle = TickStyle.None,
                Location = new Point(10, 10),
                Width = 560,
                Height = 45
            };
            trackBarProgress.MouseDown += TrackBarProgress_MouseDown;
            trackBarProgress.MouseUp += TrackBarProgress_MouseUp;
            trackBarProgress.ValueChanged += TrackBarProgress_ValueChanged;

            Label lblTimeInfo = new Label
            {
                Text = "00:00 / 00:00",
                Font = new Font("Consolas", 9),
                ForeColor = Color.LightGray,
                Location = new Point(10, 35),
                Size = new Size(100, 15)
            };

            progressPanel.Controls.AddRange(new Control[] { trackBarProgress, lblTimeInfo });

            Panel controlPanel = new Panel
            {
                Height = 80,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(40, 40, 40)
            };

            Button btnPlay = new Button
            {
                Text = "▶",
                Font = new Font("Wingdings", 14),
                Size = new Size(50, 50),
                Location = new Point(250, 15),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnPlay.FlatAppearance.BorderSize = 0;
            btnPlay.Click += BtnPlay_Click;

            Button btnPrev = new Button
            {
                Text = "⏮",
                Font = new Font("Wingdings", 12),
                Size = new Size(40, 40),
                Location = new Point(190, 20),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnPrev.FlatAppearance.BorderSize = 0;
            btnPrev.Click += BtnPrev_Click;

            Button btnNext = new Button
            {
                Text = "⏭",
                Font = new Font("Wingdings", 12),
                Size = new Size(40, 40),
                Location = new Point(320, 20),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.Click += BtnNext_Click;

            Button btnStop = new Button
            {
                Text = "⏹",
                Font = new Font("Wingdings", 10),
                Size = new Size(35, 35),
                Location = new Point(255, 22),
                BackColor = Color.FromArgb(200, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnStop.FlatAppearance.BorderSize = 0;
            btnStop.Click += BtnStop_Click;

            controlPanel.Controls.AddRange(new Control[] { btnPrev, btnPlay, btnNext, btnStop });

            Panel volumePanel = new Panel
            {
                Height = 50,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(35, 35, 35)
            };

            Label lblVolume = new Label
            {
                Text = "音量:",
                Font = new Font("微软雅黑", 10),
                ForeColor = Color.White,
                Location = new Point(10, 15),
                Size = new Size(50, 20)
            };

            TrackBar trackBarVolume = new TrackBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 50,
                TickStyle = TickStyle.None,
                Location = new Point(70, 10),
                Width = 200,
                Height = 45
            };
            trackBarVolume.ValueChanged += TrackBarVolume_ValueChanged;

            Button btnMute = new Button
            {
                Text = "🔊",
                Font = new Font("Wingdings", 10),
                Size = new Size(30, 30),
                Location = new Point(280, 12),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnMute.FlatAppearance.BorderSize = 0;
            btnMute.Click += BtnMute_Click;

            volumePanel.Controls.AddRange(new Control[] { lblVolume, trackBarVolume, btnMute });

            Panel modePanel = new Panel
            {
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(30, 30, 30)
            };

            Label lblPlayMode = new Label
            {
                Text = "播放模式: 顺序播放",
                Font = new Font("微软雅黑", 9),
                ForeColor = Color.LightBlue,
                Location = new Point(10, 10),
                Size = new Size(200, 20)
            };

            Button btnChangeMode = new Button
            {
                Text = "🔄",
                Font = new Font("Wingdings", 10),
                Size = new Size(30, 30),
                Location = new Point(220, 5),
                BackColor = Color.FromArgb(80, 80, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnChangeMode.FlatAppearance.BorderSize = 0;
            btnChangeMode.Click += BtnChangeMode_Click;

            modePanel.Controls.AddRange(new Control[] { lblPlayMode, btnChangeMode });

            ListBox lstPlaylist = new ListBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("微软雅黑", 9)
            };
            lstPlaylist.DoubleClick += LstPlaylist_DoubleClick;

            MenuStrip menuStrip = new MenuStrip();
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("文件");

            ToolStripMenuItem openFilesItem = new ToolStripMenuItem("打开文件...");
            openFilesItem.Click += OpenFiles_Click;
            ToolStripMenuItem openFolderItem = new ToolStripMenuItem("打开文件夹...");
            openFolderItem.Click += OpenFolder_Click;
            ToolStripMenuItem clearListItem = new ToolStripMenuItem("清空列表");
            clearListItem.Click += ClearList_Click;

            fileMenu.DropDownItems.AddRange(new ToolStripItem[] {
                openFilesItem, openFolderItem, new ToolStripSeparator(), clearListItem
            });

            menuStrip.Items.Add(fileMenu);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            mainPanel.Controls.AddRange(new Control[] {
                lstPlaylist, modePanel, volumePanel, controlPanel, progressPanel, infoPanel
            });

            this.Controls.Add(mainPanel);

            playlist = new List<string>();
            currentSongIndex = -1;
            isPlaying = false;
            isPaused = false;
            random = new Random();
            playMode = PlayMode.Sequential;
        }

        private void SetupEventHandlers()
        {
            this.FormClosing += MusicPlayer_FormClosing;
        }

        private void LoadInitialData()
        {
            // 初始化播放列表
        }

        #region 事件处理器
        private void BtnPlay_Click(object sender, EventArgs e)
        {
            if (playlist.Count == 0)
            {
                MessageBox.Show("请先添加歌曲到播放列表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!isPlaying || isPaused)
            {
                PlayCurrentSong();
            }
            else
            {
                PausePlayback();
            }
        }

        private void BtnPrev_Click(object sender, EventArgs e)
        {
            PlayPreviousSong();
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            PlayNextSong();
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            StopPlayback();
        }

        private void BtnMute_Click(object sender, EventArgs e)
        {
            ToggleMute();
        }

        private void BtnChangeMode_Click(object sender, EventArgs e)
        {
            ChangePlayMode();
        }

        private void TrackBarVolume_ValueChanged(object sender, EventArgs e)
        {
            UpdateVolume();
        }

        private void LstPlaylist_DoubleClick(object sender, EventArgs e)
        {
            if (lstPlaylist.SelectedIndex >= 0)
            {
                currentSongIndex = lstPlaylist.SelectedIndex;
                PlayCurrentSong();
            }
        }

        private void TrackBarProgress_MouseDown(object sender, MouseEventArgs e)
        {
            progressTimer.Stop();
        }

        private void TrackBarProgress_MouseUp(object sender, MouseEventArgs e)
        {
            progressTimer.Start();
        }

        private void TrackBarProgress_ValueChanged(object sender, EventArgs e)
        {
            if (currentFile != null)
            {
                double totalSeconds = GetTotalDuration(currentFile);
                double currentSeconds = (trackBarProgress.Value / 100.0) * totalSeconds;
                lblTimeInfo.Text = $"{FormatTime(currentSeconds)} / {FormatTime(totalSeconds)}";
            }
        }

        private void MusicPlayer_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void MusicPlayer_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            AddFilesToPlaylist(files);
        }

        private void OpenFiles_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "音频文件|*.mp3;*.wav;*.wma;*.m4a;*.flac|所有文件|*.*",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                AddFilesToPlaylist(openFileDialog.FileNames);
            }
        }

        private void OpenFolder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();

            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                string[] audioFiles = Directory.GetFiles(folderBrowserDialog.SelectedPath, "*.*")
                    .Where(f => IsAudioFile(f)).ToArray();

                AddFilesToPlaylist(audioFiles);
            }
        }

        private void ClearList_Click(object sender, EventArgs e)
        {
            playlist.Clear();
            lstPlaylist.Items.Clear();
            currentSongIndex = -1;
            lblCurrentSong.Text = "播放列表已清空";
            lblArtist.Text = "";
            trackBarProgress.Value = 0;
            lblTimeInfo.Text = "00:00 / 00:00";
        }

        private void MusicPlayer_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopPlayback();
        }
        #endregion

        #region 核心播放逻辑
        private void PlayCurrentSong()
        {
            if (currentSongIndex < 0 || currentSongIndex >= playlist.Count)
                return;

            try
            {
                if (currentPlayer != null)
                {
                    currentPlayer.Stop();
                    currentPlayer.Dispose();
                }

                currentFile = playlist[currentSongIndex];
                currentPlayer = new SoundPlayer(currentFile);

                string fileName = Path.GetFileNameWithoutExtension(currentFile);
                string artist = ExtractArtistFromPath(currentFile);

                // 需要创建控件引用
                var controls = this.Controls.Find("lblCurrentSong", true);
                if (controls.Length > 0)
                {
                    controls[0].Text = fileName;
                }
                else
                {
                    // 如果找不到控件，直接更新
                    // 这里需要创建控件字段
                }

                lstPlaylist.SelectedIndex = currentSongIndex;

                currentPlayer.Play();
                isPlaying = true;
                isPaused = false;

                // 需要更新播放按钮
                var playBtn = this.Controls.Find("btnPlay", true);
                if (playBtn.Length > 0)
                {
                    playBtn[0].Text = "⏸";
                }

                progressTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"播放失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PausePlayback()
        {
            if (currentPlayer != null && isPlaying)
            {
                if (isPaused)
                {
                    currentPlayer.Play();
                    // 更新按钮
                    var playBtn = this.Controls.Find("btnPlay", true);
                    if (playBtn.Length > 0) playBtn[0].Text = "⏸";
                    isPaused = false;
                }
                else
                {
                    currentPlayer.Stop();
                    // 更新按钮
                    var playBtn = this.Controls.Find("btnPlay", true);
                    if (playBtn.Length > 0) playBtn[0].Text = "▶";
                    isPaused = true;
                }
            }
        }

        private void StopPlayback()
        {
            if (currentPlayer != null)
            {
                currentPlayer.Stop();
                currentPlayer.Dispose();
                currentPlayer = null;
            }

            isPlaying = false;
            isPaused = false;
            // 更新按钮
            var playBtn = this.Controls.Find("btnPlay", true);
            if (playBtn.Length > 0) playBtn[0].Text = "▶";
            trackBarProgress.Value = 0;
            lblTimeInfo.Text = "00:00 / 00:00";
            progressTimer.Stop();
        }

        private void PlayNextSong()
        {
            if (playlist.Count == 0) return;

            switch (playMode)
            {
                case PlayMode.Sequential:
                    currentSongIndex = (currentSongIndex + 1) % playlist.Count;
                    break;
                case PlayMode.Random:
                    currentSongIndex = random.Next(0, playlist.Count);
                    break;
                case PlayMode.RepeatOnce:
                    PlayCurrentSong();
                    return;
                case PlayMode.RepeatAll:
                    currentSongIndex = (currentSongIndex + 1) % playlist.Count;
                    break;
            }

            PlayCurrentSong();
        }

        private void PlayPreviousSong()
        {
            if (playlist.Count == 0) return;

            currentSongIndex = (currentSongIndex - 1 + playlist.Count) % playlist.Count;
            PlayCurrentSong();
        }

        private void UpdateVolume()
        {
            int volume = trackBarVolume.Value;
            // 更新静音按钮
            var muteBtn = this.Controls.Find("btnMute", true);
            if (muteBtn.Length > 0) muteBtn[0].Text = volume > 0 ? "🔊" : "🔇";
        }

        private void ToggleMute()
        {
            if (trackBarVolume.Value > 0)
            {
                trackBarVolume.Tag = trackBarVolume.Value;
                trackBarVolume.Value = 0;
                // 更新静音按钮
                var muteBtn = this.Controls.Find("btnMute", true);
                if (muteBtn.Length > 0) muteBtn[0].Text = "🔇";
            }
            else
            {
                int savedVolume = trackBarVolume.Tag as int? ?? 50;
                trackBarVolume.Value = Math.Max(1, savedVolume);
                // 更新静音按钮
                var muteBtn = this.Controls.Find("btnMute", true);
                if (muteBtn.Length > 0) muteBtn[0].Text = "🔊";
            }
        }

        private void ChangePlayMode()
        {
            var modes = Enum.GetValues(typeof(PlayMode));
            int currentIndex = Array.IndexOf(modes, playMode);
            int nextIndex = (currentIndex + 1) % modes.Length;
            playMode = (PlayMode)modes.GetValue(nextIndex);

            // 替换掉原本报错的 switch 表达式部分
            string modeText = "";
            switch (playMode)
            {
                case PlayMode.Sequential:
                    modeText = "顺序播放";
                    break;
                case PlayMode.Random:
                    modeText = "随机播放";
                    break;
                case PlayMode.RepeatOnce:
                    modeText = "单曲循环";
                    break;
                case PlayMode.RepeatAll:
                    modeText = "列表循环";
                    break;
                default:
                    modeText = "顺序播放";
                    break;
            }

            // 更新模式标签
            var modeLbl = this.Controls.Find("lblPlayMode", true);
            if (modeLbl.Length > 0) modeLbl[0].Text = $"播放模式: {modeText}";
        }
        #endregion

        #region 辅助方法
        private void AddFilesToPlaylist(string[] filePaths)
        {
            foreach (string file in filePaths.Where(IsAudioFile))
            {
                if (!playlist.Contains(file))
                {
                    playlist.Add(file);
                    lstPlaylist.Items.Add(Path.GetFileNameWithoutExtension(file));
                }
            }

            if (currentSongIndex == -1 && playlist.Count > 0)
            {
                currentSongIndex = 0;
            }
        }

        private bool IsAudioFile(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLower();
            return extension == ".mp3" || extension == ".wav" ||
                   extension == ".wma" || extension == ".m4a" ||
                   extension == ".flac";
        }

        private string ExtractArtistFromPath(string filePath)
        {
            string directory = Path.GetDirectoryName(filePath);
            string parentDir = Path.GetFileName(directory);

            if (!string.IsNullOrEmpty(parentDir) && !parentDir.Equals("Music", StringComparison.OrdinalIgnoreCase))
            {
                return parentDir;
            }

            return "未知艺术家";
        }

        private double GetTotalDuration(string filePath)
        {
            return 180; // 假设默认3分钟
        }

        private string FormatTime(double seconds)
        {
            int mins = (int)(seconds / 60);
            int secs = (int)(seconds % 60);
            return $"{mins:D2}:{secs:D2}";
        }

        private void InitializeTimer()
        {
            progressTimer = new Timer();
            progressTimer.Interval = 1000;
            progressTimer.Tick += (s, e) =>
            {
                if (isPlaying && !isPaused && currentFile != null)
                {
                    double totalSeconds = GetTotalDuration(currentFile);
                    double elapsedSeconds = Math.Min(trackBarProgress.Value / 100.0 * totalSeconds + 1, totalSeconds);

                    int progressValue = (int)((elapsedSeconds / totalSeconds) * 100);
                    trackBarProgress.Value = Math.Min(progressValue, 100);

                    lblTimeInfo.Text = $"{FormatTime(elapsedSeconds)} / {FormatTime(totalSeconds)}";

                    if (elapsedSeconds >= totalSeconds)
                    {
                        HandleTrackEnd();
                    }
                }
            };
        }

        private void HandleTrackEnd()
        {
            switch (playMode)
            {
                case PlayMode.Sequential:
                case PlayMode.Random:
                case PlayMode.RepeatAll:
                    PlayNextSong();
                    break;
                case PlayMode.RepeatOnce:
                    PlayCurrentSong();
                    break;
            }
        }
        #endregion

        private void Form1_Load(object sender, EventArgs e)
        {
             
        }
    }

  
}


