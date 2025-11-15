using BusinessObject;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepo iac;
        public AccountService()
        {
            iac = new AccountRepo();
        }
        public HostelUser GetAccountByEmailAndPassword(string userName, string password)
        {
            return iac.GetAccountByEmailAndPassword(userName, password);
        }

        public List<HostelUser> getAllHostelU()
        {
            return iac.getAllHostelU();
        }

        public HostelUser GetHostelUserById(int id)
        {
            return iac.GetHostelUserById(id);
        }

        public void updateUser(HostelUser user)
        {
            iac.updateUser(user);
        }
    }
}
