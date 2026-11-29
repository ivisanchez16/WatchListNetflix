using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WatchListNetflix.Interfaces;
using WatchListNetflix.ViewModels;

namespace WatchListNetflix.Controllers;

public class MediaController(IMediaRepository repository, IWatchListRepository watchListRepository, IWatchListItemRepository watchListItemRepository) : Controller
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
        {
            var watchLists = await watchListRepository.GetAllByUserIdAsync(CurrentUserId);
            var existingWatchListIds = await watchListItemRepository.GetWatchListIdsByMediaIdAndUserIdAsync(id, CurrentUserId);
            model.WatchLists = watchLists.Where(x => !existingWatchListIds.Contains(x.Id)).ToList();
        }

        return View(model);
    }
}
