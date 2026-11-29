using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WatchListNetflix.Interfaces;
using WatchListNetflix.ViewModels;

namespace WatchListNetflix.Controllers;

public class MediaController(IMediaRepository repository, IWatchListRepository watchListRepository) : Controller
{
    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    public async Task<IActionResult> Index() => View(await repository.GetAllAsync());

    public async Task<IActionResult> Details(int id)
    {
        var media = await repository.GetByIdAsync(id);
        if (media == null)
            return NotFound();

        var model = new MediaViewModel { Media = media };
        if (CurrentUserId != null)
            model.WatchLists = await watchListRepository.GetAllByUserIdAsync(CurrentUserId);

        return View(model);
    }
}
