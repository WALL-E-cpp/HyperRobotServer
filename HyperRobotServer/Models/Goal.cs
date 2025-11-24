namespace HyperRobotServer.Models
{
    public class Goal
    {
        public int Id { get; set; }
        public int ProblemId { get; set; }
        public int RobotIndex { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        // Navigation property（任意だが通常付ける）
        public Problem Problem { get; set; } = null!;
    }
}
