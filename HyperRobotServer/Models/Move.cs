namespace HyperRobotServer.Models
{
    public class Move
    {
        public int Id { get; set; }
        public int ProblemId { get; set; }
        public int? PreviousMove { get; set; } // 初手のみ null
        public int RobotIndex { get; set; }
        public int Direction { get; set; }
        // Navigation property（任意だが通常付ける）
        public Problem Problem { get; set; } = null!;
    }
}
