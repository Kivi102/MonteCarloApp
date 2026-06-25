using System;

namespace MonteCarloApp
{
    public class PointModel
    {
        public int Id { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public bool IsHit { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}