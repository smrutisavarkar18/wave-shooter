using SplashKitSDK;

namespace WaveShooter
{
    public class HUD
    {
        private Player      _player;
        private WaveManager _waveManager;

        public HUD(Player player, WaveManager waveManager)
        {
            _player      = player;
            _waveManager = waveManager;
        }

        public void Draw()
        {
            SplashKit.DrawText($"SCORE: {_player.Score}",     Color.White,  "", 20, 10, 10);
            SplashKit.DrawText($"BEST:  {_player.HighScore}", Color.Yellow, "", 20, 10, 34);

            string wt = $"WAVE: {_waveManager.WaveNumber}";
            SplashKit.DrawText(wt, Color.LightBlue, "", 20,
                400 - SplashKit.TextWidth(wt, "", 20) / 2, 10);

            SplashKit.DrawText("LIVES:", Color.White, "", 20, 660, 10);
            for (int i = 0; i < _player.Lives; i++)
            {
                double lx = 720 + i * 22;
                double ly = 20;
                SplashKit.FillTriangle(Color.Cyan, lx, ly - 8, lx - 6, ly + 6, lx + 6, ly + 6);
            }

            SplashKit.DrawText("WASD: Move   SPACE: Shoot   ESC: Quit",
                Color.DimGray, "", 12, 10, 582);
        }
    }
}