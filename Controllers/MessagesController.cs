
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentLibrary.Models;

public class MessagesController : Controller
{
    private readonly StudentExchangeContext _context;

    public MessagesController(StudentExchangeContext context)
    {
        _context = context;
    }

    // GET: MESSAGES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Message.ToListAsync());
    }

    // GET: MESSAGES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var message = await _context.Message
            .FirstOrDefaultAsync(m => m.Id == id);
        if (message == null)
        {
            return NotFound();
        }

        return View(message);
    }

    // GET: MESSAGES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MESSAGES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Content,Timestamp,SenderId,ApplicationUser_Sender,ReceiverId,ApplicationUser_Receiver")] Message message)
    {
        if (ModelState.IsValid)
        {
            _context.Add(message);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(message);
    }

    // GET: MESSAGES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var message = await _context.Message.FindAsync(id);
        if (message == null)
        {
            return NotFound();
        }
        return View(message);
    }

    // POST: MESSAGES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Content,Timestamp,SenderId,ApplicationUser_Sender,ReceiverId,ApplicationUser_Receiver")] Message message)
    {
        if (id != message.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(message);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MessageExists(message.Id))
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
        return View(message);
    }

    // GET: MESSAGES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var message = await _context.Message
            .FirstOrDefaultAsync(m => m.Id == id);
        if (message == null)
        {
            return NotFound();
        }

        return View(message);
    }

    // POST: MESSAGES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var message = await _context.Message.FindAsync(id);
        if (message != null)
        {
            _context.Message.Remove(message);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MessageExists(int? id)
    {
        return _context.Message.Any(e => e.Id == id);
    }
}
