using SplashKitSDK;
using System;

namespace WaveShooter
{
    public class Player : GameObject
    {
        private int    _health;
        private int    _score;
        private int    _lives;
        private int    _highScore;
        private double _speed;
        private double _shootCooldown;
        private double _invincibleTimer;

        public int  Health        => _health;
        public int  Score         => _score;
        public int  Lives         => _lives;
        public int  HighScore     => _highScore;
        public bool CanShoot      => _shootCooldown <= 0;
        public bool IsInvincible  => _invincibleTimer > 0;

        private const int    MAX_HEALTH     = 100;
        private const double SHOOT_COOLDOWN = 0.25;
        private const double INVINCIBLE_TIME = 1.5;

        public Player(double x, double y) : base(x, y, 30, 30)
        {
            _health          = MAX_HEALTH;
            _score           = 0;
            _lives           = 3;
            _highScore       = 0;
            _speed           = 250;
            _shootCooldown   = 0;
            _invincibleTimer = 0;
        }

        public override void Update()
        {
            double dt = GameManager.DeltaTime;

            if (_shootCooldown   > 0) _shootCooldown   -= dt;
            if (_invincibleTimer > 0) _invincibleTimer -= dt;

            double dx = 0, dy = 0;
            if (SplashKit.KeyDown(KeyCode.WKey)    || SplashKit.KeyDown(KeyCode.UpKey))    dy -= _speed * dt;
            if (SplashKit.KeyDown(KeyCode.SKey)    || SplashKit.KeyDown(KeyCode.DownKey))  dy += _speed * dt;
            if (SplashKit.KeyDown(KeyCode.AKey)    || SplashKit.KeyDown(KeyCode.LeftKey))  dx -= _speed * dt;
            if (SplashKit.KeyDown(KeyCode.DKey)    || SplashKit.KeyDown(KeyCode.RightKey)) dx += _speed * dt;

            double newX = Math.Clamp(X + dx, Width  / 2, 800 - Width  / 2);
            double newY = Math.Clamp(Y + dy, Height / 2, 600 - Height / 2);
            MoveTo(newX, newY);
        }

        public override void Draw()
        {
            if (IsInvincible && (int)(SplashKit.CurrentTicks() / 100) % 2 == 0) return;

            SplashKit.FillTriangle(Color.Cyan, X, Y - 18, X - 14, Y + 14, X + 14, Y + 14);
            SplashKit.FillCircle(Color.DodgerBlue, X, Y + 10, 6);

            double barW = 40;
            double barX = X - barW / 2;
            double barY = Y - 30;
            SplashKit.FillRectangle(Color.DarkRed,    barX, barY, barW, 5);
            SplashKit.FillRectangle(Color.LimeGreen,   barX, barY, barW * _health / MAX_HEALTH, 5);
        }

        public void ResetShootCooldown() => _shootCooldown = SHOOT_COOLDOWN;

        public void TakeDamage(int amount)
        {
            if (IsInvincible) return;
            _health         -= amount;
            _invincibleTimer = INVINCIBLE_TIME;
            if (_health <= 0)
            {
                _health = MAX_HEALTH;
                _lives--;
                if (_lives <= 0) Kill();
            }
        }

        public void AddScore(int points)
        {
            _score += points;
            if (_score > _highScore) _highScore = _score;
        }

        public void SetHighScore(int score) => _highScore = score;

        public void Reset(double x, double y)
        {
            MoveTo(x, y);
            _health          = MAX_HEALTH;
            _score           = 0;
            _lives           = 3;
            _shootCooldown   = 0;
            _invincibleTimer = 0;
        }
    }
}