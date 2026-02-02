using System;

namespace Lab05_Interface
{
    public class Vector2D : IVecto
    {
        public float X { get; set; }
        public float Y { get; set; }

        public Vector2D(float x, float y)
        {
            X = x; Y = y;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Vector2D({X}, {Y}) - Độ dài: {Modulus():F2}");
        }

        public float Modulus()
        {
            return (float)Math.Sqrt(X * X + Y * Y);
        }

        public IVecto Add(IVecto other)
        {
            if (other is Vector2D)
            {
                Vector2D v = (Vector2D)other;
                return new Vector2D(this.X + v.X, this.Y + v.Y);
            }
            return null;
        }

        public IVecto Subtract(IVecto other)
        {
            if (other is Vector2D)
            {
                Vector2D v = (Vector2D)other;
                return new Vector2D(this.X - v.X, this.Y - v.Y);
            }
            return null;
        }

        public float DotProduct(IVecto other)
        {
            if (other is Vector2D)
            {
                Vector2D v = (Vector2D)other;
                return (this.X * v.X) + (this.Y * v.Y);
            }
            return 0;
        }

        public object Clone()
        {
            return new Vector2D(this.X, this.Y);
        }

        public int CompareTo(object obj)
        {
            IVecto other = obj as IVecto;
            if (other == null) return 1;

            if (this.Modulus() > other.Modulus()) return 1;
            if (this.Modulus() < other.Modulus()) return -1;
            return 0;
        }
    }
}