using HyperRobotServer.Controllers;

namespace HyperRobotServer.Models
{
    public class Map
    {
        public int Id { get; set; }
        public int Size { get; set; }
    }

    public enum BorderType
    {
        None = 0,
        North = 1,
        West = 2,
        NorthWest = 3
    };

    public class MapDto
    {
        public BorderType[][] Borders { get; set; } = [];
        
    }
    public class CreateMapResponse(List<List<string>> border, List<Point> robots, GoalInfo goal)
    {
        public List<List<string>> Border { get; set; } = border;
        public List<Point> Robots { get; set; } = robots;
        public GoalInfo Goal { get; set; } = goal;
    }

}

