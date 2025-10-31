using System;

namespace GATspWeb
{
    // Đại diện cho một thành phố với tọa độ X, Y
    public class City
    {
        public int X { get; set; }
        public int Y { get; set; }

        public City(int x, int y)
        {
            X = x;
            Y = y;
        }

        // Tính khoảng cách Euclidean đến thành phố khác
        public double DistanceTo(City other)
        {
            int deltaX = X - other.X;
            int deltaY = Y - other.Y;
            return Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
        }
    }
}