using BusinessObject;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepo iro;
        public RoomService()
        {
            iro = new RoomRepo();

        }
        public void AddRoom(Room room)
        {
            iro.AddRoom(room);
        }

        public void EditRoomById(Room room)
        {
            iro.EditRoomById(room);
        }

        public List<Room> getAllRoom()
        {
           return iro.getAllRoom();
        }

        public Room GetRoomById(int id)
        {
            return iro.GetRoomById(id);
        }

        public int GetRoomCountByHostelId(int hostelId)
        {
            return iro.GetRoomCountByHostelId(hostelId);
        }

        public void ToggleStatus(int id)
        {
            iro.ToggleStatus(id);
        }
    }
}
