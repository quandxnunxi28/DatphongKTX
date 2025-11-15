using BusinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessObj
{
   public class AccountDAO
    {
        public static HostelUser GetAccountByEmailAndPassword(string userName, string password)
        {
            using (var _context = new HostelProjectContext())
            {
                return _context.HostelUsers.FirstOrDefault(a => a.Username == userName && a.Password == password);
            }
        }
        public static List<HostelUser> getAllHostelU()
        {
            using (var _context = new HostelProjectContext())
            {
                return _context.HostelUsers.ToList();
            }
        }
        public static HostelUser GetHostelUserById(int id)
        {
            using (var _context = new HostelProjectContext())
            {
                return _context.HostelUsers.FirstOrDefault(x => x.UserId == id);
            }
        }
        public static void updateUser(HostelUser user)
        {
            using (var _context = new HostelProjectContext())
            {
                var existing = _context.HostelUsers.FirstOrDefault(x => x.UserId == user.UserId);
                if (existing != null)
                {
                    // Copy tất cả giá trị từ p sang existing
                    //_context.Entry(existing).CurrentValues.SetValues(s);
                    //_context.SaveChanges();
                    if (user.Username != null) existing.Username = user.Username;
                    if (user.Role != null) existing.Role = user.Role;
                    if (user.Name != null) existing.Name = user.Name;
                    if (user.Gender != null) existing.Gender = user.Gender;
                    if (user.Dob != null) existing.Dob = user.Dob;
                    if (user.Phone != null) existing.Phone = user.Phone;
                    if (user.Email != null) existing.Email = user.Email;   
                    if (user.Address != null) existing.Address = user.Address;   
                    if (user.Status != null) existing.Status = user.Status;   
                    _context.SaveChanges();
                }
            }
        }
    }
}
