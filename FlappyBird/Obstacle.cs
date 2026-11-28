namespace FlappyBird;

public class Obstacle
{
    private static readonly Random Rng = new();

    private readonly PictureBox _top;
    private readonly PictureBox _bottom;
    private readonly int _groundTop;
    private readonly int _gap;

    public Obstacle(PictureBox top, PictureBox bottom, int groundTop, int gap = 150)
    {
        _top = top;
        _bottom = bottom;
        _groundTop = groundTop;
        _gap = gap;
    }

    public bool Passed { get; private set; }

    public bool IsOffScreen => _top.Right < 0;

    // Engeli verilen x konumuna koyar, boşluğun yüksekliğini rastgele seçer
    public void Place(int left)
    {
        Passed = false;

        int topHeight = Rng.Next(50, _groundTop - _gap - 50);

        _top.Left = left;
        _top.Top = 0;
        _top.Height = topHeight;

        _bottom.Left = left;
        _bottom.Top = topHeight + _gap;
        _bottom.Height = _groundTop - _bottom.Top;
    }

    // Sağdan sola hareket
    public void Move(int speed)
    {
        _top.Left -= speed;
        _bottom.Left -= speed;
    }

    public bool Collides(Rectangle rect)
    {
        return rect.IntersectsWith(_top.Bounds) || rect.IntersectsWith(_bottom.Bounds);
    }

    // Kuş engeli geçtiyse bir kez true döner (aynı engel iki kez sayılmaz)
    public bool TryMarkPassed(int birdLeft)
    {
        if (!Passed && _top.Right < birdLeft)
        {
            Passed = true;
            return true;
        }
        return false;
    }
}