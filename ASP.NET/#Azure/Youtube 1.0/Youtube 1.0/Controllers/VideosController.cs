using Microsoft.AspNetCore.Mvc;
using Azure.Storage.Blobs;
using Youtube_1._0.Models;

namespace Youtube_1._0.Controllers
{
    public class VideosController : Controller
    {
        private readonly BlobContainerClient? _blobContainerClient;

        public VideosController(BlobContainerClient blobContainerClient)
        {
            _blobContainerClient = blobContainerClient;
        }

        public async Task<IActionResult> Index()
        {
            var videos = new List<Video>();
            await foreach (var blobItem in _blobContainerClient!.GetBlobsAsync())
            {
                var blobClient = _blobContainerClient.GetBlobClient(blobItem.Name);
                videos.Add(new Video()
                {
                    Title = Path.GetFileNameWithoutExtension(blobItem.Name),
                    Url = blobClient.Uri.AbsoluteUri
                });
            }
            return View(videos);
        }

        [HttpGet]
        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile videoFile, string title)
        {
            if (videoFile == null || videoFile.Length == 0)
            {
                return BadRequest("File was not found");
            }
            var blobClient = _blobContainerClient?.GetBlobClient(videoFile.FileName);
            await blobClient!.UploadAsync(videoFile.OpenReadStream(), true);

            return RedirectToAction("Index");
        }

        public IActionResult Watch(string url)
        {
            var video = new Video() { Url = url };
            return View(video);
        }
    }
}