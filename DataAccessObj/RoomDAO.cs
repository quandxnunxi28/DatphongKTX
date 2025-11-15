using BusinessObject;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessObj
{
   public class RoomDAO
    {
        public static List<Room> getAllRoom()
        {
            using (var _context = new HostelProjectContext())
            {
                return _context.Rooms.Include(x=>x.Hostel).ToList();
            }
        }
        
        public static void AddRoom(Room room)
        {
            using (var _context = new HostelProjectContext())
            {
                _context.Rooms.Add(room);
                _context.SaveChanges();
            }
        }

        public static Room GetRoomById(int id)
        {
            using (var _context = new HostelProjectContext())
            {
                return _context.Rooms.Include(r => r.Hostel).FirstOrDefault(r => r.RoomId == id);
            }
        }

        public static void EditRoomById(Room room)
        {

            using (var _context = new HostelProjectContext())
            {
                var existing = _context.Rooms.FirstOrDefault(x => x.RoomId == room.RoomId);
                if (existing != null)
                {
                    _context.Entry(existing).CurrentValues.SetValues(room);
                    _context.SaveChanges();
                }
            }

        }
        public static void ToggleStatus(int id)
        {
            using (var _context = new HostelProjectContext())
            {
                var room = _context.Rooms.FirstOrDefault(r => r.RoomId == id);
                if (room == null)
                {
                    throw new InvalidOperationException("Room not found.");
                }
                if (room.Status == "Active")
                {
                    room.Status = "InActive";
                    EditRoomById(room);
                }
                else
                {
                    room.Status = "Active";
                    EditRoomById(room);
                }
            }
        }
        public static int GetRoomCountByHostelId(int hostelId)
        {
            using (var context = new HostelProjectContext())
            {
                // Đếm số phòng thuộc hostel có HostelId tương ứng
                int count = context.Rooms.Count(r => r.HostelId == hostelId);
                return count;
            }
        }
    
}
}
