using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiyaGolfClub201.Contexts;
using TiyaGolfClub201.Helpers;
using TiyaGolfClub201.Models;
using TiyaGolfClub201.ViewModels.EventViewModel;

namespace TiyaGolfClub201.Areas.Admin.Controllers;
[Area("Admin")]
public class EventController : Controller
{
    private readonly AppDbContext _connect;
    private readonly IWebHostEnvironment _environment;
    private readonly string FolderPath;
    public EventController(AppDbContext context, IWebHostEnvironment environment)
    {
        _connect = context;
        _environment = environment;
        FolderPath = Path.Combine(_environment.WebRootPath,"images");
    }
    public async Task<IActionResult> Index()
    {
        var events = await _connect.Events.Select(e => new EventGetVM()
        {
            Id = e.Id,
            Title=e.Title,
            Description=e.Description,
            Price=e.Price,
            ImagePath=e.ImagePath,
            EventDate=e.EventDate,
            LocationCountry = e.Location.Country,
            LocationCity=e.Location.City
        }).ToListAsync();
        return View(events);
    }

    public async Task<IActionResult> Create()
    {
        await SendLocationWithViewBag();
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(EventCreateVM vm)
    {
        await SendLocationWithViewBag();
        if (!ModelState.IsValid)
        {
            return View(vm);
        }
        var existLocation = await _connect.Locations.AnyAsync(x => x.Id == vm.LocationId);
        if (!existLocation)
        {
            ModelState.AddModelError("", "This location is not valid");
            return View(vm);
        }
        if (vm.Image.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError("", "Wrog format. Image maximum size must be 2 mb");
            return View(vm);
        }
        if (!vm.Image.ContentType.Contains("image"))
        {
            ModelState.AddModelError("", "Wrog format. Please upload file with image type");
            return View(vm);
        }

        string uniqueFileName = await vm.Image.FileUploadAsync(FolderPath);
        Event events = new()
        {
            Title = vm.Title,
            Description = vm.Description,
            Price=vm.Price,
            EventDate = vm.EventDate,
            LocationId = vm.LocationId,
            ImagePath = uniqueFileName
        };
        await _connect.AddAsync(events);
        await _connect.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var events = await _connect.Events.FindAsync(id);
        if(events is null)
        {
            return NotFound();
        }

        EventUpdateVM vm = new()
        {
            Id = events.Id,
            Title = events.Title,
            Description = events.Description,
            Price = events.Price,
            EventDate = events.EventDate,
        };
        await SendLocationWithViewBag();
        return View(vm);
    }
    public async Task<IActionResult> Update(EventUpdateVM vm)
    {
        await SendLocationWithViewBag();
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var existEvent =await _connect.Events.FindAsync(vm.Id);
        if(existEvent is null)
        {
            return BadRequest();
        }
      
       
        var isExistCategory = await _connect.Locations.AnyAsync(x => x.Id == vm.LocationId);

        if (!isExistCategory)
        {
            ModelState.AddModelError("PositioId", "This position is not found");
            return View(vm);
        }


        if (!vm.Image?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("Image", "Image maximum size must be 2 mb");
            return View(vm);
        }

        if (!vm.Image?.CheckType("image") ?? false)
        {
            ModelState.AddModelError("Image", "You can only upload file with image type");
            return View(vm);
        }


        existEvent.Title = vm.Title;
        existEvent.Description = vm.Description;
        existEvent.LocationId = vm.LocationId;

        if (vm.Image is { })
        {
            string newImagePath = await vm.Image.FileUploadAsync(FolderPath);

            string deletedImagePath = Path.Combine(FolderPath, existEvent.ImagePath);
            FileHelper.FileDelete(deletedImagePath);

            existEvent.ImagePath = newImagePath;
        }

        _connect.Events.Update(existEvent);
        await _connect.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var events = await _connect.Events.FindAsync(id);
        if (events is null)
        {
            return NotFound();
        }
        _connect.Events.Remove(events);
        await _connect.SaveChangesAsync();

        string deletedFilePath = Path.Combine(FolderPath, events.ImagePath);
        FileHelper.FileDelete(deletedFilePath);
        return RedirectToAction(nameof(Index));
    }
    public async Task SendLocationWithViewBag()
    {
        var locations = await _connect.Locations
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Country + " - " + x.City
            })
            .ToListAsync();

        ViewBag.Locations = locations;
    }



}
