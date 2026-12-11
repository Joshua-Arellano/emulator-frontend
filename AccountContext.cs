using Microsoft.EntityFrameworkCore;

namespace FinalProject
{
    public class AccountContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Database=Accounts;Trusted_Connection=True;MultipleActiveResultSets=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Account>().HasData(
                new Account
                {
                    AccountID = 1,
                    AccountUsername = "admin",
                    AccountPassword = "$2b$10$yaEfQw5DAyKqQsu/qrg1fOp.U1F20gi688NxenuO9aFZ1a5sT1IE6", // This is the bcrypt hash for "root"
                    AccountEmail = "admin@reddspalace.com",
                    AccountEmuFolderPath = @"C:\Apps\Mesen_2.1.1_Windows",
                    AccountSystemRomPath = @"E:\Roms\Nintendo\nes",
                    AccountSystemManualPath = @"F:\Roms\Nintendo\nes\manuals",
                    AccountIsAdmin = true
                },
                new Account
                {
                    AccountID = 2,
                    AccountUsername = "user",
                    AccountPassword = "$2b$10$2tBKNaYcyomaS1Io62c6QeopNasyfnbD71Hxd/YiVEcegD0.JlLMK", // This is the bcrypt hash for "password2"
                    AccountEmail = "user@reddspalace.com",
                    AccountEmuFolderPath = @"C:\Apps\Mesen_2.1.1_Windows",
                    AccountSystemRomPath = @"E:\Roms\Nintendo\nes",
                    AccountSystemManualPath = @"F:\Roms\Nintendo\nes\manuals",
                    AccountIsAdmin = false
                }
            );
        }
    }
}
