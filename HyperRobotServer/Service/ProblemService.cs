using HyperRobotServer.Controllers;
using HyperRobotServer.Data;
using HyperRobotServer.Repository;

namespace HyperRobotServer.Service
{
    public class ProblemService(
        MapRepository mapRepository,
        ProblemRepository problemRepository,
        GoalRepository goalRepository,
        RobotPositionRepository robotPositionRepository,
        MoveRepository moveRepository
        )
    {

        public async Task<List<Point>> ResetProblemAsync()
        {
            int? latestProblemId = await problemRepository.FindLatestProblemId();
            if (latestProblemId == null) return []; // TODO: エラーハンドリング
            await moveRepository.DeleteMovesByProblemId((int)latestProblemId);
            return await robotPositionRepository.GetRobotPositionsByProblemId((int)latestProblemId);
        }
public async Task<List<Point>> UndoProblemAsync()
{
    int? latestProblemId = await problemRepository.FindLatestProblemId() ?? throw new InvalidOperationException("問題が見つかりません");
    int? latestMoveId = await moveRepository.FindLatestMoveId((int)latestProblemId) ?? throw new InvalidOperationException("もう戻せないよ！");
            await moveRepository.DeleteMovesByMoveId((int)latestMoveId);
    latestMoveId = await moveRepository.FindLatestMoveId((int)latestProblemId);
    return await robotPositionRepository.GetRobotPositionsByMoveId((int)latestProblemId,latestMoveId);
}


        static readonly Random _rand = new();

        // Problemのみ生成のとき、mapIdは関数内で取得
        public async Task<ProblemResponse> GenerateProblemAsync(int robotSize, int boardSize, bool achived, int? mapId=null)
        {
            GoalInfo goalInfo = new(
                _rand.Next(1, robotSize + 1), GenerateRandomPoint(boardSize));

            mapId ??= await mapRepository.FindLatestMapId();

            List<Point> robotInfo = [];
            // 初期マップで問題作成が呼ばれたとき
            if (mapId == null) return new(robotInfo, goalInfo); // TODO: エラーハンドリング
            if (achived) {
                int? previousProblem = await problemRepository.FindLatestProblemId();
                if (previousProblem == null) return new(robotInfo, goalInfo); // TODO: エラーハンドリング
                int? latestMove = await moveRepository.FindLatestMoveId((int)previousProblem);
                // ゴール位置のみ変更
                robotInfo = await robotPositionRepository.GetRobotPositionsByMoveId((int)previousProblem, latestMove);
            }else {
                HashSet<int> set = [];
                while (robotInfo.Count < robotSize)
                {
                    Point position = GenerateRandomPoint(boardSize);
                    int hash = position.X * boardSize + position.Y;
                    if (set.Add(hash))
                    {
                        robotInfo.Add(position);
                    }
                }
            }
            int problemId = await problemRepository.RegisterProblem((int)mapId, robotSize);
            await goalRepository.RegisterGoal(problemId, goalInfo);
            for (int i = 0; i < robotInfo.Count; i++)
            {
                await robotPositionRepository.RegisterRobotPosition(problemId, i + 1, robotInfo[i].X, robotInfo[i].Y, null);
            }

            return new(robotInfo, goalInfo);
        }

        private static Point GenerateRandomPoint(int boradSize)
        {
            return new(_rand.Next(0, boradSize), _rand.Next(0, boradSize));
        }

        public async Task ResisterMovedPositionOnly(List<Point> robots)
        {
            int? problemId = await problemRepository.FindLatestProblemId();
            if (problemId == null) return;
            int? previousMoveId = await moveRepository.FindLatestMoveId((int)problemId);

            for (int i = 0; i < robots.Count; i++)
            {
                await robotPositionRepository.RegisterRobotPosition(
                    (int)problemId,
                    i+1,
                    robots[i].X,
                    robots[i].Y,
                    previousMoveId
                );
            }
        }

    }
}
