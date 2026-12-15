using GameZone.Server;
using GameZone.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GameZone.Controllers
{

    public class GamesController : Controller
    {
        private readonly ICategareServer _categare;
        private readonly IDeviceServer _device;
        private readonly IGameServer _gameServer;

        public GamesController(ICategareServer categare, IDeviceServer device, IGameServer gameServer)
        {
            _categare = categare;
            _device = device;
            _gameServer = gameServer;
        }

        public IActionResult Index()
        {
            var games = _gameServer.GetGames();
            return View(games);
        }
        public IActionResult Details(int id)
        {
            var game = _gameServer.GetById(id);

            if (game is null)
                return NotFound();

            return View(game);
        }

        public IActionResult Create()
        {
           CreateViewModel viewModel = new CreateViewModel
           {
               Categories = _categare.GetCategare(),
               Devices = _device.GetListItems()
           };
            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateViewModel model)
        {
            if(!ModelState.IsValid)
            {
                model.Categories = _categare.GetCategare();
                model.Devices = _device.GetListItems();
                return View(model);
            }
            await _gameServer.CreateGame(model);
            return RedirectToAction(nameof(Index));
           
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var game = _gameServer.GetById(id);

            if (game is null)
                return NotFound();

            EditViewModel viewModel = new()
            {
                Id = id,
                Name = game.Name,
                Description = game.Decarption,
                CategoryId = game.CategoryId,
                SelectedDevices = game.Devices.Select(d => d.DeviceId).ToList(),
                Categories = _categare.GetCategare(),
                Devices = _device.GetListItems(),
                CurrentCover = game.Cover
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = _categare.GetCategare();
                model.Devices = _device.GetListItems();
                return View(model);
            }

            var game = await _gameServer.Update(model);

            if (game is null)
                return BadRequest();

            return RedirectToAction(nameof(Index));
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var isDeleted = _gameServer.Delete(id);

            return isDeleted ? Ok() : BadRequest();
        }

    }
}
