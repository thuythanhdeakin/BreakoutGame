using SplashKitSDK;

namespace BreakoutGame
{
    public class Ball
    {
        private float _x, _y;
        private float _speedX, _speedY;
        private const int RADIUS = 8;
        private const float BASE_SPEED = 5.0f;

        public Ball(float x, float y)
        {
            _x = x;
            _y = y;
            _speedX = BASE_SPEED;
            _speedY = -BASE_SPEED;
        }

        public void Update(int windowWidth, int windowHeight)
        {
            _x += _speedX;
            _y += _speedY;

            if (_x - RADIUS <= 0 || _x + RADIUS >= windowWidth)
                _speedX = -_speedX;

            if (_y - RADIUS <= 0)
                _speedY = -_speedY;
        }

        public void BounceVertical()
        {
            _speedY = -_speedY;
        }

        public void BounceOffPaddle(float paddleCenterX)
        {
            float offset = (_x - paddleCenterX) / 50.0f;
            _speedX = BASE_SPEED * offset * 1.5f;
            _speedY = -System.Math.Abs(_speedY);
        }

        public void SlowDown()
        {
            _speedX *= 0.6f;
            _speedY *= 0.6f;
        }

        public bool CollidesWith(Rectangle rect)
        {
            return _x + RADIUS > rect.X &&
                   _x - RADIUS < rect.X + rect.Width &&
                   _y + RADIUS > rect.Y &&
                   _y - RADIUS < rect.Y + rect.Height;
        }

        public bool IsOutOfBounds(int windowHeight)
        {
            return _y - RADIUS > windowHeight;
        }

        public void Reset(float x, float y)
        {
            _x = x;
            _y = y;
            _speedX = BASE_SPEED;
            _speedY = -BASE_SPEED;
        }

        public void Draw()
        {
            SplashKit.FillCircle(Color.White, _x, _y, RADIUS);
        }

        public float X => _x;
        public float Y => _y;
    }
}