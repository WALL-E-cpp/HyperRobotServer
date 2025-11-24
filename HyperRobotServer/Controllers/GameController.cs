using HyperRobotServer.Service;
using Microsoft.AspNetCore.Mvc;
using HyperRobotServer.Models;
using HyperRobotServer.Repository;

namespace HyperRobotServer.Controllers
{
    public class PostMapRequest
    {
        public int BoardSize { get; set; }
        public int RobotSize { get; set; }
    }

    public class PostProblemRequest
    {
        public int BoardSize { get; set; }
        public int RobotSize { get; set; }
        public bool Achieved { get; set; }
    }
    public class PostMoveRobotRequest
    {
        public int RobotId{ get; set; }
        public int Direction{ get; set; }
    }
    public class PostMovedRobotRequest
    {
        public List<Point> Robots { get; set; } = null!;
        public int? PreviousMove {  get; set; }
    }

    public class Point(int x, int y)
    {
        public int X { get; set; } = x;
        public int Y { get; set; } = y;
    }

    public class GoalInfo(int robotId, Point position)
    {
        public int RobotId { get; set; } = robotId;
        public Point Position { get; set; } = position;
    }


    public class ProblemResponse(List<Point> robots, GoalInfo goal)
    {
        public List<Point> Robots { get; set; } = robots;
        public GoalInfo Goal { get; set; } = goal;
    }


    [Route("api/[controller]")]
    [ApiController]
    public class GameController(
        MapService mapService, 
        ProblemService problemService,
        MoveService moveService
        ) : ControllerBase
    {

        [HttpPost("map")]
        public async Task<IActionResult> PostMap([FromBody] PostMapRequest request)
        {
            int boardSize = request.BoardSize;
            int robotSize = request.RobotSize;
            CreateMapResponse response = await mapService.GenerateMapWithProblemAsync(robotSize, boardSize);
            return Ok(response);
        }

        [HttpPost("problem")]
        public async Task<IActionResult> PostProblemAsync([FromBody] PostProblemRequest request)
        {
            int boardSize = request.BoardSize;
            int robotSize = request.RobotSize;
            bool achived = request.Achieved;
            ProblemResponse response = await problemService.GenerateProblemAsync(robotSize, boardSize, achived);

            return Ok(response);

        }

        // 削除処理の追加。盤面リセット時に呼ばれる
        [HttpPost("reset")]
        public async Task<IActionResult> PostResetAsync()
        {
            List<Point> response = await problemService.ResetProblemAsync();
            return Ok(response);
        }

        [HttpPost("undo")]
        public async Task<IActionResult> PostUndoAsync()
        {
            try
            {
                List<Point> response = await problemService.UndoProblemAsync();
                return Ok(response);

            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new {message = ex.Message });
            }
        }
        // 仮作成。移動後のロボット情報のみからムーブと位置を登録
        [HttpPost("moved_robot")]
        public async Task<IActionResult> PostMovedRobotAsync([FromBody] List<Point> request)
        {
            await moveService.ProcessMoveByOutcome(request);
            return Ok();
        }

        [HttpPost("move_robot")]
        public async Task<IActionResult> PostMoveRobotAsync([FromBody] PostMoveRobotRequest request)
        {
            int robotId = request.RobotId;
            int direction = request.Direction;

            await moveService.RegisterMoveOnly(robotId, direction);

            return Ok();

        }


    }
}
