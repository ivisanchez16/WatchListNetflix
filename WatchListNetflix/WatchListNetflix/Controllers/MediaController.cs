using Microsoft.AspNetCore.Mvc;
using WatchListNetflix.Interfaces;

namespace WatchListNetflix.Controllers;

public class MediaController(IMediaRepository mediaRepository) : Controller
{
    public async Task<IActionResult> Index() => View(await mediaRepository.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var media = await mediaRepository.GetByIdAsync(id);
        if (media == null)
            return NotFound();

        return View(media);
    }
}
