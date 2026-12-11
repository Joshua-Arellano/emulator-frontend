using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject
{
    public class Game
    {
        public int GameID { get; set; }
        public string GameTitle { get; set; } = string.Empty;
        public int GameReleaseDate { get; set; } = int.MaxValue;
        public string GamePublisher { get; set; } = string.Empty;
        public string GameGenre { get; set; } = string.Empty;
        public string GameDescription { get; set; } = string.Empty;
        public string GameSystem { get; set; } = string.Empty;
        public int GamePlayers { get; set; } = 1;
        public string GameImage { get; set; } = null;
        public string GameRom { get; set; } = null;
        public string GameEmulator { get; set; } = null;
    }
}