using SplashKitSDK;
using System;

namespace WaveShooter
{
    public class Particle : GameObject
    {
        private double _dx;
        private double _dy;
        private double _lifetime;
        private double _maxLifetime;
        private Color  _colour;
        private double _radius;

        public Particle(double x, double y, Color colour, double radius = 4)
            : base(x, y, radius * 2, radius * 2)
        {
            Random rng   = new Random();
            double angle = rng.NextDouble() * Math.PI * 2;
            double speed = rng.NextDouble() * 180 + 60;

            _dx          = Math.Cos(angle) * speed;
            _dy          = Math.Sin(angle) * speed;
            _maxLifetime = rng.NextDouble() * 0.4 + 0.2;
            _lifetime    = _maxLifetime;
            _colour      = colour;
            _radius      = radius;
        }

        public override void Update()
        {
            double dt = GameManager.DeltaTime;
            _lifetime -= dt;
            if (_lifetime <= 0) { Kill(); return; }
            MoveBy(_dx * dt, _dy * dt);
            _dx *= 0.93;
            _dy *= 0.93;
        }

        public override void Draw()
        {
            double r = _radius * (_lifetime / _maxLifetime);
            if (r < 0.5) return;
            SplashKit.FillCircle(_colour, X, Y, r);
        }
    }
}