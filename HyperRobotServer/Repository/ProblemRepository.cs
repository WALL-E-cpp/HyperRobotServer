using HyperRobotServer.Data;
using Microsoft.EntityFrameworkCore;

namespace HyperRobotServer.Repository
{
    public class ProblemRepository(AppDbContext appDbContext)
    {
        public async Task<int> RegisterProblem(int mapId, int robotSize)
        {
            var problem = new Models.Problem
            {
                MapId = mapId,
                RobotSize = robotSize
            };
            appDbContext.Problems.Add(problem);
            await appDbContext.SaveChangesAsync();
            return problem.Id;
        }

        // Gameが作成されていないとき（異常時）のみnulll
        public async Task<int?> FindLatestProblemId()
        {
            var latestId = await appDbContext.Problems.OrderByDescending(m => m.Id)
                                .Select(m => m.Id)
                                .FirstOrDefaultAsync();
            return latestId;
        }

    }
}
