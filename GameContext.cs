using Microsoft.EntityFrameworkCore;

namespace FinalProject
{
    public class GameContext : DbContext
    {
        public DbSet<Game> Games { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Database=Games;Trusted_Connection=True;MultipleActiveResultSets=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Game>().HasData(

                new Game
                {
                    GameID = 1,
                    GameTitle = "Adventures of Lolo",
                    GameReleaseDate = 1989,
                    GamePublisher = "HAL Laboratory",
                    GameGenre = "Puzzle",
                    GameDescription = "A puzzle game where you control Lolo to rescue Princess Lala from the Great Devil.",
                    GameSystem = "NES",
                    GamePlayers = 1,
                    GameImage = "adventures_of_lolo",
                    GameRom = "Adventures of Lolo (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID = 2,
                    GameTitle = "Balloon Fight",
                    GameReleaseDate = 1984,
                    GamePublisher = "Nintendo",
                    GameGenre = "Action",
                    GameDescription = "An action game where you control a character with balloons and try to pop your opponent's balloons while avoiding obstacles.",
                    GameSystem = "NES",
                    GamePlayers = 1,
                    GameImage = "balloon_fight",
                    GameRom = "Balloon Fight (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID = 3,
                    GameTitle = "Bubble Bobble",
                    GameReleaseDate = 1986,
                    GamePublisher = "Taito",
                    GameGenre = "Action",
                    GameDescription = "An action game where you control a bubble-blowing dragon and try to defeat enemies by trapping them in bubbles and popping them.",
                    GameSystem = "NES",
                    GamePlayers= 1,
                    GameImage = "bubble_bobble",
                    GameRom = "Bubble Bobble (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID = 4,
                    GameTitle = "Castlevania",
                    GameReleaseDate = 1986,
                    GamePublisher = "Konami",
                    GameGenre = "Action-Adventure",
                    GameDescription = "An action-adventure game where you play as Simon Belmont, a vampire hunter on a quest to defeat Dracula and his minions.",
                    GameSystem = "NES",
                    GamePlayers = 1,
                    GameImage = "castlevania",
                    GameRom = "Castlevania (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID= 5,
                    GameTitle = "Contra",
                    GameReleaseDate = 1987,
                    GamePublisher = "Konami",
                    GameGenre = "Action",
                    GameDescription = "An action game where you control a soldier and try to defeat an alien invasion by shooting your way through levels filled with enemies and bosses.",
                    GameSystem = "NES",
                    GamePlayers = 2,
                    GameImage = "contra",
                    GameRom = "Contra (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID = 6,
                    GameTitle = "Double Dragon",
                    GameReleaseDate = 1987,
                    GamePublisher = "Technos Japan",
                    GameGenre = "Action",
                    GameDescription = "An action game where you control one of two brothers and try to rescue a kidnapped girl from a gang of criminals.",
                    GameSystem = "NES",
                    GamePlayers = 2,
                    GameImage = "double_dragon",
                    GameRom = "Double Dragon (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID= 7,
                    GameTitle = "Excitebike",
                    GameReleaseDate = 1984,
                    GamePublisher = "Nintendo",
                    GameGenre = "Racing",
                    GameDescription = "A motocross racing game where you control a rider and try to complete courses as quickly as possible while avoiding obstacles.",
                    GameSystem = "NES",
                    GamePlayers = 1,
                    GameImage = "excitebike",
                    GameRom = "Excitebike (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID= 8,
                    GameTitle = "Final Fantasy",
                    GameReleaseDate = 1987,
                    GamePublisher = "Square",
                    GameGenre = "Role-Playing",
                    GameDescription = "A role-playing game where you control a group of heroes on a quest to save the world from an evil force known as Chaos.",
                    GameSystem = "NES",
                    GamePlayers= 1,
                    GameImage = "final_fantasy",
                    GameRom = "Final Fantasy (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID= 9,
                    GameTitle = "Ghosts 'n Goblins",
                    GameReleaseDate = 1985,
                    GamePublisher = "Capcom",
                    GameGenre = "Action",
                    GameDescription = "An action game where you control a knight named Arthur, who must rescue a princess from demons.",
                    GameSystem = "NES",
                    GamePlayers = 1,
                    GameImage = "ghosts_n_goblins",
                    GameRom = "Ghosts 'n Goblins (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID= 10,
                    GameTitle = "Kid Icarus",
                    GameReleaseDate = 1986,
                    GamePublisher = "Nintendo",
                    GameGenre = "Action-Platformer",
                    GameDescription = "An action-platformer game where you control Pit, an angelic warrior, on a quest to rescue the goddess Palutena from the evil Medusa.",
                    GameSystem = "NES",
                    GamePlayers = 1,
                    GameImage = "kid_icarus",
                    GameRom = "Kid Icarus (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID= 11,
                    GameTitle = "Kirby's Adventure",
                    GameReleaseDate = 1993,
                    GamePublisher = "Nintendo",
                    GameGenre = "Platformer",
                    GameDescription = "A platformer game where you control Kirby, a pink puffball, on a quest to recover the stolen Star Rod and save Dream Land from King Dedede.",
                    GameSystem = "NES",
                    GameImage = "kirbys_adventure",
                    GameRom = "Kirby's Adventure (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID= 12,
                    GameTitle = "Megaman 2",
                    GameReleaseDate = 1988,
                    GamePublisher = "Capcom",
                    GameGenre = "Action-Platformer",
                    GameDescription = "An action-platformer game where you control Megaman, a robotic hero, on a mission to defeat the evil Dr. Wily and his army of Robot Masters.",
                    GameSystem = "NES",
                    GameImage = "megaman_2",
                    GameRom = "Megaman 2 (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID= 13,
                    GameTitle = "Metroid",
                    GameReleaseDate = 1986,
                    GamePublisher = "Nintendo",
                    GameGenre = "Action-Adventure",
                    GameDescription = "An action-adventure game where you control Samus Aran, a bounty hunter, on a mission to stop the Space Pirates and their attempts to use the parasitic Metroid creatures as weapons.",
                    GameSystem = "NES",
                    GameImage = "metroid",
                    GameRom = "Metroid (USA)",
                },
                new Game
                {
                    GameID= 14,
                    GameTitle = "Punch-Out!!",
                    GameReleaseDate = 1987,
                    GamePublisher = "Nintendo",
                    GameGenre = "Sports",
                    GameDescription = "A boxing game where you control Little Mac, a boxer, as he fights his way through various opponents to become the champion.",
                    GameSystem = "NES",
                    GameImage = "punch_out",
                    GameRom = "Mike Tyson's Punch-Out!! (Japan, USA) (Rev 1)",
                },
                new Game
                {
                    GameID = 15,
                    GameTitle = "Solomon's Key",
                    GameReleaseDate = 1986,
                    GamePublisher = "Tecmo",
                    GameGenre = "Puzzle",
                    GameDescription = "A puzzle game where you control a wizard named Dana, who must navigate through levels filled with traps and enemies to retrieve the Solomon's Key and defeat the evil demon, Baphomet.",
                    GameSystem = "NES",
                    GameImage = "solomons_key",
                    GameRom = "Solomon's Key (USA)",
                },
                new Game 
                {
                    GameID = 16, 
                    GameTitle = "Super Mario Bros.", 
                    GameReleaseDate = 1985,  
                    GamePublisher = "Nintendo", 
                    GameGenre = "Platformer", 
                    GameDescription = "A classic platformer where you control Mario as he tries to rescue Princess Peach from Bowser.", 
                    GameSystem = "NES",
                    GamePlayers = 2,
                    GameImage = "super_mario_bros",
                    GameRom = "Super Mario Bros. (World)",
                    GameEmulator = @"mesen.exe",
                },
                new Game
                {
                    GameID= 17,
                    GameTitle = "Super Mario Bros. 2",
                    GameReleaseDate = 1988,
                    GamePublisher = "Nintendo",
                    GameGenre = "Platformer",
                    GameDescription = "A platformer game where you can choose to play as Mario, Luigi, Princess Peach, or Toad, each with their own unique abilities, as they try to save the dream world of Subcon from the evil Wart.",
                    GameSystem = "NES",
                    GamePlayers = 2,
                    GameImage = "super_mario_bros_2",
                    GameRom = "Super Mario Bros. 2 (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID= 18,
                    GameTitle = "Super Mario Bros. 3",
                    GameReleaseDate = 1990,
                    GamePublisher = "Nintendo",
                    GameGenre = "Platformer",
                    GameDescription = "A platformer game where you control Mario as he travels through various worlds to rescue Princess Peach from Bowser and his Koopalings.",
                    GameSystem = "NES",
                    GamePlayers = 2,
                    GameImage = "super_mario_bros_3",
                    GameRom = "Super Mario Bros. 3 (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID = 19,
                    GameTitle = "Tecmo Bowl",
                    GameReleaseDate = 1987,
                    GamePublisher = "Tecmo",
                    GameGenre = "Sports",
                    GameDescription = "A football game where you control a team and try to score points by advancing the ball down the field and scoring touchdowns.",
                    GameSystem = "NES",
                    GamePlayers = 2,
                    GameImage = "tecmo_bowl",
                    GameRom = "Tecmo Bowl (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID = 20,
                    GameTitle = "Tetris",
                    GameReleaseDate = 1984,
                    GamePublisher = "Nintendo",
                    GameGenre = "Puzzle",
                    GameDescription = "A puzzle game where you must rotate and fit falling blocks together to clear lines and prevent the stack from reaching the top of the screen.",
                    GameSystem = "NES",
                    GamePlayers = 2,
                    GameImage = "tetris",
                    GameRom = "Tetris (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game { 
                    GameID = 21, 
                    GameTitle = "The Legend of Zelda", 
                    GameReleaseDate = 1986, 
                    GamePublisher= "Nintendo", 
                    GameGenre = "Action-Adventure",
                    GameDescription = "An action-adventure game where you play as Link, exploring the land of Hyrule to rescue Princess Zelda and defeat Ganon.", 
                    GameSystem = "NES",
                    GamePlayers = 1,
                    GameImage = "the_legend_of_zelda",
                    GameRom = "Legend of Zelda, The (USA) (Rev 1)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID= 22,
                    GameTitle = "Wario's Woods",
                    GameReleaseDate = 1994,
                    GamePublisher = "Nintendo",
                    GameGenre = "Puzzle",
                    GameDescription = "A puzzle game where you control Toad, who must clear the screen of monsters and bombs by matching them with colored blocks, while avoiding Wario's attacks.",
                    GameSystem = "NES",
                    GamePlayers = 2,
                    GameImage = "warios_woods",
                    GameRom = "Wario's Woods (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID= 23,
                    GameTitle = "Yoshi's Cookie",
                    GameReleaseDate = 1992,
                    GamePublisher = "Nintendo",
                    GameGenre = "Puzzle",
                    GameDescription = "A puzzle game where you control Yoshi, who must clear the screen of cookies by matching them in rows or columns of three or more, while avoiding obstacles and enemies.",
                    GameSystem = "NES",
                    GamePlayers = 2,
                    GameImage = "yoshis_cookie",
                    GameRom = "Yoshi's Cookie (USA)",
                    GameEmulator = @"mesen.exe"
                },
                new Game
                {
                    GameID = 24,
                    GameTitle = "Zelda II: The Adventure of Link",
                    GameReleaseDate = 1987,
                    GamePublisher = "Nintendo",
                    GameGenre = "Action-Adventure",
                    GameDescription = "An action-adventure game where you play as Link, who must explore the land of Hyrule to rescue Princess Zelda and defeat Ganon, while also leveling up and acquiring new abilities.",
                    GameSystem = "NES",
                    GamePlayers = 2,
                    GameImage = "zelda_2",
                    GameRom = "Zelda II - The Adventure of Link (USA)",
                    GameEmulator = @"mesen.exe"
                }
            );
        }
    }
}
