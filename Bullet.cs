using SplashKitSDK;
using System;

namespace WaveShooter
{
    public class Bullet : GameObject
    {
        private double _dx;
        private double _dy;
        private double _speed;
        private bool   _isEnemyBullet;
        public int Damage { get; private set; }

        public Bullet(double x, double y, double targetX, double targetY, bool isEnemyBullet = false)
            : base(x, y, 8, 8)
        {
            _isEnemyBullet = isEnemyBullet;
            _speed         = isEnemyBullet ? 220 : 480;
            Damage         = isEnemyBullet ? 15  : 1;

            double dx  = targetX - x;
            double dy  = targetY - y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            _dx = len > 0 ? dx / len : 0;
            _dy = len > 0 ? dy / len : -1;
        }

        public override void Update()
        {
            double dt = GameManager.DeltaTime;
            MoveBy(_dx * _speed * dt, _dy * _speed * dt);
            if (X < -10 || X > 810 || Y < -10 || Y > 610) Kill();
        }

        public override void Draw()
        {
            if (_isEnemyBullet)
            {
                SplashKit.FillCircle(Color.Magenta, X, Y, 5);
                SplashKit.DrawCircle(Color.White,   X, Y, 6);
            }
            else
            {
                SplashKit.FillCircle(Color.Yellow, X, Y, 4);
                SplashKit.FillCircle(Color.White,  X, Y, 2);
            }
        }
    }
}