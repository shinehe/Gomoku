using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Gomoku
{
    public class Form1 : Form
    {
        private const int BoardSize = 15;
        private const int CellSize = 40;
        private int[,] board = new int[BoardSize, BoardSize];
        private List<Point> history = new List<Point>();
        private bool isBlackTurn = true;
        private bool gameOver = false;
        private Label statusLabel;
        private Button restartButton;
        private Button undoButton;
        private Button menuButton;

        // Game mode: true = PvE, false = PvP
        private bool isPvE = false;
        // AI difficulty: 0=Easy, 1=Normal, 2=Hard
        private int aiDifficulty = 1;

        private ComboBox modeComboBox;
        private ComboBox difficultyComboBox;
        private Label modeLabel;
        private Label difficultyLabel;

        public Form1(bool pvpMode, int aiDiff)
        {
            isPvE = !pvpMode;
            aiDifficulty = aiDiff;

            Text = "五子棋";
            ClientSize = new Size(CellSize * (BoardSize + 2), CellSize * (BoardSize + 2) + 120);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(222, 184, 135);
            DoubleBuffered = true;

            // Mode selection
            modeLabel = new Label();
            modeLabel.Text = "模式:";
            modeLabel.Location = new Point(30, 8);
            modeLabel.Size = new Size(50, 25);
            modeLabel.Font = new Font("微软雅黑", 10);
            Controls.Add(modeLabel);

            modeComboBox = new ComboBox();
            modeComboBox.Items.AddRange(new object[] { "人人对战", "人机对战" });
            modeComboBox.SelectedIndex = isPvE ? 1 : 0;
            modeComboBox.Location = new Point(80, 8);
            modeComboBox.Size = new Size(100, 25);
            modeComboBox.SelectedIndexChanged += ModeComboBox_SelectedIndexChanged;
            Controls.Add(modeComboBox);

            // Difficulty selection
            difficultyLabel = new Label();
            difficultyLabel.Text = "难度:";
            difficultyLabel.Location = new Point(190, 8);
            difficultyLabel.Size = new Size(50, 25);
            difficultyLabel.Font = new Font("微软雅黑", 10);
            difficultyLabel.Visible = isPvE;
            Controls.Add(difficultyLabel);

            difficultyComboBox = new ComboBox();
            difficultyComboBox.Items.AddRange(new object[] { "简单", "一般", "困难" });
            difficultyComboBox.SelectedIndex = aiDifficulty;
            difficultyComboBox.Location = new Point(240, 8);
            difficultyComboBox.Size = new Size(80, 25);
            difficultyComboBox.Visible = isPvE;
            difficultyComboBox.SelectedIndexChanged += DifficultyComboBox_SelectedIndexChanged;
            Controls.Add(difficultyComboBox);

            // Status label
            statusLabel = new Label();
            statusLabel.Text = "黑棋先行";
            statusLabel.Location = new Point(340, 8);
            statusLabel.Size = new Size(150, 25);
            statusLabel.Font = new Font("微软雅黑", 12, FontStyle.Bold);
            statusLabel.ForeColor = Color.Black;
            Controls.Add(statusLabel);

            // Buttons
            menuButton = new Button();
            menuButton.Text = "菜单";
            menuButton.Location = new Point(ClientSize.Width / 2 - 230, ClientSize.Height + 20);
            menuButton.Size = new Size(80, 35);
            menuButton.Font = new Font("微软雅黑", 10);
            menuButton.Click += MenuButton_Click;
            Controls.Add(menuButton);

            restartButton = new Button();
            restartButton.Text = "重新开始";
            restartButton.Location = new Point(ClientSize.Width / 2 - 50, ClientSize.Height + 20);
            restartButton.Size = new Size(100, 35);
            restartButton.Font = new Font("微软雅黑", 10);
            restartButton.Click += RestartButton_Click;
            Controls.Add(restartButton);

            undoButton = new Button();
            undoButton.Text = "悔棋";
            undoButton.Location = new Point(ClientSize.Width / 2 + 60, ClientSize.Height + 20);
            undoButton.Size = new Size(80, 35);
            undoButton.Font = new Font("微软雅黑", 10);
            undoButton.Click += UndoButton_Click;
            Controls.Add(undoButton);

            Paint += Form1_Paint;
            MouseClick += Form1_MouseClick;
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            PlaySound(500, 100);
            StartForm startForm = new StartForm();
            if (startForm.ShowDialog() == DialogResult.OK)
            {
                isPvE = startForm.IsPvE;
                aiDifficulty = startForm.AIDifficulty;
                modeComboBox.SelectedIndex = isPvE ? 1 : 0;
                difficultyComboBox.SelectedIndex = aiDifficulty;
                difficultyLabel.Visible = isPvE;
                difficultyComboBox.Visible = isPvE;
                RestartGame();
            }
        }

        private void ModeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            isPvE = (modeComboBox.SelectedIndex == 1);
            difficultyLabel.Visible = isPvE;
            difficultyComboBox.Visible = isPvE;
            PlaySound(600, 100);
            RestartGame();
        }

        private void DifficultyComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            aiDifficulty = difficultyComboBox.SelectedIndex;
            PlaySound(600, 100);
        }

        private void RestartGame()
        {
            board = new int[BoardSize, BoardSize];
            history.Clear();
            isBlackTurn = true;
            gameOver = false;
            statusLabel.Text = "黑棋先行";
            statusLabel.ForeColor = Color.Black;
            Invalidate();
        }

        private void RestartButton_Click(object sender, EventArgs e)
        {
            PlaySound(700, 100);
            RestartGame();
        }

        private void UndoButton_Click(object sender, EventArgs e)
        {
            if (history.Count == 0 || gameOver) return;
            PlaySound(400, 80);

            // In PvE mode, undo both player and AI moves
            if (isPvE && history.Count >= 2)
            {
                Point lastMove1 = history[history.Count - 1];
                board[lastMove1.X, lastMove1.Y] = 0;
                history.RemoveAt(history.Count - 1);

                Point lastMove2 = history[history.Count - 1];
                board[lastMove2.X, lastMove2.Y] = 0;
                history.RemoveAt(history.Count - 1);
            }
            else if (history.Count >= 1)
            {
                Point lastMove = history[history.Count - 1];
                board[lastMove.X, lastMove.Y] = 0;
                history.RemoveAt(history.Count - 1);
            }

            isBlackTurn = (history.Count % 2 == 0);
            statusLabel.Text = isBlackTurn ? "黑棋回合" : "白棋回合";
            statusLabel.ForeColor = isBlackTurn ? Color.Black : Color.White;
            Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.FromArgb(222, 184, 135));

            using (Pen pen = new Pen(Color.Black, 1))
            {
                for (int i = 0; i < BoardSize; i++)
                {
                    g.DrawLine(pen, CellSize + i * CellSize, CellSize,
                               CellSize + i * CellSize, CellSize + (BoardSize - 1) * CellSize);
                    g.DrawLine(pen, CellSize, CellSize + i * CellSize,
                               CellSize + (BoardSize - 1) * CellSize, CellSize + i * CellSize);
                }
            }

            // Draw star points
            int[] starPoints = new int[] { 3, 7, 11 };
            using (SolidBrush brush = new SolidBrush(Color.Black))
            {
                foreach (int x in starPoints)
                {
                    foreach (int y in starPoints)
                    {
                        g.FillEllipse(brush, CellSize + x * CellSize - 4, CellSize + y * CellSize - 4, 8, 8);
                    }
                }
            }

            // Draw pieces
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if (board[row, col] != 0)
                    {
                        bool isBlack = board[row, col] == 1;
                        Color pieceColor = isBlack ? Color.Black : Color.White;
                        using (SolidBrush brush = new SolidBrush(pieceColor))
                        using (Pen pen = new Pen(isBlack ? Color.White : Color.Black, 1))
                        {
                            int x = CellSize + col * CellSize - (CellSize - 6) / 2;
                            int y = CellSize + row * CellSize - (CellSize - 6) / 2;
                            g.FillEllipse(brush, x, y, CellSize - 6, CellSize - 6);
                            g.DrawEllipse(pen, x, y, CellSize - 6, CellSize - 6);
                        }

                        // Draw last move marker
                        if (history.Count > 0 && history[history.Count - 1] == new Point(row, col))
                        {
                            using (SolidBrush markerBrush = new SolidBrush(isBlack ? Color.White : Color.Black))
                            {
                                g.FillEllipse(markerBrush, CellSize + col * CellSize - 4, CellSize + row * CellSize - 4, 8, 8);
                            }
                        }
                    }
                }
            }
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            if (gameOver) return;

            // In PvE mode, only allow clicks when it's player's turn (black)
            if (isPvE && !isBlackTurn) return;

            int col = (int)Math.Round((e.X - CellSize) / (double)CellSize);
            int row = (int)Math.Round((e.Y - CellSize) / (double)CellSize);

            if (col < 0 || col >= BoardSize || row < 0 || row >= BoardSize) return;
            if (board[row, col] != 0)
            {
                PlaySound(300, 50); // Invalid move sound
                return;
            }

            PlaySound(800, 50); // Place piece sound
            PlacePiece(row, col, isBlackTurn ? 1 : 2);

            if (!gameOver && isPvE)
            {
                // AI's turn
                statusLabel.Text = "AI思考中...";
                statusLabel.ForeColor = Color.Gray;
                Application.DoEvents();

                System.Threading.Thread.Sleep(300);

                Point aiMove = GetAIMove();
                PlaySound(600, 50);
                PlacePiece(aiMove.X, aiMove.Y, 2);
            }
        }

        private void PlacePiece(int row, int col, int player)
        {
            board[row, col] = player;
            history.Add(new Point(row, col));
            Invalidate();

            if (CheckWin(row, col))
            {
                gameOver = true;
                string winner;
                if (isPvE)
                {
                    winner = (player == 1) ? "你获胜!" : "AI获胜!";
                }
                else
                {
                    winner = (player == 1) ? "黑棋" : "白棋";
                    winner += "胜利!";
                }
                statusLabel.Text = winner;
                statusLabel.ForeColor = (player == 1) ? Color.Black : Color.White;
                PlayWinSound(player == 1);
                MessageBox.Show(winner, "游戏结束", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (history.Count >= BoardSize * BoardSize)
            {
                gameOver = true;
                statusLabel.Text = "平局!";
                PlaySound(400, 300);
                MessageBox.Show("平局!", "游戏结束", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            isBlackTurn = !isBlackTurn;
            if (isPvE)
            {
                statusLabel.Text = isBlackTurn ? "你的回合" : "AI回合";
            }
            else
            {
                statusLabel.Text = isBlackTurn ? "黑棋回合" : "白棋回合";
            }
            statusLabel.ForeColor = isBlackTurn ? Color.Black : Color.White;
        }

        private void PlaySound(int frequency, int duration)
        {
            try
            {
                Console.Beep(frequency, duration);
            }
            catch { }
        }

        private void PlayWinSound(bool isPlayerWin)
        {
            try
            {
                if (isPlayerWin)
                {
                    // Victory fanfare - ascending tones
                    Console.Beep(523, 150); // C5
                    System.Threading.Thread.Sleep(50);
                    Console.Beep(659, 150); // E5
                    System.Threading.Thread.Sleep(50);
                    Console.Beep(784, 150); // G5
                    System.Threading.Thread.Sleep(50);
                    Console.Beep(1047, 300); // C6
                }
                else
                {
                    // Defeat sound - descending tones
                    Console.Beep(784, 150); // G5
                    System.Threading.Thread.Sleep(50);
                    Console.Beep(659, 150); // E5
                    System.Threading.Thread.Sleep(50);
                    Console.Beep(523, 300); // C5
                }
            }
            catch { }
        }

        private bool CheckWin(int row, int col)
        {
            int player = board[row, col];
            int[][] directions = new int[][] {
                new int[] { 0, 1 },
                new int[] { 1, 0 },
                new int[] { 1, 1 },
                new int[] { 1, -1 }
            };

            foreach (int[] dir in directions)
            {
                int count = 1;
                count += CountInDirection(row, col, dir[0], dir[1], player);
                count += CountInDirection(row, col, -dir[0], -dir[1], player);
                if (count >= 5) return true;
            }
            return false;
        }

        private int CountInDirection(int row, int col, int dRow, int dCol, int player)
        {
            int count = 0;
            int r = row + dRow;
            int c = col + dCol;
            while (r >= 0 && r < BoardSize && c >= 0 && c < BoardSize && board[r, c] == player)
            {
                count++;
                r += dRow;
                c += dCol;
            }
            return count;
        }

        // AI Logic
        private Point GetAIMove()
        {
            switch (aiDifficulty)
            {
                case 0: return GetEasyMove();
                case 1: return GetNormalMove();
                case 2: return GetHardMove();
                default: return GetNormalMove();
            }
        }

        private Point GetEasyMove()
        {
            Random rand = new Random();
            List<Point> candidates = new List<Point>();

            if (history.Count == 0)
            {
                return new Point(7, 7);
            }

            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if (board[row, col] == 0 && HasNeighbor(row, col, 2))
                    {
                        candidates.Add(new Point(row, col));
                    }
                }
            }

            if (candidates.Count > 0 && rand.Next(100) < 30)
            {
                return candidates[rand.Next(candidates.Count)];
            }

            if (candidates.Count == 0)
            {
                do
                {
                    int r = rand.Next(BoardSize);
                    int c = rand.Next(BoardSize);
                    if (board[r, c] == 0) return new Point(r, c);
                } while (true);
            }

            return candidates[rand.Next(candidates.Count)];
        }

        private Point GetNormalMove()
        {
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if (board[row, col] == 0)
                    {
                        board[row, col] = 2;
                        if (CheckWin(row, col))
                        {
                            board[row, col] = 0;
                            return new Point(row, col);
                        }
                        board[row, col] = 0;

                        board[row, col] = 1;
                        if (CheckWin(row, col))
                        {
                            board[row, col] = 0;
                            return new Point(row, col);
                        }
                        board[row, col] = 0;
                    }
                }
            }

            int bestScore = int.MinValue;
            Point bestMove = new Point(7, 7);

            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if (board[row, col] == 0 && HasNeighbor(row, col, 2))
                    {
                        int score = EvaluatePosition(row, col);
                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestMove = new Point(row, col);
                        }
                    }
                }
            }

            return bestMove;
        }

        private Point GetHardMove()
        {
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if (board[row, col] == 0)
                    {
                        board[row, col] = 2;
                        if (CheckWin(row, col))
                        {
                            board[row, col] = 0;
                            return new Point(row, col);
                        }
                        board[row, col] = 0;

                        board[row, col] = 1;
                        if (CheckWin(row, col))
                        {
                            board[row, col] = 0;
                            return new Point(row, col);
                        }
                        board[row, col] = 0;
                    }
                }
            }

            int bestScore = int.MinValue;
            Point bestMove = new Point(-1, -1);

            List<Point> candidates = GetCandidateMoves();

            foreach (Point move in candidates)
            {
                board[move.X, move.Y] = 2;
                int score = AlphaBeta(3, int.MinValue, int.MaxValue, false);
                board[move.X, move.Y] = 0;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }
            }

            return bestMove.X >= 0 ? bestMove : new Point(7, 7);
        }

        private List<Point> GetCandidateMoves()
        {
            List<Point> candidates = new List<Point>();
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if (board[row, col] == 0 && HasNeighbor(row, col, 2))
                    {
                        candidates.Add(new Point(row, col));
                    }
                }
            }

            if (candidates.Count == 0)
            {
                candidates.Add(new Point(7, 7));
            }

            candidates.Sort(delegate (Point a, Point b)
            {
                int scoreA = EvaluatePosition(a.X, a.Y);
                int scoreB = EvaluatePosition(b.X, b.Y);
                return scoreB.CompareTo(scoreA);
            });

            int limit = Math.Min(15, candidates.Count);
            return candidates.GetRange(0, limit);
        }

        private int AlphaBeta(int depth, int alpha, int beta, bool isMaximizing)
        {
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if (board[row, col] != 0 && CheckWin(row, col))
                    {
                        return isMaximizing ? -100000 + (4 - depth) : 100000 - (4 - depth);
                    }
                }
            }

            if (depth == 0) return EvaluateBoard();

            List<Point> candidates = GetCandidateMoves();
            if (candidates.Count == 0) return 0;

            if (isMaximizing)
            {
                int bestScore = int.MinValue;
                foreach (Point move in candidates)
                {
                    board[move.X, move.Y] = 2;
                    int score = AlphaBeta(depth - 1, alpha, beta, false);
                    board[move.X, move.Y] = 0;
                    bestScore = Math.Max(bestScore, score);
                    alpha = Math.Max(alpha, score);
                    if (beta <= alpha) break;
                }
                return bestScore;
            }
            else
            {
                int bestScore = int.MaxValue;
                foreach (Point move in candidates)
                {
                    board[move.X, move.Y] = 1;
                    int score = AlphaBeta(depth - 1, alpha, beta, true);
                    board[move.X, move.Y] = 0;
                    bestScore = Math.Min(bestScore, score);
                    beta = Math.Min(beta, score);
                    if (beta <= alpha) break;
                }
                return bestScore;
            }
        }

        private int EvaluateBoard()
        {
            int score = 0;
            for (int row = 0; row < BoardSize; row++)
            {
                for (int col = 0; col < BoardSize; col++)
                {
                    if (board[row, col] != 0)
                    {
                        int player = board[row, col];
                        int multiplier = player == 2 ? 1 : -1;
                        score += EvaluatePosition(row, col) * multiplier;
                    }
                }
            }
            return score;
        }

        private int EvaluatePosition(int row, int col)
        {
            int aiPlayer = 2;
            int humanPlayer = 1;
            int totalScore = 0;

            int[][] directions = new int[][] {
                new int[] { 0, 1 },
                new int[] { 1, 0 },
                new int[] { 1, 1 },
                new int[] { 1, -1 }
            };

            foreach (int[] dir in directions)
            {
                int[] aiLine = GetLineInfo(row, col, dir[0], dir[1], aiPlayer);
                totalScore += GetLineScore(aiLine[0], aiLine[1], aiLine[2], true);

                int[] humanLine = GetLineInfo(row, col, dir[0], dir[1], humanPlayer);
                totalScore -= GetLineScore(humanLine[0], humanLine[1], humanLine[2], false);
            }

            return totalScore;
        }

        private int[] GetLineInfo(int row, int col, int dRow, int dCol, int player)
        {
            int count = 0;
            int openEnds = 0;
            int empty = 0;

            int r = row + dRow;
            int c = col + dCol;
            bool blocked = false;
            while (r >= 0 && r < BoardSize && c >= 0 && c < BoardSize)
            {
                if (board[r, c] == player)
                {
                    count++;
                }
                else if (board[r, c] == 0)
                {
                    empty++;
                    if (!blocked) openEnds++;
                    break;
                }
                else
                {
                    blocked = true;
                    break;
                }
                r += dRow;
                c += dCol;
            }

            r = row - dRow;
            c = col - dCol;
            blocked = false;
            while (r >= 0 && r < BoardSize && c >= 0 && c < BoardSize)
            {
                if (board[r, c] == player)
                {
                    count++;
                }
                else if (board[r, c] == 0)
                {
                    empty++;
                    if (!blocked) openEnds++;
                    break;
                }
                else
                {
                    blocked = true;
                    break;
                }
                r -= dRow;
                c -= dCol;
            }

            return new int[] { count, openEnds, empty };
        }

        private int GetLineScore(int count, int openEnds, int empty, bool isAI)
        {
            if (count >= 5) return 100000;
            if (count == 4)
            {
                if (openEnds == 2) return 10000;
                if (openEnds == 1) return 1000;
            }
            if (count == 3)
            {
                if (openEnds == 2) return 5000;
                if (openEnds == 1) return 500;
            }
            if (count == 2)
            {
                if (openEnds == 2) return 200;
                if (openEnds == 1) return 50;
            }
            if (count == 1 && openEnds > 0) return 10;

            return count * 5 + openEnds * 3;
        }

        private bool HasNeighbor(int row, int col, int distance)
        {
            for (int r = row - distance; r <= row + distance; r++)
            {
                for (int c = col - distance; c <= col + distance; c++)
                {
                    if (r >= 0 && r < BoardSize && c >= 0 && c < BoardSize)
                    {
                        if (board[r, c] != 0) return true;
                    }
                }
            }
            return false;
        }
    }
}
