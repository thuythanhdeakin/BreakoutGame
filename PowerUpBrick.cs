using SplashKitSDK;

namespace BreakoutGame
{
    public class PowerUpBrick : Brick
    {
        private PowerUpType _powerUpType;

        public PowerUpBrick(float x, float y, float width, float height)
            : base(x, y, width, height, Color.Gold, 1, 30)
        {
            // Randomly assign a power-up type
            int rand = SplashKit.Rnd(3);
            _powerUpType = (PowerUpType)rand;
        }

        public override void Draw()
        {
            if (_destroyed) return;
            SplashKit.FillRectangle(Color.Gold, _x, _y, _width, _height);
            SplashKit.DrawRectangle(Color.Orange, _x, _y, _width, _height);

            // Draw a "?" to indicate power-up
            SplashKit.DrawText("?", Color.Black, _x + _width / 2 - 4, _y + 4);
        }

        public PowerUpType GetPowerUpType() => _powerUpType;
    }

    public enum PowerUpType
    {
        WidenPaddle,
        SlowBall,
        MultiBall
    }
}