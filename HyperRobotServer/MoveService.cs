using HyperRobotServer.Controllers;
using HyperRobotServer.Models;
using HyperRobotServer.Repository;
using HyperRobotServer.Service;

namespace HyperRobotServer
{
    public class MoveService(
        ProblemRepository problemRepository,
        ProblemService problemService,
        MoveRepository moveRepository)
    {

        public async Task ProcessMoveByOutcome(List<Point> robots)
        {
            // Moveを仮で登録
            await RegisterMoveOnly(0, 0);
            // 移動結果を登録
            await problemService.ResisterMovedPositionOnly(robots);
        }
        // 課題の分離。
        public async Task RegisterMoveOnly(int robotId, int direction)
        {
            int? problemId = await problemRepository.FindLatestProblemId();
            if (problemId == null) return;
            int? previousMoveId = await moveRepository.FindLatestMoveId((int)problemId);
            await moveRepository.RegisterMove((int)problemId, robotId, direction, previousMoveId);
        }
    }
}
