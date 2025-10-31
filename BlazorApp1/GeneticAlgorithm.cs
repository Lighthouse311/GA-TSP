using System;
using System.Collections.Generic;
using System.Linq;

namespace GATspWeb
{
    // Quản lý thuật toán di truyền
    public class GeneticAlgorithm
    {
        private List<City> _cityMap;
        private List<Tour> _population;
        // Chia sẻ 1 đối tượng Random duy nhất để tránh lặp lại giá trị
        private static Random _rand = new Random();

        // --- CÁC THAM SỐ CỦA THUẬT TOÁN ---
        private int _populationSize;
        private int _tournamentSize; // Kích thước giải đấu để chọn lọc
        private double _crossoverRate; // Tỷ lệ lai ghép
        private double _mutationRate;  // Tỷ lệ đột biến
        private bool _elitism;         // Có giữ lại cá thể tốt nhất không

        public GeneticAlgorithm(List<City> cityMap, int populationSize, int tournamentSize, double crossoverRate, double mutationRate, bool elitism)
        {
            _cityMap = cityMap;
            _populationSize = populationSize;
            _tournamentSize = tournamentSize;
            _crossoverRate = crossoverRate;
            _mutationRate = mutationRate;
            _elitism = elitism;

            // Khởi tạo quần thể
            _population = new List<Tour>(_populationSize);
            for (int i = 0; i < _populationSize; i++)
            {
                _population.Add(new Tour(_cityMap));
            }
        }
        public List<Tour> GetPopulation()
        {
            return _population;
        }
        // Lấy ra chu trình tốt nhất trong quần thể hiện tại
        public Tour GetFittestTour()
        {
            return _population.OrderByDescending(t => t.Fitness).First();
        }

        // "Tiến hóa" quần thể qua một thế hệ
        public void EvolvePopulation()
        {
            List<Tour> newPopulation = new List<Tour>(_populationSize);
            int elitismOffset = 0;

            // Bước 5: Chủ nghĩa Tinh hoa (Elitism)
            if (_elitism)
            {
                newPopulation.Add(GetFittestTour());
                elitismOffset = 1;
            }

            // Tạo ra các cá thể mới cho đến khi quần thể đầy
            for (int i = elitismOffset; i < _populationSize; i++)
            {
                // Bước 2: Chọn lọc (Selection)
                Tour parent1 = TournamentSelection();
                Tour parent2 = TournamentSelection();

                Tour child;
                // Bước 3: Lai ghép (Crossover)
                if (_rand.NextDouble() < _crossoverRate)
                {
                    child = OrderedCrossover(parent1, parent2);
                }
                else
                {
                    child = new Tour(_cityMap, new List<int>(parent1.CityIndices));
                }

                // Bước 4: Đột biến (Mutation)
                if (_rand.NextDouble() < _mutationRate)
                {
                    SwapMutation(child);
                }

                newPopulation.Add(child);
            }
            _population = newPopulation;
        }

        // Bước 2: Chọn lọc giải đấu (Tournament Selection)
        private Tour TournamentSelection()
        {
            List<Tour> tournament = new List<Tour>(_tournamentSize);
            for (int i = 0; i < _tournamentSize; i++)
            {
                int randomIndex = _rand.Next(_populationSize);
                tournament.Add(_population[randomIndex]);
            }
            return tournament.OrderByDescending(t => t.Fitness).First();
        }

        // Bước 3: Lai ghép (Ordered Crossover - OX1)
        private Tour OrderedCrossover(Tour parent1, Tour parent2)
        {
            int numCities = parent1.CityIndices.Count;
            List<int> childIndices = Enumerable.Repeat(-1, numCities).ToList();

            int startPos = _rand.Next(numCities);
            int endPos = _rand.Next(numCities);

            if (startPos > endPos) (startPos, endPos) = (endPos, startPos);

            for (int i = startPos; i <= endPos; i++)
            {
                childIndices[i] = parent1.CityIndices[i];
            }

            int currentChildIndex = (endPos + 1) % numCities;
            int currentParent2Index = (endPos + 1) % numCities;

            while (childIndices.Contains(-1))
            {
                int cityFromParent2 = parent2.CityIndices[currentParent2Index];
                if (!childIndices.Contains(cityFromParent2))
                {
                    childIndices[currentChildIndex] = cityFromParent2;
                    currentChildIndex = (currentChildIndex + 1) % numCities;
                }
                currentParent2Index = (currentParent2Index + 1) % numCities;
            }
            return new Tour(_cityMap, childIndices);
        }

        // Bước 4: Đột biến (Swap Mutation)
        private void SwapMutation(Tour tour)
        {
            int pos1 = _rand.Next(tour.CityIndices.Count);
            int pos2 = _rand.Next(tour.CityIndices.Count);
            while (pos1 == pos2)
            {
                pos2 = _rand.Next(tour.CityIndices.Count);
            }
            (tour.CityIndices[pos1], tour.CityIndices[pos2]) = (tour.CityIndices[pos2], tour.CityIndices[pos1]);
            tour.CalculateDistance();
        }
    }
}