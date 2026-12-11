using Microsoft.EntityFrameworkCore.Migrations;

namespace FinalProject.Migrations.Game
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    GameID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GameTitle = table.Column<string>(nullable: true),
                    GameReleaseDate = table.Column<int>(nullable: false),
                    GamePublisher = table.Column<string>(nullable: true),
                    GameGenre = table.Column<string>(nullable: true),
                    GameDescription = table.Column<string>(nullable: true),
                    GameSystem = table.Column<string>(nullable: true),
                    GamePlayers = table.Column<int>(nullable: false),
                    GameImage = table.Column<string>(nullable: true),
                    GameRom = table.Column<string>(nullable: true),
                    GameEmulator = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.GameID);
                });

            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "GameID", "GameDescription", "GameEmulator", "GameGenre", "GameImage", "GamePlayers", "GamePublisher", "GameReleaseDate", "GameRom", "GameSystem", "GameTitle" },
                values: new object[,]
                {
                    { 1, "A puzzle game where you control Lolo to rescue Princess Lala from the Great Devil.", "mesen.exe", "Puzzle", "adventures_of_lolo", 1, "HAL Laboratory", 1989, "Adventures of Lolo (USA)", "NES", "Adventures of Lolo" },
                    { 22, "A puzzle game where you control Toad, who must clear the screen of monsters and bombs by matching them with colored blocks, while avoiding Wario's attacks.", "mesen.exe", "Puzzle", "warios_woods", 2, "Nintendo", 1994, "Wario's Woods (USA)", "NES", "Wario's Woods" },
                    { 21, "An action-adventure game where you play as Link, exploring the land of Hyrule to rescue Princess Zelda and defeat Ganon.", "mesen.exe", "Action-Adventure", "the_legend_of_zelda", 1, "Nintendo", 1986, "Legend of Zelda, The (USA) (Rev 1)", "NES", "The Legend of Zelda" },
                    { 20, "A puzzle game where you must rotate and fit falling blocks together to clear lines and prevent the stack from reaching the top of the screen.", "mesen.exe", "Puzzle", "tetris", 2, "Nintendo", 1984, "Tetris (USA)", "NES", "Tetris" },
                    { 19, "A football game where you control a team and try to score points by advancing the ball down the field and scoring touchdowns.", "mesen.exe", "Sports", "tecmo_bowl", 2, "Tecmo", 1987, "Tecmo Bowl (USA)", "NES", "Tecmo Bowl" },
                    { 18, "A platformer game where you control Mario as he travels through various worlds to rescue Princess Peach from Bowser and his Koopalings.", "mesen.exe", "Platformer", "super_mario_bros_3", 2, "Nintendo", 1990, "Super Mario Bros. 3 (USA)", "NES", "Super Mario Bros. 3" },
                    { 17, "A platformer game where you can choose to play as Mario, Luigi, Princess Peach, or Toad, each with their own unique abilities, as they try to save the dream world of Subcon from the evil Wart.", "mesen.exe", "Platformer", "super_mario_bros_2", 2, "Nintendo", 1988, "Super Mario Bros. 2 (USA)", "NES", "Super Mario Bros. 2" },
                    { 16, "A classic platformer where you control Mario as he tries to rescue Princess Peach from Bowser.", "mesen.exe", "Platformer", "super_mario_bros", 2, "Nintendo", 1985, "Super Mario Bros. (World)", "NES", "Super Mario Bros." },
                    { 15, "A puzzle game where you control a wizard named Dana, who must navigate through levels filled with traps and enemies to retrieve the Solomon's Key and defeat the evil demon, Baphomet.", null, "Puzzle", "solomons_key", 1, "Tecmo", 1986, "Solomon's Key (USA)", "NES", "Solomon's Key" },
                    { 14, "A boxing game where you control Little Mac, a boxer, as he fights his way through various opponents to become the champion.", null, "Sports", "punch_out", 1, "Nintendo", 1987, "Mike Tyson's Punch-Out!! (Japan, USA) (Rev 1)", "NES", "Punch-Out!!" },
                    { 13, "An action-adventure game where you control Samus Aran, a bounty hunter, on a mission to stop the Space Pirates and their attempts to use the parasitic Metroid creatures as weapons.", null, "Action-Adventure", "metroid", 1, "Nintendo", 1986, "Metroid (USA)", "NES", "Metroid" },
                    { 12, "An action-platformer game where you control Megaman, a robotic hero, on a mission to defeat the evil Dr. Wily and his army of Robot Masters.", "mesen.exe", "Action-Platformer", "megaman_2", 1, "Capcom", 1988, "Megaman 2 (USA)", "NES", "Megaman 2" },
                    { 11, "A platformer game where you control Kirby, a pink puffball, on a quest to recover the stolen Star Rod and save Dream Land from King Dedede.", "mesen.exe", "Platformer", "kirbys_adventure", 1, "Nintendo", 1993, "Kirby's Adventure (USA)", "NES", "Kirby's Adventure" },
                    { 10, "An action-platformer game where you control Pit, an angelic warrior, on a quest to rescue the goddess Palutena from the evil Medusa.", "mesen.exe", "Action-Platformer", "kid_icarus", 1, "Nintendo", 1986, "Kid Icarus (USA)", "NES", "Kid Icarus" },
                    { 9, "An action game where you control a knight named Arthur, who must rescue a princess from demons.", "mesen.exe", "Action", "ghosts_n_goblins", 1, "Capcom", 1985, "Ghosts 'n Goblins (USA)", "NES", "Ghosts 'n Goblins" },
                    { 8, "A role-playing game where you control a group of heroes on a quest to save the world from an evil force known as Chaos.", "mesen.exe", "Role-Playing", "final_fantasy", 1, "Square", 1987, "Final Fantasy (USA)", "NES", "Final Fantasy" },
                    { 7, "A motocross racing game where you control a rider and try to complete courses as quickly as possible while avoiding obstacles.", "mesen.exe", "Racing", "excitebike", 1, "Nintendo", 1984, "Excitebike (USA)", "NES", "Excitebike" },
                    { 6, "An action game where you control one of two brothers and try to rescue a kidnapped girl from a gang of criminals.", "mesen.exe", "Action", "double_dragon", 2, "Technos Japan", 1987, "Double Dragon (USA)", "NES", "Double Dragon" },
                    { 5, "An action game where you control a soldier and try to defeat an alien invasion by shooting your way through levels filled with enemies and bosses.", "mesen.exe", "Action", "contra", 2, "Konami", 1987, "Contra (USA)", "NES", "Contra" },
                    { 4, "An action-adventure game where you play as Simon Belmont, a vampire hunter on a quest to defeat Dracula and his minions.", "mesen.exe", "Action-Adventure", "castlevania", 1, "Konami", 1986, "Castlevania (USA)", "NES", "Castlevania" },
                    { 3, "An action game where you control a bubble-blowing dragon and try to defeat enemies by trapping them in bubbles and popping them.", "mesen.exe", "Action", "bubble_bobble", 1, "Taito", 1986, "Bubble Bobble (USA)", "NES", "Bubble Bobble" },
                    { 2, "An action game where you control a character with balloons and try to pop your opponent's balloons while avoiding obstacles.", "mesen.exe", "Action", "balloon_fight", 1, "Nintendo", 1984, "Balloon Fight (USA)", "NES", "Balloon Fight" },
                    { 23, "A puzzle game where you control Yoshi, who must clear the screen of cookies by matching them in rows or columns of three or more, while avoiding obstacles and enemies.", "mesen.exe", "Puzzle", "yoshis_cookie", 2, "Nintendo", 1992, "Yoshi's Cookie (USA)", "NES", "Yoshi's Cookie" },
                    { 24, "An action-adventure game where you play as Link, who must explore the land of Hyrule to rescue Princess Zelda and defeat Ganon, while also leveling up and acquiring new abilities.", "mesen.exe", "Action-Adventure", "zelda_2", 2, "Nintendo", 1987, "Zelda II - The Adventure of Link (USA)", "NES", "Zelda II: The Adventure of Link" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Games");
        }
    }
}
