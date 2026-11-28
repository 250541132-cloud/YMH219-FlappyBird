namespace FlappyBird;

public class GameState
{
    private const int InitialSpeed = 5;
    private const int MaxSpeed = 12;

    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }
    public int PipeSpeed { get; private set; } = InitialSpeed;

    // Skor artar; her 5 puanda hız bir artar (seviye ilerledikçe zorlaşır)
    public void AddScore()
    {
        Score++;
        if (Score % 5 == 0 && PipeSpeed < MaxSpeed)
        {
            PipeSpeed++;
        }
    }

    public void EndGame()
    {
        IsGameOver = true;
    }

    public void Reset()
    {
        Score = 0;
        IsGameOver = false;
        PipeSpeed = InitialSpeed;
    }
}