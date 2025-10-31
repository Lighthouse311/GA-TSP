using System;
using System.Collections.Generic;
using System.Linq;

namespace GATspWeb
{
    // Đại diện cho một chu trình (một "Cá thể" hay "Chromosome")
    public class Tour
    {
        public List<int> CityIndices { get; private set; }
        public double TotalDistance { get; private set; }
        public double Fitness { get; private set; }

        private static List<City> _cityMap;
        // Dùng 'static Random' để đảm bảo tính ngẫu nhiên
        // khi khởi tạo nhiều Tour cùng lúc
        private static Random _rand = new Random();

        // Khởi tạo 1 chu trình ngẫu nhiên
        public Tour(List<City> cityMap)
        {
            if (_cityMap == null || _cityMap.Count != cityMap.Count)
                _cityMap = cityMap;

            CityIndices = Enumerable.Range(0, _cityMap.Count).ToList();

            // Xáo trộn ngẫu nhiên (Fisher-Yates shuffle)
            for (int i = CityIndices.Count - 1; i > 0; i--)
            {
                int k = _rand.Next(i + 1);
                (CityIndices[k], CityIndices[i]) = (CityIndices[i], CityIndices[k]);
            }

            CalculateDistance();
        }

        // Khởi tạo từ một danh sách chỉ mục có sẵn (dùng cho lai ghép)
        public Tour(List<City> cityMap, List<int> cityIndices)
        {
            if (_cityMap == null || _cityMap.Count != cityMap.Count)
                _cityMap = cityMap;

            CityIndices = cityIndices;
            CalculateDistance();
        }

        // Tính tổng quãng đường và độ thích nghi (fitness)
        public void CalculateDistance()
        {
            double distance = 0;
            for (int i = 0; i < CityIndices.Count; i++)
            {
                City start = _cityMap[CityIndices[i]];
                // Quay về thành phố đầu tiên nếu là thành phố cuối
                City end = (i == CityIndices.Count - 1)
                           ? _cityMap[CityIndices[0]]
                           : _cityMap[CityIndices[i + 1]];
                distance += start.DistanceTo(end);
            }
            TotalDistance = distance;
            // Fitness càng cao càng tốt, nên ta lấy 1 / distance
            Fitness = 1.0 / TotalDistance;
        }

        public override string ToString()
        {
            return string.Join(" -> ", CityIndices) + $" (Dist: {TotalDistance:F2})";
        }
    }
}