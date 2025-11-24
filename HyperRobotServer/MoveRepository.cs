using HyperRobotServer.Data;
using Microsoft.EntityFrameworkCore;

namespace HyperRobotServer
{
    public class MoveRepository(AppDbContext appDbContext)
    {
        public async Task<int> RegisterMove(int problemId, int robotIndex, int direction, int? previousMoveId)
        {
            var move = new Models.Move
            {
                ProblemId = problemId,
                RobotIndex = robotIndex,
                Direction = direction,
                PreviousMove = previousMoveId
            };
            appDbContext.Moves.Add(move);
            await appDbContext.SaveChangesAsync();

            return move.Id;
        }

        // Problemが作成されてからMoveがないときのみnulll
        public async Task<int?> FindLatestMoveId(int problemId)
        {
            int? moveId = await appDbContext.Moves
                    .Where(m => m.ProblemId == problemId)
                    .OrderByDescending(m => m.Id)
                    .Select(m => (int?)m.Id)
                    .FirstOrDefaultAsync();
            return moveId;
        }


        public async Task DeleteMovesByProblemId(int problemId)
        {
            await appDbContext.Moves
                .Where(r => r.ProblemId == problemId)
                .ExecuteDeleteAsync();
        }
        public async Task DeleteMovesByMoveId(int moveId)
        {
            await appDbContext.Moves
                .Where(r => r.Id == moveId)
                .ExecuteDeleteAsync();
        }

    }
}
