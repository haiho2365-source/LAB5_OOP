using System;

namespace Lab05_Interface
{
    public class Vector3D : IVecto
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }

        public Vector3D(float x, float y, float z)
        {
            X = x; Y = y; Z = z;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Vector3D({X}, {Y}, {Z}) - Độ dài: {Modulus():F2}");
        }

        public float Modulus()
        {
            return (float)Math.Sqrt(X * X + Y * Y + Z * Z);
        }

        public IVecto Add(IVecto other)
        {
            if (other is Vector3D)
            {
                Vector3D v = (Vector3D)other;
                return new Vector3D(this.X + v.X, this.Y + v.Y, this.Z + v.Z);
            }
            return null;
        }

        public IVecto Subtract(IVecto other)
        {
            if (other is Vector3D)
            {
                Vector3D v = (Vector3D)other;
                return new Vector3D(this.X - v.X, this.Y - v.Y, this.Z - v.Z);
            }
            return null;
        }

        public float DotProduct(IVecto other)
        {
            if (other is Vector3D)
            {
                Vector3D v = (Vector3D)other;
                return (this.X * v.X) + (this.Y * v.Y) + (this.Z * v.Z);
            }
            return 0;
        }

        public object Clone()
        {
            return new Vector3D(this.X, this.Y, this.Z);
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