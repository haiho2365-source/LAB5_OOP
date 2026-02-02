using System;

namespace Lab05_Interface
{
    public interface IVecto : ICloneable, IComparable
    {
        void ShowInfo();
        float Modulus();

        IVecto Add(IVecto other);
        IVecto Subtract(IVecto other);
        float DotProduct(IVecto other);
    }
}