using SplashKitSDK;
using System.Collections.Generic;

namespace BreakoutGame
{
    public enum GameState { Playing, Paused, GameOver, Win }

    public class Game
    {
        private Window _window;
        private Ball _ball;
        private Paddle _paddle;
        private List<Brick> _bricks;
        private List<PowerUp> _powerUps;
        private int _score;
        private int _lives;
        private GameState _state;
        private const int WINDOW_WIDTH = 800;
        private const int WINDOW_HEIGHT = 600;

        public Game()
        {
            _window = new Window("Breakout", WINDOW_WIDTH, WINDOW_HEIGHT);
            _ball = new Ball(WINDOW_WIDTH / 2, WINDOW_HEIGHT / 2);
            _paddle = new Paddle(WINDOW_WIDTH / 2 - 50, WINDOW_HEIGHT - 40, WINDOW_WIDTH);
            _bricks = new List<Brick>();
            _powerUps = new List<PowerUp>();
            _score = 0;
            _lives = 3;
            _state = GameState.Playing;
            InitBricks();
        }

        private void InitBricks()
        {
            Color[] rowColors = { Color.Red, Color.Orange, Color.Yellow, Color.Green, Color.Blue };
            for (int row = 0; row < 5; row++)
                for (int col = 0; col < 10; col++)
                {
                    float x = 30 + col * 75;
                    float y = 60 + row * 30;
                    if (SplashKit.Rnd(4) == 0)
                        _bricks.Add(new PowerUpBrick(x, y, 70, 25));
                    else
                        _bricks.Add(new Brick(x, y, 70, 25, rowColors[row]));
                }
        }

        private PowerUp CreatePowerUp(PowerUpType type, float x, float y)
        {
            switch (type)
            {
                case PowerUpType.WidenPaddle: return new WidenPaddlePowerUp(x, y);
                case PowerUpType.SlowBall:    return new SlowBallPowerUp(x, y);
                default:                      return new ExtraLifePowerUp(x, y);
            }
        }

        public void Run()
        {
            while (!SplashKit.WindowCloseRequested("Breakout"))
            {
                SplashKit.ProcessEvents();
                Update();
                Draw();
                SplashKit.RefreshScreen(60);
            }
        }

        private void Restart()
        {
            _ball = new Ball(WINDOW_WIDTH / 2, WINDOW_HEIGHT / 2);
            _paddle = new Paddle(WINDOW_WIDTH / 2 - 50, WINDOW_HEIGHT - 40, WINDOW_WIDTH);
            _bricks.Clear();
            _powerUps.Clear();
            _score = 0;
            _lives = 3;
            _state = GameState.Playing;
            InitBricks();
        }

        private void Update()
        {
            if (SplashKit.KeyTyped(KeyCode.PKey) && _state == GameState.Playing)
                _state = GameState.Paused;
            else if (SplashKit.KeyTyped(KeyCode.PKey) && _state == GameState.Paused)
                _state = GameState.Playing;

            if (SplashKit.KeyTyped(KeyCode.RKey) &&
                (_state == GameState.GameOver || _state == GameState.Win))
                Restart();

            if (_state != GameState.Playing) return;

            _paddle.Update();
            _ball.Update(WINDOW_WIDTH, WINDOW_HEIGHT);

            if (_ball.CollidesWith(_paddle.GetRectangle()))
                _ball.BounceOffPaddle(_paddle.GetCenterX());

            List<Brick> toRemove = new List<Brick>();
            foreach (Brick brick in _bricks)
            {
                if (_ball.CollidesWith(brick.GetRectangle()))
                {
                    _ball.BounceVertical();
                    brick.Hit();
                    if (brick.IsDestroyed())
                    {
                        _score += brick.GetPoints();
                        if (brick is PowerUpBrick pub)
                            _powerUps.Add(CreatePowerUp(pub.GetPowerUpType(), brick.GetCenterX(), brick.GetCenterY()));
                        toRemove.Add(brick);
                    }
                    break;
                }
            }
            foreach (Brick b in toRemove) _bricks.Remove(b);

            List<PowerUp> puRemove = new List<PowerUp>();
            foreach (PowerUp pu in _powerUps)
            {
                pu.Fall();
                if (pu.CollidesWith(_paddle.GetRectangle()))
                {
                    pu.ApplyEffect(_paddle, _ball);
                    if (pu is ExtraLifePowerUp) _lives++;
                    puRemove.Add(pu);
                }
                else if (pu.IsOutOfBounds(WINDOW_HEIGHT))
                    puRemove.Add(pu);
            }
            foreach (PowerUp pu in puRemove) _powerUps.Remove(pu);

            if (_ball.IsOutOfBounds(WINDOW_HEIGHT))
            {
                _lives--;
                _paddle.ResetWidth();
                if (_lives <= 0) _state = GameState.GameOver;
                else _ball.Reset(WINDOW_WIDTH / 2, WINDOW_HEIGHT / 2);
            }

            if (_bricks.Count == 0) _state = GameState.Win;
        }

        private void Draw()
        {
            SplashKit.ClearScreen(Color.Black);
            if (_state == GameState.Playing || _state == GameState.Paused)
            {
                _ball.Draw();
                _paddle.Draw();
                foreach (Brick b in _bricks) b.Draw();
                foreach (PowerUp pu in _powerUps) pu.Draw();
                SplashKit.DrawText("Score: " + _score, Color.White, 10, 10);
                SplashKit.DrawText("Lives: " + _lives, Color.White, WINDOW_WIDTH - 100, 10);
                if (_state == GameState.Paused)
                    SplashKit.DrawText("PAUSED", Color.Yellow, WINDOW_WIDTH / 2 - 30, WINDOW_HEIGHT / 2);
            }
            else if (_state == GameState.GameOver)
            {
                SplashKit.DrawText("GAME OVER", Color.Red, WINDOW_WIDTH / 2 - 55, WINDOW_HEIGHT / 2 - 30);
                SplashKit.DrawText("Score: " + _score, Color.White, WINDOW_WIDTH / 2 - 40, WINDOW_HEIGHT / 2 + 10);
                SplashKit.DrawText("Press R to restart", Color.Gray, WINDOW_WIDTH / 2 - 75, WINDOW_HEIGHT / 2 + 45);
            }
            else if (_state == GameState.Win)
            {
                SplashKit.DrawText("YOU WIN!", Color.Green, WINDOW_WIDTH / 2 - 45, WINDOW_HEIGHT / 2 - 30);
                SplashKit.DrawText("Score: " + _score, Color.White, WINDOW_WIDTH / 2 - 40, WINDOW_HEIGHT / 2 + 10);
                SplashKit.DrawText("Press R to restart", Color.Gray, WINDOW_WIDTH / 2 - 75, WINDOW_HEIGHT / 2 + 45);
            }
        }
    }
}