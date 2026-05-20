using SplashKitSDK;
using System;
using System.Collections.Generic;

namespace WaveShooter
{
    public class GameManager
    {
        private static GameManager? _instance;
        public  static GameManager Instance => _instance ??= new GameManager();
        public  static double DeltaTime     { get; private set; }

        public  Player         Player      { get; private set; }
        private WaveManager    _waveManager;
        private ParticleSystem _particles;
        private HUD            _hud;

        private List<Enemy>  _enemies;
        private List<Bullet> _playerBullets;
        private List<Bullet> _enemyBullets;

        private GameState _state;
        private double    _betweenWaveTimer;
        private long      _lastTick;

        private const double BETWEEN_WAVE_DELAY = 3.0;

        private static readonly double[] _starX = new double[80];
        private static readonly double[] _starY = new double[80];
        private static bool _starsInit = false;

        private const double BTN_X = 300;
        private const double BTN_Y = 330;
        private const double BTN_W = 200;
        private const double BTN_H = 50;

        private GameManager()
        {
            _enemies       = new List<Enemy>();
            _playerBullets = new List<Bullet>();
            _enemyBullets  = new List<Bullet>();
            _particles     = new ParticleSystem();

            Player       = new Player(400, 300);
            _waveManager = new WaveManager(_enemies);
            _hud         = new HUD(Player, _waveManager);
            _state       = GameState.MainMenu;
            _lastTick    = SplashKit.CurrentTicks();
        }

        public void Run()
        {
            new Window("Wave Shooter", 800, 600);

            while (!SplashKit.WindowCloseRequested("Wave Shooter") &&
                   !SplashKit.KeyTyped(KeyCode.EscapeKey))
            {
                long now  = SplashKit.CurrentTicks();
                DeltaTime = Math.Min((now - _lastTick) / 1000.0, 0.05);
                _lastTick = now;

                SplashKit.ProcessEvents();
                Update();
                Draw();
                SplashKit.RefreshScreen(60);
            }
        }

        private void Update()
        {
            switch (_state)
            {
                case GameState.MainMenu:     UpdateMainMenu();     break;
                case GameState.Playing:      UpdatePlaying();      break;
                case GameState.BetweenWaves: UpdateBetweenWaves(); break;
                case GameState.GameOver:     UpdateGameOver();     break;
            }
        }

        private bool IsStartButtonClicked()
        {
            double mx = SplashKit.MouseX();
            double my = SplashKit.MouseY();
            bool hover = mx >= BTN_X && mx <= BTN_X + BTN_W &&
                         my >= BTN_Y && my <= BTN_Y + BTN_H;
            return hover && SplashKit.MouseClicked(MouseButton.LeftButton);
        }

        private void UpdateMainMenu()
        {
            if (IsStartButtonClicked() || SplashKit.KeyTyped(KeyCode.ReturnKey))
                StartNewGame();
        }

        private void StartNewGame()
        {
            int savedHigh = Player.HighScore;
            Player        = new Player(400, 300);
            Player.SetHighScore(savedHigh);

            _enemies.Clear();
            _playerBullets.Clear();
            _enemyBullets.Clear();
            _particles.Clear();
            _waveManager = new WaveManager(_enemies);
            _hud         = new HUD(Player, _waveManager);
            _waveManager.StartNextWave();
            _state = GameState.Playing;
        }

