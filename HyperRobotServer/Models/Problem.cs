namespace HyperRobotServer.Models
{
    public class Problem
    {
        public int Id { get; set; }
        public int MapId { get; set; }

        // Navigation property（任意だが通常付ける）
        public Map Map { get; set; } = null!;
        public int RobotSize { get; set; }
    }
}
