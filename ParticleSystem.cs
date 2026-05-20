using SplashKitSDK;
using System.Collections.Generic;

namespace WaveShooter
{
    public class ParticleSystem
    {
        private List<Particle> _particles;

        public ParticleSystem()
        {
            _particles = new List<Particle>();
        }

        public void SpawnExplosion(double x, double y, Color colour, int count = 18)
        {
            for (int i = 0; i < count; i++)
                _particles.Add(new Particle(x, y, colour));
        }

        public void SpawnBigExplosion(double x, double y)
        {
            SpawnExplosion(x, y, Color.OrangeRed, 30);
            SpawnExplosion(x, y, Color.Yellow,    20);
            SpawnExplosion(x, y, Color.White,     10);
        }

        public void Update()
        {
            foreach (var p in _particles) p.Update();
            _particles.RemoveAll(p => !p.IsAlive);
        }

        public void Draw()
        {
            foreach (var p in _particles) p.Draw();
        }

        public void Clear() => _particles.Clear();
    }
}