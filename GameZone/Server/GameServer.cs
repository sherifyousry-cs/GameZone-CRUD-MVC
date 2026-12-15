using GameZone.Data;
using GameZone.Models;
using GameZone.Setting;
using GameZone.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Formats.Asn1;

namespace GameZone.Server
{
    public class GameServer : IGameServer
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string _imageFolderPath;
        public GameServer(ApplicationDbContext applicationDbContext, IWebHostEnvironment webHostEnvironment)
        {
            _applicationDbContext = applicationDbContext;
            _webHostEnvironment = webHostEnvironment;
            _imageFolderPath = _imageFolderPath = Path.Combine(_webHostEnvironment.WebRootPath, FileSetting.ImageFolderPath.TrimStart('/', '\\'));
            Directory.CreateDirectory(_imageFolderPath);
            ;
        }

        IEnumerable<Game> IGameServer.GetGames()
        {
            return _applicationDbContext.Games
                .Include(g => g.Category)
                .Include(d => d.Devices)
                .ThenInclude(d => d.Device)
                 .AsNoTracking()
                .ToList();
        }

        public async Task CreateGame(CreateViewModel model)
        {
            var coverName = await SaveCover(model.Cover);
            Game game = new Game
            {
                Name = model.Name,
                Decarption = model.Description,
                Cover = coverName,
                CategoryId = model.CategoryId,
                Devices = model.SelectedDevices.Select(d => new GameDevice { DeviceId = d }).ToList()

            };
            await _applicationDbContext.Games.AddAsync(game);
            await _applicationDbContext.SaveChangesAsync();
        }

        public Game? GetById(int id)
        {
            return _applicationDbContext.Games
                .Include(g => g.Category)
                .Include(g => g.Devices)
                .ThenInclude(d => d.Device)
                .AsNoTracking()
                .SingleOrDefault(g => g.Id == id);
        }

        public async Task<Game?> Update(EditViewModel model)
        {
            var game = _applicationDbContext.Games
           .Include(g => g.Devices)
           .SingleOrDefault(g => g.Id == model.Id);

            if (game is null)
                return null;

            var hasNewCover = model.Cover is not null;
            var oldCover = game.Cover;

            game.Name = model.Name;
            game.Decarption = model.Description;
            game.CategoryId = model.CategoryId;
            game.Devices = model.SelectedDevices.Select(d => new GameDevice { DeviceId = d }).ToList();

            if (hasNewCover)
            {
                game.Cover = await SaveCover(model.Cover!);
            }

            var effectedRows = _applicationDbContext.SaveChanges();

            if (effectedRows > 0)
            {
                if (hasNewCover)
                {
                    var cover = Path.Combine(_imageFolderPath, oldCover);
                    File.Delete(cover);
                }

                return game;
            }
            else
            {
                var cover = Path.Combine(_imageFolderPath, game.Cover);
                File.Delete(cover);

                return null;
            }

        }
        private async Task<string> SaveCover(IFormFile cover)
        {
            var coverName = $"{Guid.NewGuid()}{Path.GetExtension(cover.FileName)}";

            var path = Path.Combine(_imageFolderPath, coverName);

            using var stream = File.Create(path);
            await cover.CopyToAsync(stream);

            return coverName;
        }

        public bool Delete(int id)
        {
            var isDeleted = false;

            var game = _applicationDbContext.Games.Find(id);

            if (game is null)
                return isDeleted;

            _applicationDbContext.Games.Remove(game);
            var effectedRows = _applicationDbContext.SaveChanges();

            if (effectedRows > 0)
            {
                isDeleted = true;

                var cover = Path.Combine(_imageFolderPath, game.Cover);
                File.Delete(cover);
            }

            return isDeleted;
        }

    }
}
        

       
   

