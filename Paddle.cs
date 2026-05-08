using SplashKitSDK;

namespace BreakoutGame
{
    public class Paddle
    {
        private float _x, _y;
        private float _width;
        private const int HEIGHT = 15;
        private const float BASE_SPEED = 7.0f;
        private float _speed;
        private int _windowWidth;

        public Paddle(float x, float y, int windowWidth)
        {
            _x = x;
            _y = y;
            _width = 100;
            _speed = BASE_SPEED;
            _windowWidth = windowWidth;
        }

        public void Update()
        {
            if (SplashKit.KeyDown(KeyCode.LeftKey) && _x > 0)
                _x -= _speed;

            if (SplashKit.KeyDown(KeyCode.RightKey) && _x + _width < _windowWidth)
                _x += _speed;
        }

        public void Widen()
        {
            _width = 160;
        }

        public void ResetWidth()
        {
            _width = 100;
        }

        public Rectangle GetRectangle()
        {
            return SplashKit.RectangleFrom(_x, _y, _width, HEIGHT);
        }

        public float GetCenterX()
        {
            return _x + _width / 2.0f;
        }

        public void Draw()
        {
            SplashKit.FillRectangle(Color.White, _x, _y, _width, HEIGHT);
        }
    }
}