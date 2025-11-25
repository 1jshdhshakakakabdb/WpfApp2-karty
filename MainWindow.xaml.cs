using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace MemoryWpf
{
    public partial class MainWindow : Window
    {
        private List<int> cards = new List<int>();
        private List<Button> buttons = new List<Button>();
        private List<int> flipped = new List<int>();
        private int moves = 0;
        private DateTime? startTime = null;
        private DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();

            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            timer.Tick += (_, __) => UpdateStatus();
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            var item = DifficultyCombo.SelectedItem as ComboBoxItem;
            int pairs = int.Parse(item?.Content?.ToString() ?? "8");

            var values = Enumerable.Range(0, pairs).SelectMany(v => new[] { v, v }).ToList();
            Shuffle(values);

            cards = values;
            moves = 0;
            flipped.Clear();
            startTime = DateTime.Now;

            Board.Children.Clear();
            buttons.Clear();

            int cols = 8;
            int rows = (int)Math.Ceiling(cards.Count / (double)cols);
            Board.Columns = cols;
            Board.Rows = rows;

            for (int i = 0; i < cards.Count; i++)
            {
                var btn = new Button
                {
                    Content = "?",
                    Margin = new Thickness(5),
                    MinWidth = 60,
                    MinHeight = 60,
                    FontSize = 18,
                    Tag = i
                };
                btn.Click += Card_Click;
                Board.Children.Add(btn);
                buttons.Add(btn);
            }

            UpdateStatus();
            timer.Start();
        }

        private void Card_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;
            int index = (int)btn.Tag;

            if (flipped.Contains(index) || flipped.Count == 2) return;

            btn.Content = cards[index].ToString();
            flipped.Add(index);

            if (flipped.Count == 2)
            {
                var delay = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
                delay.Tick += (s, _) =>
                {
                    (s as DispatcherTimer)?.Stop();
                    CheckMatch();
                };
                delay.Start();
            }
        }

        private void CheckMatch()
        {
            int a = flipped[0];
            int b = flipped[1];

            if (cards[a] != cards[b])
            {
                buttons[a].Content = "?";
                buttons[b].Content = "?";
            }

            flipped.Clear();
            moves++;
            UpdateStatus();

            bool won = buttons.All(b => b.Content?.ToString() != "?");
            if (won)
            {
                timer.Stop();
                int elapsed = startTime.HasValue
                    ? (int)(DateTime.Now - startTime.Value).TotalSeconds
                    : 0;
                StatusText.Text = $"Wygrana! Ruchy: {moves} | Czas: {elapsed}s";
            }
        }

        private void UpdateStatus()
        {
            int elapsed = startTime.HasValue
                ? (int)(DateTime.Now - startTime.Value).TotalSeconds
                : 0;
            StatusText.Text = $"Ruchy: {moves} | Czas: {elapsed}s";
        }

        private static void Shuffle<T>(IList<T> list)
        {
            var rng = new Random();
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}


