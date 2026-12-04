using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using WebDog.Models.Breed;
using WebDog.Models.Dog;

using WebDogApp.Core.Contracts;
using WebDogApp.Infrastructure.Data.Domain;

namespace WebDog.Controllers
{
    public class DogController : Controller
    {
        private readonly IDogServices _dogService;
        private readonly IBreedServices _breedService;

        public DogController(IDogServices dogService, IBreedServices breedService)
        {
            _dogService = dogService;
            _breedService = breedService;
        }

        public ActionResult Index(string searchStringBreed, string searchStringName, string searchStringAge)
        {
            List<IndexVM> dogs = _dogService.GetDogs(searchStringBreed, searchStringName, searchStringAge)
                .Select(item => new IndexVM
                {
                    Id = item.Id,
                    Name = item.Name,
                    Age = item.Age,
                    BreedName = item.Breed.Name,
                    Color = item.Color,
                    Picture = item.Picture
                }).ToList();

            return View(dogs);
        }

        // GET: DogController/Details/5
        public ActionResult Details(int id)
        {
            Dog item = _dogService.GetDogById(id);

            if (item == null)
            {
                return NotFound();
            }

            DetailsVM dog = new DetailsVM()
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                BreedName = item.Breed.Name,
                Color = item.Color,
                Picture = item.Picture
            };

            return View(dog);
        }

        // GET: DogController/Create
        public ActionResult Create()
        {
            var dog = new CreateVM();
            dog.Breeds = _breedService.GetBreeds()
                .Select(c => new BreedPairViewModel()
                {
                    Id = c.Id,
                    Name = c.Name,
                }).ToList();
            return View(dog);
        }

        // POST: DogController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([FromForm] CreateVM dog)
        {
            if (ModelState.IsValid)
            {
                var created = _dogService.Create(
                    dog.Name,
                    dog.Age,
                    dog.BreedId,
                    dog.Color,
                    dog.Picture);

                if (created)
                {
                    return RedirectToAction(nameof(Index));
                }
            }

            dog.Breeds = _breedService.GetBreeds()
                .Select(c => new BreedPairViewModel()
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToList();

            return View(dog);
        }

        // GET: DogController/Edit/5
        public ActionResult Edit(int id)
        {
            Dog item = _dogService.GetDogById(id);

            if (item == null)
            {
                return NotFound();
            }

            EditVM dog = new EditVM()
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                BreedId = item.BreedId,
                Color = item.Color,
                Picture = item.Picture
            };

            dog.Breeds = _breedService.GetBreeds()
                .Select(c => new BreedPairViewModel()
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToList();

            return View(dog);
        }

        // POST: DogController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, EditVM bindingModel)
        {
            if (ModelState.IsValid)
            {
                var updated = _dogService.UpdateDog(id,bindingModel.Name,bindingModel.Age,
                    bindingModel.BreedId,bindingModel.Color,bindingModel.Picture);
                if (updated)
                {
                    return this.RedirectToAction("Index");
                }
            }
            return View(bindingModel);
        }

        // GET: DogController/Delete/5
        public ActionResult Delete(int id)
        {
            Dog item = _dogService.GetDogById(id);
            if(item == null)
            {
                return NotFound();
            }
            DeleteVM dog = new DeleteVM()
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                BreedName = item.Breed.Name,
                Picture = item.Picture
            };
            return View(dog);
        }

        // POST: DogController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            var deleted = _dogService.RemoveById(id);
            if (deleted)
            {
                return this.RedirectToAction("Index", "Dog");
            }
            else
            {
                return View();
            }
        }
    }
}
