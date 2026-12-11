using System;
using System.Collections.Generic;

namespace FinalProject.Services
{
    public interface IGameService
    {
        List<Game> GetAllGames();

        List<Game> SearchGamesByTitle(string title);

        Game GetGameById(int gameId);

        void AddGame(Game game);

        void UpdateGame(Game game);

        void DeleteGame(int gameId);
    }
}
