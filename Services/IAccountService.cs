using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Services
{
    public interface IAccountService
    {
        List<Account> GetAllAccounts();

        Account GetAccountById(int accountId);

        void AddAccount(Account account);

        void UpdateAccount(Account account);

        void DeleteAccount(int accountId);
    }
}
