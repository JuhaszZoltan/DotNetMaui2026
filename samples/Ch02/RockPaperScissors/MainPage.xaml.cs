namespace RockPaperScissors;

public partial class MainPage : ContentPage
{
    // Ennyi győzelemig tart egy játék.
    const int WinsNeeded = 3;

    // A választás sorszáma egyben a tömb indexe: 0 = kő, 1 = papír, 2 = olló.
    string[] names = { "kő", "papír", "olló" };
    int playerWins = 0;
    int computerWins = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    // A három gomb csak a sorszámában különbözik, a játék menete egy helyen, a Play() metódusban
    // áll.
    private void OnRockClicked(object? sender, EventArgs e)
    {
        Play(0);
    }

    private void OnPaperClicked(object? sender, EventArgs e)
    {
        Play(1);
    }

    private void OnScissorsClicked(object? sender, EventArgs e)
    {
        Play(2);
    }

    private void Play(int player)
    {
        // 0, 1 vagy 2: a felső határ nem tartozik bele.
        int computer = Random.Shared.Next(3);
        computerLabel.Text = $"A gép választása: {names[computer]}";

        bool playerBeatsComputer =
            (player == 0 && computer == 2) ||   // a kő üti az ollót
            (player == 1 && computer == 0) ||   // a papír üti a követ
            (player == 2 && computer == 1);     // az olló üti a papírt

        if (player == computer)
        {
            resultLabel.Text = "Döntetlen";
            resultLabel.TextColor = Colors.Gray;
        }
        else if (playerBeatsComputer)
        {
            playerWins++;
            resultLabel.Text = "Nyertél!";
            resultLabel.TextColor = Colors.Green;
        }
        else
        {
            computerWins++;
            resultLabel.Text = "Vesztettél";
            resultLabel.TextColor = Colors.Red;
        }

        scoreLabel.Text = $"Te {playerWins} : {computerWins} Gép";

        if (playerWins == WinsNeeded || computerWins == WinsNeeded)
        {
            SetGameOver(true);
        }
    }

    // A négy gomb állapotát egyetlen metódus kapcsolja, így nem maradhat ki egyik sem.
    private void SetGameOver(bool isOver)
    {
        rockButton.IsEnabled = !isOver;
        paperButton.IsEnabled = !isOver;
        scissorsButton.IsEnabled = !isOver;
        newGameButton.IsVisible = isOver;
    }

    private void OnNewGameClicked(object? sender, EventArgs e)
    {
        playerWins = 0;
        computerWins = 0;
        scoreLabel.Text = "Te 0 : 0 Gép";
        computerLabel.Text = "";
        resultLabel.Text = "";
        SetGameOver(false);
    }
}
