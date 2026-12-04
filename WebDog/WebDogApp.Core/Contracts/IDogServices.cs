using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using WebDogApp.Infrastructure.Data.Domain;

namespace WebDogApp.Core.Contracts
{
    public interface IDogServices
    {
        bool Create(string name, int age, int breedId,string color, string picture);

        bool UpdateDog(int dogId,string name,int age,int breedId,string color,string picture);

        List<Dog> GetDogs();

        Dog GetDogById(int dogId);

        bool RemoveById(int dogId);

        List<Dog> GetDogs(string searchStringBreed,string searchStringName,string searchStringAge);
    }
}
