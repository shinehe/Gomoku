using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace Gomoku
{
    public class StartForm : Form
    {
        private Label titleLabel;
        private Button startButton;
        private ComboBox modeComboBox;
        private ComboBox difficultyComboBox;
        private Label modeLabel;
        private Label difficultyLabel;

        private bool _isPvE;
        private int _aiDifficulty;

        public bool IsPvE
        {
            get { return _isPvE; }
            private set { _isPvE = value; }
        }

        public int AIDifficulty
        {
            get { return _aiDifficulty; }
            private set { _aiDifficulty = value; }
        }

        public StartForm()
        {
            Text = "五子棋";
            ClientSize = new Size(400, 350);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(222, 184, 135);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ControlBox = false;

            // Title
            titleLabel = new Label();
            titleLabel.Text = "五 子 棋";
            titleLabel.Location = new Point(0, 40);
            titleLabel.Size = new Size(400, 60);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Font = new Font("微软雅黑", 32, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(139, 69, 19);
            Controls.Add(titleLabel);

            // Mode selection
            modeLabel = new Label();
            modeLabel.Text = "游戏模式:";
            modeLabel.Location = new Point(60, 130);
            modeLabel.Size = new Size(100, 30);
            modeLabel.Font = new Font("微软雅黑", 12);
            modeLabel.ForeColor = Color.Black;
            Controls.Add(modeLabel);

            modeComboBox = new ComboBox();
            modeComboBox.Items.AddRange(new object[] { "人人对战", "人机对战" });
            modeComboBox.SelectedIndex = 0;
            modeComboBox.Location = new Point(170, 130);
            modeComboBox.Size = new Size(150, 30);
            modeComboBox.Font = new Font("微软雅黑", 11);
            modeComboBox.SelectedIndexChanged += ModeComboBox_SelectedIndexChanged;
            Controls.Add(modeComboBox);

            // Difficulty selection
            difficultyLabel = new Label();
            difficultyLabel.Text = "AI难度:";
            difficultyLabel.Location = new Point(60, 180);
            difficultyLabel.Size = new Size(100, 30);
            difficultyLabel.Font = new Font("微软雅黑", 12);
            difficultyLabel.ForeColor = Color.Black;
            difficultyLabel.Visible = false;
            Controls.Add(difficultyLabel);

            difficultyComboBox = new ComboBox();
            difficultyComboBox.Items.AddRange(new object[] { "简单", "一般", "困难" });
            difficultyComboBox.SelectedIndex = 1;
            difficultyComboBox.Location = new Point(170, 180);
            difficultyComboBox.Size = new Size(150, 30);
            difficultyComboBox.Font = new Font("微软雅黑", 11);
            difficultyComboBox.Visible = false;
            Controls.Add(difficultyComboBox);

            // Start button
            startButton = new Button();
            startButton.Text = "开始游戏";
            startButton.Location = new Point(125, 250);
            startButton.Size = new Size(150, 50);
            startButton.Font = new Font("微软雅黑", 14, FontStyle.Bold);
            startButton.BackColor = Color.FromArgb(139, 69, 19);
            startButton.ForeColor = Color.White;
            startButton.FlatStyle = FlatStyle.Flat;
            startButton.FlatAppearance.BorderSize = 0;
            startButton.Click += StartButton_Click;
            startButton.Cursor = Cursors.Hand;
            Controls.Add(startButton);

            // Play welcome sound
            PlaySound(800, 200);
        }

        private void ModeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isPvE = (modeComboBox.SelectedIndex == 1);
            difficultyLabel.Visible = isPvE;
            difficultyComboBox.Visible = isPvE;
            PlaySound(600, 100);
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            IsPvE = (modeComboBox.SelectedIndex == 1);
            AIDifficulty = difficultyComboBox.SelectedIndex;
            PlaySound(1000, 150);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void PlaySound(int frequency, int duration)
        {
            try
            {
                Console.Beep(frequency, duration);
            }
            catch { }
        }
    }
}
