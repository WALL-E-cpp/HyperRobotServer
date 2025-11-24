using HyperRobotServer.Controllers;
using HyperRobotServer.Data;
using HyperRobotServer.Models;
using Microsoft.EntityFrameworkCore;

namespace HyperRobotServer.Repository
{
    public class GoalRepository(AppDbContext appDbContext)
    {
        public async Task RegisterGoal(int problemId, GoalInfo goalInfo)
        {
            var goal = new Models.Goal
            {
                ProblemId = problemId,
                RobotIndex = goalInfo.RobotId,
                X = goalInfo.Position.X,
                Y = goalInfo.Position.Y
            };
            appDbContext.Goals.Add(goal);
            await appDbContext.SaveChangesAsync();
        }

    }
}
