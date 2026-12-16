using System;
using System.Drawing;
using System.Windows.Forms;

namespace GuessNumber
{
    internal sealed class MainForm : Form
    {
        private readonly Random random = new Random();
        private readonly NumericUpDown limit = new NumericUpDown();
        private readonly TrackBar lowerBar = new TrackBar();
        private readonly TrackBar upperBar = new TrackBar();
        private readonly TrackBar guessBar = new TrackBar();
        private readonly Button start = new Button();
        private readonly Button guess = new Button();
        private readonly Button reset = new Button();
        private readonly Label lowerValue = new Label();
        private readonly Label upperValue = new Label();
        private readonly Label guessValue = new Label();
        private readonly Label feedback = new Label();
        private Game game;

        public MainForm()
        {
            Text = "Atspėk skaičių!";
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(372, 226);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            limit.SetBounds(12, 12, 48, 20);
            limit.AccessibleName = "Viršutinė riba";
            limit.Minimum = 10;
            limit.Maximum = 10000;
            limit.Value = 100;
            Controls.Add(limit);

            AddSlider(lowerBar, lowerValue, 41, "Apatinė riba");
            AddSlider(upperBar, upperValue, 92, "Viršutinė riba");
            AddSlider(guessBar, guessValue, 143, "Spėjimas");
            AddButton(start, "Pradėti", 66, 12, StartRound);
            AddButton(guess, "Spėti", 12, 194, CheckGuess);
            AddButton(reset, "Naujas", 237, 194, ResetRound);
            guessBar.Scroll += MoveGuess;
            AddLabel(feedback, 94, 194, 137, 23);
            ResetRound(this, EventArgs.Empty);
        }

        private void AddSlider(TrackBar bar, Label number, int y, string name)
        {
            bar.SetBounds(12, y, 300, 45);
            bar.AccessibleName = name;
            bar.TickStyle = TickStyle.None;
            bar.Minimum = 10;
            bar.Enabled = false;
            Controls.Add(bar);
            AddLabel(number, 318, y, 45, 45);
        }

        private void AddLabel(Label label, int x, int y, int width, int height)
        {
            label.SetBounds(x, y, width, height);
            label.BorderStyle = BorderStyle.FixedSingle;
            label.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(label);
        }

        private void AddButton(Button button, string text, int x, int y, EventHandler click)
        {
            button.Text = text;
            button.SetBounds(x, y, 75, 23);
            button.Click += click;
            Controls.Add(button);
        }

        private void StartRound(object sender, EventArgs e)
        {
            game = new Game((int)limit.Value, random);
            foreach (TrackBar bar in new[] { lowerBar, upperBar, guessBar })
            {
                bar.Minimum = 1;
                bar.Maximum = game.Upper;
                bar.Value = 1;
            }

            ShowBounds();
            MoveGuess(this, EventArgs.Empty);
            limit.Enabled = false;
            start.Enabled = false;
            guess.Enabled = true;
            guessBar.Enabled = true;
        }

        private void ShowBounds()
        {
            lowerBar.Value = game.Lower;
            upperBar.Value = game.Upper;
            lowerValue.Text = game.Lower.ToString();
            upperValue.Text = game.Upper.ToString();
        }

        private void MoveGuess(object sender, EventArgs e)
        {
            if (game == null) return;
            guessBar.Value = game.LimitGuess(guessBar.Value);
            guessValue.Text = guessBar.Value.ToString();
        }

        private void CheckGuess(object sender, EventArgs e)
        {
            if (game == null) return;
            GuessResult result = game.Check(guessBar.Value);
            ShowBounds();

            if (result == GuessResult.Higher)
                feedback.Text = "Skaičius yra didesnis!";
            else if (result == GuessResult.Lower)
                feedback.Text = "Skaičius yra mažesnis!";
            else
                feedback.Text = "Atspėjote!";

            feedback.BackColor = result == GuessResult.Correct ? Color.Green : Color.Red;
            guessBar.Focus();
        }

        private void ResetRound(object sender, EventArgs e)
        {
            game = null;
            limit.Enabled = true;
            start.Enabled = true;
            guess.Enabled = false;
            guessBar.Enabled = false;
        }
    }
}
