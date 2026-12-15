using GameZone.Models;
using GameZone.ViewModel;

namespace GameZone.Server
{
    public interface IGameServer
    {
        IEnumerable<Game> GetGames();
        Game? GetById(int id);
         Task<Game?> Update(EditViewModel model);
        bool Delete(int id);
        public Task CreateGame(CreateViewModel model);
    }
}
