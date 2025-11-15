using BusinessObject;
using DataAccessObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class RoomRepo : IRoomRepo
    {

        public void AddRoom(Room room)
        {
            RoomDAO.AddRoom(room);
        }

        public void EditRoomById(Room room)
        {
            RoomDAO.EditRoomById(room);
        }

        public List<Room> getAllRoom()
        {
            return RoomDAO.getAllRoom();
        }

        public Room GetRoomById(int id)
        {
            return RoomDAO.GetRoomById(id);
        }

        public int GetRoomCountByHostelId(int hostelId)
        {
            return RoomDAO.GetRoomCountByHostelId(hostelId);
        }

        public void ToggleStatus(int id)
        {
            RoomDAO.ToggleStatus(id);
        }
    }
}
