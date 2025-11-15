using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BusinessObject;
using DataAccessObj;
using Service;
using AspNetCoreGeneratedDocument;

namespace HostelProject.Controllers
{
    
    public class RoomsController : Controller
    {
        private readonly HostelProjectContext _context;
        private readonly IRoomService iro;
        private readonly IAccountService iac;
        

        public RoomsController()
        {
            iac = new AccountService();
            iro = new RoomService();
            _context = new HostelProjectContext();
        }

        // GET: Rooms
        public async Task<IActionResult> Index()
        {
            var roomList = iro.getAllRoom();
            return View(roomList);
        }

        // GET: Rooms/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var room = iro.GetRoomById(id);
            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        // GET: Rooms/Create
        public IActionResult Create()
        {
            ViewData["HostelId"] = new SelectList(_context.Hostels, "HostelId", "HostelId");
            return View();
        }

        // POST: Rooms/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RoomId,HostelId,RoomNumber,Capacity,Status,Type")] Room room)
        {
            if (ModelState.IsValid)
            {
                iro.AddRoom(room);
                
                return RedirectToAction(nameof(Index));
            }
            ViewData["HostelId"] = new SelectList(_context.Hostels, "HostelId", "HostelId", room.HostelId);
            return View(room);
        }

        // GET: Rooms/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var room = iro.GetRoomById(id);
            if (room == null)
            {
                return NotFound();
            }
            ViewData["HostelId"] = new SelectList(_context.Hostels, "HostelId", "HostelId", room.HostelId);
            return View(room);
        }

        // POST: Rooms/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RoomId,HostelId,RoomNumber,Capacity,Occupied,Status,Type")] Room room)
        {
            if (id != room.RoomId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    iro.EditRoomById(room);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RoomExists(room.RoomId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["HostelId"] = new SelectList(_context.Hostels, "HostelId", "HostelId", room.HostelId);
            return View(room);
        }

        // GET: Rooms/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var room = await _context.Rooms
                .Include(r => r.Hostel)
                .FirstOrDefaultAsync(m => m.RoomId == id);
            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        // POST: Rooms/Delete/5
        [HttpPost, ActionName("Lock")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Lock(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
           

            room.Status = room.Status == "Available" ? "Disavailable" : "Available";

            iro.EditRoomById(room); // hoặc context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RoomExists(int id)
        {
            return _context.Rooms.Any(e => e.RoomId == id);
        }
        public async Task<IActionResult> RoomUsers(int roomId)
        {
            var room = _context.Rooms.FirstOrDefault(r => r.RoomId == roomId);
            if (roomId == null)
            {
                return NotFound();
            }

            var roomMember = _context.Allotments.Include(x => x.User).Where(x=>x.RoomId == roomId).ToList();
            if (roomMember == null)
            {
                return NotFound();
            }
            ViewBag.RoomId = roomId;
            ViewBag.RoomNumber = room.RoomNumber;
            //ViewBag.RoomNumber = room.RoomNumber; // hiển thị số phòng trên view
            return View(roomMember);
        }
        [HttpPost, ActionName("LockUser")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LockUser(int id, int roomId)
        {
            var user = await _context.HostelUsers.FindAsync(id);


            user.Status = user.Status == "Active" ? "InActive" : "Active";

            iac.updateUser(user); // hoặc context.SaveChangesAsync();
            return RedirectToAction(nameof(RoomUsers), new { roomId = roomId });
        }
        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id, int roomId)
        {
            var users = await _context.HostelUsers.FindAsync(id);

            var user = _context.Allotments.FirstOrDefault(x => x.UserId == id);
            var room = _context.Rooms.FirstOrDefault(x => x.RoomId == roomId);
            var payment = _context.Payments.FirstOrDefault(x => x.UserId == id);
            var visut = _context.Visitors.FirstOrDefault(x => x.UserId == id);
            var complain = _context.Complaints.FirstOrDefault(x => x.UserId == id);
            if(user != null)
            {
                _context.Allotments.Remove(user);
                
                if (room != null && room.Occupied > 0)
                {
                    room.Occupied -= 1;
                }
                
                
                _context.SaveChanges();
                
            }
           

           
            return RedirectToAction(nameof(RoomUsers), new { roomId = roomId });
        }
        public IActionResult ListByHostel(int hostelId)
        {
            var rooms = _context.Rooms
                .Where(r => r.HostelId == hostelId)
                .ToList();

            ViewBag.HostelId = hostelId;

            return View(rooms);
        }


        public IActionResult Book(int roomId)
        {
            var allotment = new Allotment
            {
                RoomId = roomId,
                // Có thể gán UserId từ Session ở đây
                UserId = HttpContext.Session.GetInt32("UserId"),
                AllotDate = DateOnly.FromDateTime(DateTime.Now),
                Status = "InActive"
            };
            _context.Allotments.Add(allotment);

            return View();
        }


    }
}
