using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    public class Account
    {
        public int AccountID { get; set; } = 0;
        public string AccountUsername { get; set; } = string.Empty;
        public string AccountPassword { get; set; } = string.Empty;
        public string AccountEmail { get; set; } = string.Empty;
        public string AccountEmuFolderPath { get; set; } = string.Empty;
        public string AccountSystemRomPath { get; set; } = string.Empty;
        public string AccountSystemManualPath { get; set; } = string.Empty;
        public bool AccountIsAdmin { get; set; } = false;
    }
}
