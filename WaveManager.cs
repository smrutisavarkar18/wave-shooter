using SplashKitSDK;
using System;
using System.Collections.Generic;

namespace WaveShooter
{
    public class WaveManager
    {
        private int          _waveNumber;
        private double       _spawnTimer;
        private double       _announcementTimer;
        private List<Enemy>  _enemies;
        private Queue<Enemy> _spawnQueue;
        private bool         _waveComplete;
        private Random       _rng;

        public int  WaveNumber     => _waveNumber;
        public bool WaveAnnouncing => _announcementTimer > 0;
        public bool WaveComplete   => _waveComplete && _spawnQueue.Count == 0 && _enemies.Count == 0;

        private const double SPAWN_INTERVAL        = 0.8;
        private const double ANNOUNCEMENT_DURATION = 2.0;

        public WaveManager(List<Enemy> enemies)
        {
            _enemies      = enemies;
            _spawnQueue   = new Queue<Enemy>();
            _rng          = new Random();
            _waveNumber   = 0;
            _waveComplete = true;
        }

        public void StartNextWave()
        {
            _waveNumber++;
            _waveComplete      = false;
            _announcementTimer = ANNOUNCEMENT_DURATION;
            _spawnTimer        = 0;
            _spawnQueue        = BuildWave(_waveNumber);
        }

        public void Update()
        {
            double dt = GameManager.DeltaTime;
            if (_announcementTimer > 0) _announcementTimer -= dt;

            if (_spawnQueue.Count > 0)
            {
                _spawnTimer -= dt;
                if (_spawnTimer <= 0)
                {
                    _enemies.Add(_spawnQueue.Dequeue());
                    _spawnTimer = SPAWN_INTERVAL;
                }
            }
            else if (!_waveComplete && _enemies.Count == 0)
            {
                _waveComplete = true;
            }
        }

        public void DrawAnnouncement()
        {
            if (!WaveAnnouncing) return;
            string text = $"WAVE {_waveNumber}";
            SplashKit.DrawText(text, Color.Yellow, "", 52,
                400 - SplashKit.TextWidth(text, "", 52) / 2, 260);
            SplashKit.DrawText("Survive!", Color.White, "", 28,
                400 - SplashKit.TextWidth("Survive!", "", 28) / 2, 325);
        }

        private Queue<Enemy> BuildWave(int wave)
        {
            var list = new List<Enemy>();
            int fast    = 3 + wave * 2;
            int tank    = wave > 1 ? wave - 1 : 0;
            int explode = wave > 2 ? wave - 2 : 0;
            int sniper  = wave > 3 ? wave - 3 : 0;

            for (int i = 0; i < fast;    i++) list.Add(new FastEnemy(    SpawnX(), SpawnY()));
            for (int i = 0; i < tank;    i++) list.Add(new TankEnemy(    SpawnX(), SpawnY()));
            for (int i = 0; i < explode; i++) list.Add(new ExplodingEnemy(SpawnX(), SpawnY()));
            for (int i = 0; i < sniper;  i++) list.Add(new SniperEnemy(  SpawnX(), SpawnY()));

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
            return new Queue<Enemy>(list);
        }

        private double SpawnX() =>
            _rng.Next(2) == 0 ? _rng.Next(-60, -20) : _rng.Next(820, 870);

        private double SpawnY() =>
            _rng.Next(2) == 0 ? _rng.Next(-60, -20) : _rng.Next(620, 670);
    }
}