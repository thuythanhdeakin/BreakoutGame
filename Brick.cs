using SplashKitSDK;

namespace BreakoutGame
{
    public class Brick
    {
        protected float _x, _y, _width, _height;
        protected Color _color;
        protected int _health;
        protected int _points;
        protected bool _destroyed;

        public Brick(float x, float y, float width, float height, Color color, int health = 1, int points = 10)
        {
            _x = x;
            _y = y;
            _width = width;
            _height = height;
            _color = color;
            _health = health;
            _points = points;
            _destroyed = false;
        }

        public virtual void Hit()
        {
            _health--;
            if (_health <= 0)
                _destroyed = true;
        }

        public virtual void Draw()
        {
            if (_destroyed) return;
            SplashKit.FillRectangle(_color, _x, _y, _width, _height);
            SplashKit.DrawRectangle(Color.Black, _x, _y, _width, _height);

            // Show cracks when health is low
            if (_health == 2)
                SplashKit.DrawLine(Color.Black, _x + 10, _y + 5, _x + 20, _y + 15);
        }

        public Rectangle GetRectangle()
        {
            return SplashKit.RectangleFrom(_x, _y, _width, _height);
        }

        public bool IsDestroyed() => _destroyed;
        public int GetPoints() => _points;
        public float GetCenterX() => _x + _width / 2;
        public float GetCenterY() => _y + _height / 2;
    }
}