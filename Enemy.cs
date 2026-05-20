using SplashKitSDK;
using System;

namespace WaveShooter
{
    public abstract class Enemy : GameObject
    {
        protected double _speed;
        protected int    _health;
        protected int    _scoreValue;
        protected int    _damage;
        protected Color  _colour;

        public int ScoreValue => _scoreValue;
        public int Damage     => _damage;

        protected Enemy(double x, double y, double size,
                        double speed, int health, int scoreValue, int damage, Color colour)
            : base(x, y, size, size)
        {
            _speed      = speed;
            _health     = health;
            _scoreValue = scoreValue;
            _damage     = damage;
            _colour     = colour;
        }

        public override void Update()
        {
            MoveTowardPlayer(GameManager.Instance.Player);
        }

        protected void MoveTowardPlayer(Player player)
        {
            double dt  = GameManager.DeltaTime;
            double dx  = player.X - X;
            double dy  = player.Y - Y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            if (len == 0) return;
            MoveBy(dx / len * _speed * dt, dy / len * _speed * dt);
        }

        public override void Draw()
        {
            DrawSelf();
            for (int i = 0; i < _health; i++)
                SplashKit.FillCircle(Color.White, X - (_health * 5) / 2.0 + i * 6, Y - Width / 2 - 8, 2);
        }

        protected abstract void DrawSelf();

        public bool TakeDamage(int amount)
        {
            _health -= amount;
            if (_health <= 0) { Kill(); return true; }
            return false;
        }
    }

    public class FastEnemy : Enemy
    {
        public FastEnemy(double x, double y)
            : base(x, y, 20, 180, 1, 10, 10, Color.OrangeRed) { }

        protected override void DrawSelf()
        {
            SplashKit.FillTriangle(_colour, X, Y - 12, X - 10, Y, X + 10, Y);
            SplashKit.FillTriangle(_colour, X, Y + 12, X - 10, Y, X + 10, Y);
        }
    }

    public class TankEnemy : Enemy
    {
        public TankEnemy(double x, double y)
            : base(x, y, 40, 70, 4, 30, 30, Color.DarkSlateGray) { }

        protected override void DrawSelf()
        {
            SplashKit.FillRectangle(_colour,    X - 18, Y - 18, 36, 36);
            SplashKit.FillRectangle(Color.Gray, X - 12, Y - 12, 24, 24);
            SplashKit.FillRectangle(Color.DimGray, X - 3, Y - 24, 6, 14);
        }
    }

    public class ExplodingEnemy : Enemy
    {
        private double _pulseTimer;
        public bool HasExploded { get; private set; }

        public ExplodingEnemy(double x, double y)
            : base(x, y, 28, 110, 2, 20, 20, Color.DarkOrange)
        {
            _pulseTimer = 0;
            HasExploded = false;
        }

        public override void Update()
        {
            _pulseTimer += GameManager.DeltaTime;
            MoveTowardPlayer(GameManager.Instance.Player);

            double dx = GameManager.Instance.Player.X - X;
            double dy = GameManager.Instance.Player.Y - Y;
            if (Math.Sqrt(dx * dx + dy * dy) < 40)
            {
                HasExploded = true;
                Kill();
            }
        }

        protected override void DrawSelf()
        {
            double pulse = 14 + Math.Sin(_pulseTimer * 8) * 4;
            SplashKit.FillCircle(Color.DarkOrange, X, Y, pulse);
            SplashKit.FillCircle(Color.Yellow,     X, Y, pulse * 0.5);
            SplashKit.DrawCircle(Color.Red,        X, Y, 38);
        }
    }

    public class SniperEnemy : Enemy
    {
        private double _shootTimer;
        private const double SHOOT_INTERVAL  = 2.5;
        private const double PREFERRED_DIST  = 280;

        public bool ShouldShoot { get; private set; }

        public SniperEnemy(double x, double y)
            : base(x, y, 24, 90, 2, 25, 15, Color.MediumPurple)
        {
            _shootTimer = SHOOT_INTERVAL;
            ShouldShoot = false;
        }

        public override void Update()
        {
            ShouldShoot = false;
            double dt   = GameManager.DeltaTime;
            _shootTimer -= dt;

            Player p    = GameManager.Instance.Player;
            double dx   = p.X - X;
            double dy   = p.Y - Y;
            double dist = Math.Sqrt(dx * dx + dy * dy);

            if (dist > 0)
            {
                if (dist < PREFERRED_DIST - 20)
                    MoveBy(-dx / dist * _speed * dt, -dy / dist * _speed * dt);
                else if (dist > PREFERRED_DIST + 20)
                    MoveBy( dx / dist * _speed * dt,  dy / dist * _speed * dt);
            }

            if (_shootTimer <= 0) { ShouldShoot = true; _shootTimer = SHOOT_INTERVAL; }
        }

        protected override void DrawSelf()
        {
            SplashKit.FillCircle(_colour,    X, Y, 12);
            SplashKit.DrawCircle(Color.White, X, Y, 14);
            SplashKit.FillCircle(Color.White, X, Y, 3);
        }
    }
}