using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Services
{
    public class GameService : IGameService
    {
        public List<Game> GetAllGames()
        {
            try
            {
                using (GameContext context = new GameContext())
                {
                    return context.Games.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving games", ex);
            }
        }

        public List<Game> SearchGamesByTitle(string title)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(title))
                    return GetAllGames();
                using (GameContext context = new GameContext())
                {
                    return context.Games.Where(g => g.GameTitle.Contains(title)).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error searching games", ex);
            }
        }
        
        public Game GetGameById(int gameId)
        {
            try
            {
                using (GameContext context = new GameContext())
                {
                    return context.Games.FirstOrDefault(g => g.GameID == gameId);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving game by ID", ex);
            }
        }

        public void AddGame(Game game)
        {
            try
            {
                if (game == null)
                    throw new Exception(nameof(game));
                using (GameContext context = new GameContext())
                {
                    context.Games.Add(game);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding game", ex);
            }
        }

        public void UpdateGame(Game game)
        {
            try
            {
                if (game == null)
                    throw new Exception(nameof(Game));
                using (GameContext context = new GameContext())
                {
                    Game trackedGame = context.Games.FirstOrDefault(g => g.GameID == game.GameID);

                    if (trackedGame != null)
                    {
                        context.Entry(trackedGame).CurrentValues.SetValues(game);
                        context.SaveChanges();
                    }
                }
            }
            catch
            {
                throw new Exception("Error updating game.");
            }
        }

        public void DeleteGame(int gameId)
        {
            try
            {
                using (GameContext context = new GameContext())
                {
                    Game game = context.Games.FirstOrDefault(g => g.GameID == gameId);
                    if (game != null)
                    {
                        context.Games.Remove(game);
                        context.SaveChanges();
                    }
                }
            }
            catch
            {
                throw new Exception("Error deleting game");
            }
        }
    }
}
