using SplashKitSDK;

namespace BreakoutGame
{
    // Abstract base class - demonstrates abstraction
    public abstract class PowerUp
    {
        protected float _x, _y;
        protected const float SPEED = 3.0f;
        protected const int SIZE = 20;
        protected bool _collected;

        public PowerUp(float x, float y)
        {
            _x = x;
            _y = y;
            _collected = false;
        }

        public void Fall()
        {
            _y += SPEED;
        }

        // Polymorphism: each subclass applies its own effect
        public abstract void ApplyEffect(Paddle paddle, Ball ball);

        // Polymorphism: each subclass draws itself differently
        public abstract void Draw();

        public bool CollidesWith(Rectangle rect)
        {
            return _x + SIZE > rect.X &&
                   _x < rect.X + rect.Width &&
                   _y + SIZE > rect.Y &&
                   _y < rect.Y + rect.Height;
        }

        public bool IsOutOfBounds(int windowHeight) => _y > windowHeight;
        public bool IsCollected() => _collected;
        public void Collect() => _collected = true;
    }

    // Subclass 1: Widens the paddle
    public class WidenPaddlePowerUp : PowerUp
    {
        public WidenPaddlePowerUp(float x, float y) : base(x, y) { }

        public override void ApplyEffect(Paddle paddle, Ball ball)
        {
            paddle.Widen();
        }

        public override void Draw()
        {
            SplashKit.FillRectangle(Color.Cyan, _x, _y, SIZE, SIZE);
            SplashKit.DrawText("W", Color.Black, _x + 5, _y + 4);
        }
    }

    // Subclass 2: Slows the ball down
    public class SlowBallPowerUp : PowerUp
    {
        public SlowBallPowerUp(float x, float y) : base(x, y) { }

        public override void ApplyEffect(Paddle paddle, Ball ball)
        {
            ball.SlowDown();
        }

        public override void Draw()
        {
            SplashKit.FillRectangle(Color.LightBlue, _x, _y, SIZE, SIZE);
            SplashKit.DrawText("S", Color.Black, _x + 5, _y + 4);
        }
    }

    // Subclass 3: Adds an extra life
    public class ExtraLifePowerUp : PowerUp
    {
        public ExtraLifePowerUp(float x, float y) : base(x, y) { }

        public override void ApplyEffect(Paddle paddle, Ball ball)
        {
            // Effect handled in Game.cs (adds a life)
        }

        public override void Draw()
        {
            SplashKit.FillRectangle(Color.LightGreen, _x, _y, SIZE, SIZE);
            SplashKit.DrawText("+", Color.Black, _x + 5, _y + 4);
        }
    }
}