        private void UpdatePlaying()
        {
            Player.Update();

            if (SplashKit.KeyDown(KeyCode.SpaceKey) && Player.CanShoot)
            {
                Player.ResetShootCooldown();
                _playerBullets.Add(new Bullet(Player.X, Player.Y - 15, Player.X, Player.Y - 200));
            }

            _waveManager.Update();

            foreach (var e in _enemies)
            {
                e.Update();

                if (e is SniperEnemy sniper && sniper.ShouldShoot)
                    _enemyBullets.Add(new Bullet(sniper.X, sniper.Y,
                        Player.X, Player.Y, isEnemyBullet: true));

                if (e is ExplodingEnemy exploder && exploder.HasExploded)
                {
                    _particles.SpawnBigExplosion(exploder.X, exploder.Y);
                    double dx = Player.X - exploder.X;
                    double dy = Player.Y - exploder.Y;
                    if (Math.Sqrt(dx * dx + dy * dy) < 70)
                        Player.TakeDamage(exploder.Damage * 2);
                }

                if (e.IsAlive && !(e is ExplodingEnemy) && e.CollidesWith(Player))
                    Player.TakeDamage(e.Damage);
            }

            foreach (var b in _playerBullets)
            {
                b.Update();
                foreach (var e in _enemies)
                {
                    if (e.IsAlive && b.IsAlive && b.CollidesWith(e))
                    {
                        bool killed = e.TakeDamage(b.Damage);
                        b.Kill();
                        if (killed)
                        {
                            Player.AddScore(e.ScoreValue);
                            _particles.SpawnExplosion(e.X, e.Y, Color.OrangeRed);
                        }
                        else
                        {
                            _particles.SpawnExplosion(e.X, e.Y, Color.White, 5);
                        }
                    }
                }
            }

            foreach (var b in _enemyBullets)
            {
                b.Update();
                if (b.IsAlive && b.CollidesWith(Player))
                {
                    Player.TakeDamage(b.Damage);
                    b.Kill();
                    _particles.SpawnExplosion(Player.X, Player.Y, Color.Cyan, 8);
                }
            }

            _particles.Update();
            _enemies.RemoveAll(e => !e.IsAlive);
            _playerBullets.RemoveAll(b => !b.IsAlive);
            _enemyBullets.RemoveAll(b => !b.IsAlive);

            if (!Player.IsAlive)
            {
                _particles.SpawnBigExplosion(Player.X, Player.Y);
                _state = GameState.GameOver;
                return;
            }

            if (_waveManager.WaveComplete)
            {
                _betweenWaveTimer = BETWEEN_WAVE_DELAY;
                _state = GameState.BetweenWaves;
            }
        }

        private void UpdateBetweenWaves()
        {
            _betweenWaveTimer -= DeltaTime;
            _particles.Update();
            if (_betweenWaveTimer <= 0)
            {
                _waveManager.StartNextWave();
                _state = GameState.Playing;
            }
        }

        private void UpdateGameOver()
        {
            _particles.Update();
            if (IsStartButtonClicked() || SplashKit.KeyTyped(KeyCode.ReturnKey))
                _state = GameState.MainMenu;
        }

        private void Draw()
        {
            SplashKit.ClearScreen(Color.Black);
            DrawStarfield();

            switch (_state)
            {
                case GameState.MainMenu:     DrawMainMenu();     break;
                case GameState.Playing:      DrawPlaying();      break;
                case GameState.BetweenWaves: DrawBetweenWaves(); break;
                case GameState.GameOver:     DrawGameOver();     break;
            }
        }

        private void DrawStartButton(string label)
        {
            double mx = SplashKit.MouseX();
            double my = SplashKit.MouseY();
            bool hover = mx >= BTN_X && mx <= BTN_X + BTN_W &&
                         my >= BTN_Y && my <= BTN_Y + BTN_H;

            Color fill    = hover ? Color.LimeGreen : Color.DarkGreen;
            Color outline  = hover ? Color.White     : Color.LimeGreen;

            SplashKit.FillRectangle(fill,    BTN_X,     BTN_Y,     BTN_W,     BTN_H);
            SplashKit.DrawRectangle(outline, BTN_X,     BTN_Y,     BTN_W,     BTN_H);

            int fontSize = 22;
            double textW = SplashKit.TextWidth(label, "", fontSize);
            double textX = BTN_X + (BTN_W - textW) / 2;
            double textY = BTN_Y + (BTN_H - fontSize) / 2;
            SplashKit.DrawText(label, Color.White, "", fontSize, textX, textY);
        }

        private void DrawPlayAgainButton()
        {
            double mx = SplashKit.MouseX();
            double my = SplashKit.MouseY();
            bool hover = mx >= BTN_X && mx <= BTN_X + BTN_W &&
                         my >= BTN_Y && my <= BTN_Y + BTN_H;

            Color fill   = hover ? Color.DodgerBlue : Color.DarkBlue;
            Color outline = hover ? Color.White      : Color.DodgerBlue;

            SplashKit.FillRectangle(fill,    BTN_X, BTN_Y, BTN_W, BTN_H);
            SplashKit.DrawRectangle(outline, BTN_X, BTN_Y, BTN_W, BTN_H);

            int fontSize = 20;
            string label = "PLAY AGAIN";
            double textW = SplashKit.TextWidth(label, "", fontSize);
            double textX = BTN_X + (BTN_W - textW) / 2;
            double textY = BTN_Y + (BTN_H - fontSize) / 2;
            SplashKit.DrawText(label, Color.White, "", fontSize, textX, textY);
        }

