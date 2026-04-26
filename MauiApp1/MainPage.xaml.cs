using Microsoft.Maui.Controls.Shapes;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private List<WordItem> wordsList = new List<WordItem>()
        {
            new WordItem("cat",  "🐱"),
            new WordItem("dog",  "🐶"),
            new WordItem("sun",  "☀️"),
            new WordItem("fish", "🐟"),
            new WordItem("bird", "🐦"),
            new WordItem("tree", "🌳"),
            new WordItem("book", "📚"),
            new WordItem("star", "⭐"),
        };

        private char[] allLetters = "abcdefghijklmnopqrstuvwxyz".ToCharArray();
        private int currentWordIndex = 0;
        private int currentLetterIndex = 0;
        private char draggedLetter = ' ';
        private Border draggedTile = null;
        private List<Border> slotList = new List<Border>();

        public MainPage()
        {
            InitializeComponent();
            BuildWordSelector();
            BuildAlphabetGrid();
            LoadWord(currentWordIndex);
        }

        private void BuildWordSelector()
        {
            WordSelectorLayout.Children.Clear();

            for (int i = 0; i < wordsList.Count; i++)
            {
                int index = i;
                WordItem currentWord = wordsList[i];

                Color buttonColor;
                Color textColor;

                if (index == currentWordIndex)
                {
                    buttonColor = Color.FromArgb("#378ADD");
                    textColor = Colors.White;
                }
                else
                {
                    buttonColor = Color.FromArgb("#F2F2F7");
                    textColor = Color.FromArgb("#1C1C1E");
                }

                Border wordButton = new Border
                {
                    StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(999) },
                    StrokeThickness = 1,
                    Stroke = Color.FromArgb("#E5E5EA"),
                    Padding = new Thickness(14, 6),
                    BackgroundColor = buttonColor
                };

                Label wordLabel = new Label
                {
                    Text = currentWord.Emoji + " " + currentWord.Word.ToUpper(),
                    FontSize = 13,
                    TextColor = textColor
                };

                wordButton.Content = wordLabel;

                TapGestureRecognizer tapGesture = new TapGestureRecognizer();
                tapGesture.Tapped += (sender, e) =>
                {
                    currentWordIndex = index;
                    BuildWordSelector();
                    LoadWord(currentWordIndex);
                };

                wordButton.GestureRecognizers.Add(tapGesture);
                WordSelectorLayout.Children.Add(wordButton);
            }
        }

        private void BuildAlphabetGrid()
        {
            AlphabetGrid.Children.Clear();

            foreach (char letter in allLetters)
            {
                char currentLetter = letter;
                Border letterTile = CreateLetterTile(currentLetter.ToString().ToUpper(), currentLetter);
                AlphabetGrid.Children.Add(letterTile);
            }
        }

        private Border CreateLetterTile(string displayText, char letter)
        {
            Border tile = new Border
            {
                WidthRequest = 52,
                HeightRequest = 52,
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(8) },
                StrokeThickness = 1,
                Stroke = Color.FromArgb("#C8B89A"),
                BackgroundColor = Color.FromArgb("#F5F0E8"),
                Margin = new Thickness(4),
            };

            Label letterLabel = new Label
            {
                Text = displayText,
                FontSize = 20,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#5C4A2A"),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            tile.Content = letterLabel;

            DragGestureRecognizer dragGesture = new DragGestureRecognizer();
            dragGesture.CanDrag = true;

            dragGesture.DragStarting += (sender, e) =>
            {
                draggedLetter = letter;
                draggedTile = tile;
                tile.Opacity = 0.35;
            };

            dragGesture.DropCompleted += (sender, e) =>
            {
                if (tile.IsEnabled)
                {
                    tile.Opacity = 1.0;
                }
            };

            tile.GestureRecognizers.Add(dragGesture);

            return tile;
        }

        private void LoadWord(int wordIndex)
        {
            currentLetterIndex = 0;
            slotList.Clear();
            EntrySlots.Children.Clear();

            WordItem word = wordsList[wordIndex];

            ImageEmoji.Text = word.Emoji;
            WordLabel.Text = word.Word.ToUpper();

            BuildAlphabetGrid();
            BuildWordSelector();

            ProgressBar.Progress = 0;

            for (int i = 0; i < word.Word.Length; i++)
            {
                int slotIndex = i;
                bool isFirstSlot = (i == 0);
                Border slot = CreateSlot(slotIndex, isFirstSlot);

                slotList.Add(slot);
                EntrySlots.Children.Add(slot);
            }

            CelebrationOverlay.IsVisible = false;
        }

        private Border CreateSlot(int slotIndex, bool isActive)
        {
            Color strokeColor;
            Color backgroundColor;
            int strokeThickness;

            if (isActive)
            {
                strokeColor = Color.FromArgb("#378ADD");
                backgroundColor = Color.FromArgb("#E6F1FB");
                strokeThickness = 2;
            }
            else
            {
                strokeColor = Color.FromArgb("#C7C7CC");
                backgroundColor = Color.FromArgb("#F2F2F7");
                strokeThickness = 1;
            }

            Border slot = new Border
            {
                WidthRequest = 44,
                HeightRequest = 52,
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(8) },
                StrokeThickness = strokeThickness,
                Stroke = strokeColor,
                BackgroundColor = backgroundColor,
            };

            Label slotLabel = new Label
            {
                FontSize = 20,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#085041"),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            slot.Content = slotLabel;

            DropGestureRecognizer dropGesture = new DropGestureRecognizer();
            dropGesture.AllowDrop = true;

            dropGesture.DragOver += (sender, e) =>
            {
                if (slotIndex == currentLetterIndex)
                {
                    e.AcceptedOperation = DataPackageOperation.Copy;
                }
                else
                {
                    e.AcceptedOperation = DataPackageOperation.None;
                }
            };

            dropGesture.Drop += (sender, e) =>
            {
                if (slotIndex != currentLetterIndex)
                {
                    return;
                }
                HandleDrop(slotIndex, slot);
            };

            slot.GestureRecognizers.Add(dropGesture);

            return slot;
        }

        private void HandleDrop(int slotIndex, Border slot)
        {
            string word = wordsList[currentWordIndex].Word;
            char expectedLetter = word[slotIndex];

            if (draggedLetter == expectedLetter)
            {
                Label slotLabel = (Label)slot.Content;
                slotLabel.Text = draggedLetter.ToString().ToUpper();

                slot.BackgroundColor = Color.FromArgb("#E1F5EE");
                slot.Stroke = Color.FromArgb("#1D9E75");
                slot.StrokeThickness = 2;

                if (draggedTile != null)
                {
                    draggedTile.IsEnabled = false;
                    draggedTile.Opacity = 0.2;
                    draggedTile = null;
                }

                currentLetterIndex++;
                UpdateProgressBar(word);

                if (currentLetterIndex < word.Length)
                {
                    Border nextSlot = slotList[currentLetterIndex];
                    nextSlot.Stroke = Color.FromArgb("#378ADD");
                    nextSlot.StrokeThickness = 2;
                    nextSlot.BackgroundColor = Color.FromArgb("#E6F1FB");
                }
                else
                {
                    Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(400), ShowCelebration);
                }
            }
            else
            {
                if (draggedTile != null)
                {
                    draggedTile.Opacity = 1.0;
                }

                PlayWrongAnimation(slot);
            }

            draggedLetter = ' ';
        }

        private void UpdateProgressBar(string word)
        {
            double percentage = (double)currentLetterIndex / word.Length;
            ProgressBar.Progress = percentage;
        }

        private async void PlayWrongAnimation(Border slot)
        {
            slot.BackgroundColor = Color.FromArgb("#FCEBEB");
            slot.Stroke = Color.FromArgb("#E24B4A");

            for (int i = 0; i < 3; i++)
            {
                await slot.TranslateTo(-6, 0, 50);
                await slot.TranslateTo(6, 0, 50);
            }

            await slot.TranslateTo(0, 0, 50);

            slot.BackgroundColor = Color.FromArgb("#E6F1FB");
            slot.Stroke = Color.FromArgb("#378ADD");
        }

        private void ShowCelebration()
        {
            string completedWord = wordsList[currentWordIndex].Word.ToUpper();
            BravoSubLabel.Text = "You spelled \"" + completedWord + "\" correctly!";
            CelebrationOverlay.IsVisible = true;

            PlayCelebrationAnimation();
        }

        private async void PlayCelebrationAnimation()
        {
            CelebrationCard.Scale = 0.7;
            await CelebrationCard.ScaleTo(1.05, 250, Easing.CubicOut);
            await CelebrationCard.ScaleTo(1.0, 100);
        }

        private void OnNextWordClicked(object sender, EventArgs e)
        {
            currentWordIndex = (currentWordIndex + 1) % wordsList.Count;
            LoadWord(currentWordIndex);
        }
    }

    public class WordItem
    {
        public string Word { get; set; }
        public string Emoji { get; set; }

        public WordItem(string word, string emoji)
        {
            Word = word;
            Emoji = emoji;
        }
    }
}