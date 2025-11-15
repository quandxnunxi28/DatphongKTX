using BusinessObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
   public interface IRoomService
    {
        List<Room> getAllRoom();
        void AddRoom(Room room);
        Room GetRoomById(int id);
        void EditRoomById(Room room);
        void ToggleStatus(int id);
        int GetRoomCountByHostelId(int hostelId);
    }
}
