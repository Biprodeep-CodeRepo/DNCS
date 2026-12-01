using DNCS.Application.Features.Notes.Create;
using DNCS.Application.Features.Notes.Queries;
using DNCS.Application.Interfaces;
using DNCS.WEB.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DNCS.WEB.Controllers;

[Authorize(Policy = "CanCreate")]
public class NotesController(
    CreateNoteHandler createHandler,
    GetNoteDetailsQueryHandler detailsHandler,
    GetMyNotesQueryHandler listHandler,
    ICurrentService currentService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var notes = await listHandler.HandleAsync(currentService.GetEmployeeId());
        return View(notes);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateNoteViewModel());

    [HttpPost]   // anti-forgery is now validated globally (see Program.cs)
    public async Task<IActionResult> Create(CreateNoteViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var noteId = await createHandler.HandleAsync(new CreateNoteCommand
        {
            Title = model.Title,
            Content = model.Content,
            CreatedByEmployeeID = currentService.GetEmployeeId()   // from the cookie, never from the form
        });

        return RedirectToAction(nameof(Details), new { id = noteId });
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var note = await detailsHandler.HandleAsync(id, currentService.GetEmployeeId());

        // FIX: return a proper 404 instead of throwing an exception (which became a 500 error page).
        if (note is null) return NotFound();

        return View(note);
    }
}
