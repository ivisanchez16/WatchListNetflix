using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WatchListNetflix.Interfaces;
using WatchListNetflix.Models;
using WatchListNetflix.ViewModels;

namespace WatchListNetflix.Controllers;

[Authorize]
public class WatchListController(IWatchListRepository watchListRepository, IWatchListItemRepository watchListItemRepository, IMediaRepository mediaRepository) : Controller
{
    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    public async Task<IActionResult> Index()
    {
        if (CurrentUserId == null)
            return Unauthorized();

        var watchLists = await watchListRepository.GetAllByUserIdAsync(CurrentUserId);
        return View(watchLists);
    }

    public IActionResult Create()
    {
        return View("Edit", new WatchListViewModel());
    }

    public async Task<IActionResult> Edit(int id)
    {
        if (CurrentUserId == null)
            return Unauthorized();
        var watchList = await watchListRepository.GetByIdAndUserIdAsync(id, CurrentUserId);
        if (watchList == null)
            return NotFound();

        var model = new WatchListViewModel { Id = watchList.Id, Name = watchList.Name, Description = watchList.Description };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(WatchListViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        if (CurrentUserId == null)
            return Unauthorized();

        if (model.Id == 0)
        {
            var watchList = new WatchList { Name = model.Name, Description = model.Description, UserId = CurrentUserId, CreatedDate = DateTime.UtcNow };
            await watchListRepository.AddAsync(watchList);
        }
        else
        {
            var watchList = await watchListRepository.GetByIdAndUserIdAsync(model.Id, CurrentUserId);
            if (watchList == null)
                return NotFound();
            watchList.Name = model.Name;
            watchList.Description = model.Description;
            await watchListRepository.UpdateAsync(watchList);
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (CurrentUserId == null)
            return Unauthorized();

        var watchlist = await watchListRepository.GetByIdAndUserIdAsync(id, CurrentUserId);
        if (watchlist == null)
            return NotFound();

        return View(watchlist);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmDelete(int id)
    {
        if (CurrentUserId == null)
            return Unauthorized();
        var watchList = await watchListRepository.GetByIdAndUserIdAsync(id, CurrentUserId);
        if (watchList == null)
            return NotFound();

        await watchListRepository.DeleteAsync(watchList);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        if (CurrentUserId == null)
            return Unauthorized();
        var watchList = await watchListRepository.GetByIdAndUserIdAsync(id, CurrentUserId);
        if (watchList == null)
            return NotFound();

        var model = new WatchListViewModel
        {
            Id = watchList.Id,
            Name = watchList.Name,
            Description = watchList.Description,
            CreatedDate = watchList.CreatedDate,
            Items = await watchListItemRepository.GetAllByWatchListIdAsync(id)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMedia(int watchListId, int mediaId)
    {
        if (CurrentUserId == null)
            return Unauthorized();

        var watchList = await watchListRepository.GetByIdAndUserIdAsync(watchListId, CurrentUserId);
        if (watchList == null)
            return NotFound();

        var media = await mediaRepository.GetByIdAsync(mediaId);
        if (media == null)
            return NotFound();

        var alreadyExists = await watchListItemRepository.ExistsAsync(watchListId, mediaId);
        if (alreadyExists)
            return RedirectToAction(nameof(Details), new { id = watchListId });

        var watchListItem = new WatchListItem { WatchListId = watchListId, MediaId = mediaId, AddedDate = DateTime.Now };
        await watchListItemRepository.AddAsync(watchListItem);
        return RedirectToAction(nameof(Details), new { id = watchListId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveMedia(int watchListId, int mediaId)
    {
        if (CurrentUserId == null)
            return Unauthorized();

        var watchList = await watchListRepository.GetByIdAndUserIdAsync(watchListId, CurrentUserId);
        if (watchList == null)
            return NotFound();

        var media = await mediaRepository.GetByIdAsync(mediaId);
        if (media == null)
            return NotFound();

        var watchListItem = (await watchListItemRepository.GetAllByWatchListIdAsync(watchListId)).FirstOrDefault(x => x.MediaId == mediaId);
        if (watchListItem == null)
            return NotFound();

        await watchListItemRepository.DeleteAsync(watchListItem);
        return RedirectToAction(nameof(Details), new { id = watchListId });
    }
}
