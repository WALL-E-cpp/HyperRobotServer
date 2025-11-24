namespace HyperRobotServer.Models
{
    public class RobotPosition
    {
        public int Id { get; set; }
        public int ProblemId { get; set; }
        public int RobotIndex { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int? MoveId { get; set; } // 初期配置のみ null
        // Navigation property（任意だが通常付ける）
        public Problem Problem { get; set; } = null!;
        public Move? Move { get; set; }
    }
}
