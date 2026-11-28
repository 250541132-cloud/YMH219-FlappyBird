namespace FlappyBird;

public class Player
{
    private const double Gravity = 0.8;
    private const double JumpStrength = -9.5;

    private readonly PictureBox _box;
    private readonly int _startTop;
    private double _y;
    private double _velocity;

    public Player(PictureBox box)
    {
        _box = box;
        _startTop = box.Top;
        _y = box.Top;
    }

    public Rectangle Bounds => _box.Bounds;

    // Space'e basınca kuş yukarı fırlar
    public void Jump()
    {
        _velocity = JumpStrength;
    }

    // Her timer tick'inde çağrılır: yer çekimi hıza eklenir, hız konuma eklenir
    public void Update()
    {
        _velocity += Gravity;
        _y += _velocity;

        if (_y < 0)
        {
            _y = 0;
            _velocity = 0;
        }

        _box.Top = (int)_y;
    }

    public void Reset()
    {
        _y = _startTop;
        _velocity = 0;
        _box.Top = _startTop;
    }
}