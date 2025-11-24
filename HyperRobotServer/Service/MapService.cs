using HyperRobotServer.Controllers;
using HyperRobotServer.Models;
using HyperRobotServer.Repository;

namespace HyperRobotServer.Service
{
    public class MapService(ProblemService problemService, MapRepository mapRepository)
    {
        static readonly Random _rand = new();

        public async Task<CreateMapResponse> GenerateMapWithProblemAsync(int robotSize, int boardSize)
        {
            List<List<BorderType>> border = [];
            for (int i = 0; i < boardSize; i++)
            {
                List<BorderType> row = [];
                for (global::System.Int32 j = 0; j < boardSize; j++)
                {
                    if(i== 0 && j == 0)
                    {
                        row.Add(BorderType.NorthWest);
                    }else if (i == 0)
                    {
                        if (j==boardSize-1 || row[j-1]==BorderType.NorthWest)
                        {
                            row.Add(BorderType.North);
                        }
                        else
                        {
                            row.Add(RandomPick([BorderType.North, BorderType.North, BorderType.NorthWest]));
                        }
                    }else if (j == 0)
                    {
                        if (i == boardSize - 1 || border[i - 1][0]==BorderType.NorthWest || border[i - 1][1]==BorderType.West ||
                            border[i - 1][1] == BorderType.NorthWest)
                        {
                            row.Add(BorderType.West);
                        }
                        else{
                            row.Add(RandomPick([BorderType.West, BorderType.West, BorderType.NorthWest]));
                        }
                    }
                    else if (i == boardSize - 1 && j == boardSize - 1)
                    {
                        row.Add(BorderType.None);
                    }
                    else if (i == boardSize - 1)
                    {
                        if (row[j - 1] == BorderType.West)
                        {
                            row.Add(BorderType.None);
                        }
                        else
                        {
                            row.Add(RandomPick([BorderType.None, BorderType.None, BorderType.West]));
                        }
                    }
                    else if (j == boardSize - 1)
                    {
                        if (border[i - 1][j] == BorderType.North) {
                            row.Add(BorderType.None);
                        }
                        else
                        {
                            row.Add(RandomPick([BorderType.None, BorderType.None, BorderType.North]));
                        }
                    }
                    else if (border[i - 1][j] == BorderType.NorthWest || row[j - 1] == BorderType.NorthWest ||
                             (border[i - 1][j] != BorderType.None &&
                              (border[i - 1][j + 1] == BorderType.West ||border[i - 1][j + 1] == BorderType.NorthWest)))
                    {
                        row.Add(BorderType.None);
                    } else
                    {
                        row.Add(RandomPick([BorderType.None, BorderType.None, BorderType.West, BorderType.North, BorderType.NorthWest]));
                    }
                }
                border.Add(row);
            }
            int mapId = await mapRepository.RegisterMap(boardSize);
            ProblemResponse problem = await problemService.GenerateProblemAsync(robotSize, boardSize, false, mapId);

            return new (BoardToString(border), problem.Robots, problem.Goal );
        }

        private static BorderType RandomPick(BorderType[] choice)
        {
            return choice[_rand.Next(0, choice.Length)];
            
        }

        public static List<List<string>> BoardToString (List<List<BorderType>> board)
        {
            List<List<string>> boardString = [];
            for (int i = 0; i < board.Count; i++)
            {
                List<string> row = [];
                for (global::System.Int32 j = 0; j < board.Count; j++)
                {
                    row.Add(BorderTypeToChar(board[i][j]).ToString());
                }
                boardString.Add(row);

            }
            return boardString;
        }

        public static char BorderTypeToChar(BorderType type)
        {
            return type switch
            {
                BorderType.None => 'C',
                BorderType.North => 'N',
                BorderType.West => 'W',
                BorderType.NorthWest => 'B',
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };
        }
    }
}
