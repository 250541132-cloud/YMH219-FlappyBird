namespace FlappyBird;

public partial class Form1 : Form
{
    private readonly Player _player;
    private readonly Obstacle[] _obstacles;
    private readonly GameState _game = new();

    public Form1()
    {
        InitializeComponent();

        _player = new Player(pbBird);
        _obstacles = new[]
        {
            new Obstacle(pbPipeTop1, pbPipeBottom1, pbGround.Top),
            new Obstacle(pbPipeTop2, pbPipeBottom2, pbGround.Top)
        };

        // Olayları kodla bağlıyoruz
        gameTimer.Tick += GameTimer_Tick;
        KeyDown += Form1_KeyDown;
        btnRestart.Click += (s, e) => StartGame();

        StartGame();
    }

    // Yeni oyun / yeniden başlatma
    private void StartGame()
    {
        _game.Reset();
        _player.Reset();

        _obstacles[0].Place(ClientSize.Width);
        _obstacles[1].Place(ClientSize.Width + 400);

        lblScore.Text = "Skor: 0";
        lblGameOver.Visible = false;
        btnRestart.Visible = false;

        lblScore.BringToFront();
        ActiveControl = null;
        gameTimer.Start();
    }

    // Oyun döngüsü: her 20 ms'de bir çalışır
    private void GameTimer_Tick(object? sender, EventArgs e)
    {
        _player.Update();

        foreach (Obstacle obstacle in _obstacles)
        {
            obstacle.Move(_game.PipeSpeed);

            if (obstacle.IsOffScreen)
            {
                obstacle.Place(ClientSize.Width);
            }

            if (obstacle.TryMarkPassed(pbBird.Left))
            {
                _game.AddScore();
                lblScore.Text = $"Skor: {_game.Score}";
            }

            if (obstacle.Collides(_player.Bounds))
            {
                EndGame();
                return;
            }
        }

        if (_player.Bounds.IntersectsWith(pbGround.Bounds))
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        gameTimer.Stop();
        _game.EndGame();

        lblGameOver.Visible = true;
        lblGameOver.BringToFront();
        btnRestart.Visible = true;
        btnRestart.BringToFront();
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if ((e.KeyCode == Keys.Space || e.KeyCode == Keys.Up) && !_game.IsGameOver)
        {
            _player.Jump();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.R && _game.IsGameOver)
        {
            StartGame();
        }
    }
}