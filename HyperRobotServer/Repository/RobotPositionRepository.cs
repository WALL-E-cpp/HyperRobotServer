using HyperRobotServer.Controllers;
using HyperRobotServer.Data;
using HyperRobotServer.Models;
using Microsoft.EntityFrameworkCore;

namespace HyperRobotServer.Repository
{
    public class RobotPositionRepository(AppDbContext appDbContext)
    {
        public async Task RegisterRobotPosition(int problemId, int robotIndex, int x, int y, int? previousMoveId)
        {
            var robotPosition = new Models.RobotPosition
            {
                ProblemId  = problemId,
                RobotIndex = robotIndex,
                X = x,
                Y = y,
                MoveId = previousMoveId

            };
            appDbContext.RobotPositions.Add(robotPosition);
            await appDbContext.SaveChangesAsync();
        }
        // その問題の初期配置を取得
        public async Task<List<Point>> GetRobotPositionsByProblemId(int problemId)
        {
            return await appDbContext.RobotPositions
                .Where(r => r.ProblemId == problemId && r.MoveId== null)
                .OrderBy(r => r.RobotIndex)
                .Select(r => new Point(r.X, r.Y))
                .ToListAsync();
        }
        public async Task<List<Point>> GetRobotPositionsByMoveId(int problemId, int? moveId)
        {
            return await appDbContext.RobotPositions
                .Where(r => r.ProblemId == problemId && r.MoveId == moveId)
                .OrderBy(r => r.RobotIndex)
                .Select(r => new Point(r.X, r.Y))
                .ToListAsync();
        }
        public async Task DeleteRobotPositionsByProblemId(int problemId)
        {
            await appDbContext.RobotPositions
                .Where(r => r.ProblemId == problemId && r.MoveId != null)
                .ExecuteDeleteAsync();
        }
    }
}
