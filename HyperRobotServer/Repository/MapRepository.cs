using HyperRobotServer.Data;
using Microsoft.EntityFrameworkCore;

namespace HyperRobotServer.Repository
{
    public class MapRepository(AppDbContext appDbContext)
    {
        public async Task<int> RegisterMap(int size)
        {
            var map = new Models.Map
            {
                Size = size
            };
            appDbContext.Maps.Add(map);
            await appDbContext.SaveChangesAsync();
            return map.Id;
        }

        // Mapが作成されていないとき（異常時）のみnulll
        public async Task<int?> FindLatestMapId()
        {
            var latestId = await appDbContext.Maps.OrderByDescending(m => m.Id)
                                .Select(m => m.Id)
                                .FirstOrDefaultAsync();
            return latestId;
        }
    }
}
