using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject.Services
{
    public class AccountService : IAccountService
    {
        public List<Account> GetAllAccounts()
        {
            try
            {
                using (AccountContext context = new AccountContext())
                {
                    return context.Accounts.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving accounts.", ex);
            }
        }

        public Account GetAccountById(int accountId)
        {
            try
            {
                using (AccountContext context = new AccountContext())
                {
                    return context.Accounts.FirstOrDefault(a => a.AccountID == accountId);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error retrieving account with ID {accountId}.", ex);
            }
        }

        public void AddAccount(Account account)
        {
            try
            {
                if (account == null)
                    throw new ArgumentNullException(nameof(account));

                using (AccountContext context = new AccountContext())
                {
                    context.Accounts.Add(account);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error adding account.", ex);
            }
        }

        public void UpdateAccount(Account account)
        {
            try
            {
                if (account == null)
                    throw new ArgumentNullException(nameof(account));

                using (AccountContext context = new AccountContext())
                {
                    Account trackedAccount = context.Accounts.FirstOrDefault(a => a.AccountID == account.AccountID);
                    if (trackedAccount != null)
                    {
                        context.Entry(trackedAccount).CurrentValues.SetValues(account);
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error updating account.", ex);
            }
        }

        public void DeleteAccount(int accountId)
        {
            try
            {
                using (AccountContext context = new AccountContext())
                {
                    Account account = context.Accounts.FirstOrDefault(a => a.AccountID == accountId);
                    if (account != null)
                    {
                        context.Accounts.Remove(account);
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error deleting account.", ex);
            }
        }
    }
}