        private void DrawPlaying()
        {
            foreach (var e in _enemies)       e.Draw();
            foreach (var b in _playerBullets) b.Draw();
            foreach (var b in _enemyBullets)  b.Draw();
            _particles.Draw();
            Player.Draw();
            _hud.Draw();
            _waveManager.DrawAnnouncement();
        }

        private void DrawBetweenWaves()
        {
            _particles.Draw();
            Player.Draw();
            _hud.Draw();
            string msg1 = $"Wave {_waveManager.WaveNumber} Complete!";
            string msg2 = $"Next wave in {Math.Ceiling(_betweenWaveTimer)}...";
            SplashKit.DrawText(msg1, Color.LimeGreen, "", 42,
                400 - SplashKit.TextWidth(msg1, "", 42) / 2, 240);
            SplashKit.DrawText(msg2, Color.White, "", 24,
                400 - SplashKit.TextWidth(msg2, "", 24) / 2, 300);
        }

        private void DrawMainMenu()
        {
            string title = "WAVE SHOOTER";
            SplashKit.DrawText(title, Color.Cyan, "", 64,
                400 - SplashKit.TextWidth(title, "", 64) / 2, 140);

            SplashKit.DrawText("A wave-based survival shooter", Color.LightGray, "", 20,
                400 - SplashKit.TextWidth("A wave-based survival shooter", "", 20) / 2, 222);

            DrawStartButton("START GAME");

            SplashKit.DrawText("WASD / Arrows: Move    SPACE: Shoot    ESC: Quit",
                Color.DimGray, "", 14,
                400 - SplashKit.TextWidth("WASD / Arrows: Move    SPACE: Shoot    ESC: Quit", "", 14) / 2,
                402);

            SplashKit.DrawText("Enemy Types:", Color.White, "", 14, 80, 440);
            SplashKit.FillTriangle(Color.OrangeRed, 96, 468, 86, 480, 106, 480);
            SplashKit.FillTriangle(Color.OrangeRed, 96, 492, 86, 480, 106, 480);
            SplashKit.DrawText("Fast (10pts)", Color.OrangeRed, "", 13, 114, 479);

            SplashKit.FillRectangle(Color.DarkSlateGray, 230, 468, 22, 22);
            SplashKit.DrawText("Tank (30pts)", Color.Gray, "", 13, 260, 476);

            SplashKit.FillCircle(Color.DarkOrange, 388, 480, 11);
            SplashKit.FillCircle(Color.Yellow,     388, 480,  5);
            SplashKit.DrawText("Bomber (20pts)", Color.DarkOrange, "", 13, 406, 476);

            SplashKit.FillCircle(Color.MediumPurple, 566, 480, 10);
            SplashKit.DrawText("Sniper (25pts)", Color.MediumPurple, "", 13, 584, 476);
        }

        private void DrawGameOver()
        {
            _particles.Draw();
            SplashKit.DrawText("GAME OVER", Color.Red, "", 64,
                400 - SplashKit.TextWidth("GAME OVER", "", 64) / 2, 160);
            SplashKit.DrawText($"Final Score:  {Player.Score}", Color.White, "", 26,
                400 - SplashKit.TextWidth($"Final Score:  {Player.Score}", "", 26) / 2, 260);
            SplashKit.DrawText($"Best Score:   {Player.HighScore}", Color.Yellow, "", 22,
                400 - SplashKit.TextWidth($"Best Score:   {Player.HighScore}", "", 22) / 2, 298);
            SplashKit.DrawText($"Wave Reached: {_waveManager.WaveNumber}", Color.LightBlue, "", 20,
                400 - SplashKit.TextWidth($"Wave Reached: {_waveManager.WaveNumber}", "", 20) / 2, 332);

            DrawPlayAgainButton();
        }

        private void DrawStarfield()
        {
            if (!_starsInit)
            {
                Random rng = new Random(42);
                for (int i = 0; i < 80; i++)
                {
                    _starX[i] = rng.Next(800);
                    _starY[i] = rng.Next(600);
                }
                _starsInit = true;
            }
            for (int i = 0; i < 80; i++)
            {
                _starY[i] += DeltaTime * (10 + i % 3 * 8);
                if (_starY[i] > 600) _starY[i] = 0;
                int b = 120 + i % 3 * 45;
                SplashKit.FillCircle(SplashKit.RGBColor(b, b, b), _starX[i], _starY[i], 1 + i % 2);
            }
        }
    }
}