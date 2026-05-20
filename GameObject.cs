using SplashKitSDK;

namespace WaveShooter
{
    public abstract class GameObject
    {
        private double _x;
        private double _y;
        private bool _isAlive;

        public double X => _x;
        public double Y => _y;
        public bool IsAlive => _isAlive;
        public double Width  { get; protected set; }
        public double Height { get; protected set; }

        protected GameObject(double x, double y, double width, double height)
        {
            _x       = x;
            _y       = y;
            Width    = width;
            Height   = height;
            _isAlive = true;
        }

        public abstract void Draw();
        public abstract void Update();

        public void MoveTo(double x, double y) { _x = x; _y = y; }
        public void MoveBy(double dx, double dy) { _x += dx; _y += dy; }
        public void Kill() => _isAlive = false;

        public Circle BoundingCircle => SplashKit.CircleAt(_x, _y, Width / 2.0);

        public bool CollidesWith(GameObject other) =>
            SplashKit.CirclesIntersect(BoundingCircle, other.BoundingCircle);
    }
}