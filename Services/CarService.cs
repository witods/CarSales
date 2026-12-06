using CarSales.Database;
using CarSales.Enums;
using CarSales.Models;
using CarSales.Models.Database;
using CarSales.Models.Forms;
using CarSales.Utilities;
using Microsoft.EntityFrameworkCore;

namespace CarSales.Services
{
    public class CarService
    {
        private readonly DatabaseContext _databasesContext;

        public CarService(DatabaseContext databasesContext)
        {
            _databasesContext = databasesContext;
        }


        public async Task<List<CarModel>> GetCarsAsync(CarQueryParametersModel parameters)
        {
            IQueryable<CarModel> query = _databasesContext.Cars.AsQueryable();

            // Filtering
            if (!string.IsNullOrEmpty(parameters.Make))
            {
                query = query.Where(c => c.Make.Equals(parameters.Make));
            }

            if (!string.IsNullOrEmpty(parameters.Model))
            {
                query = query.Where(c => c.Model == parameters.Model);
            }

            if (parameters.Year.HasValue)
            {
                query = query.Where(c => c.Year == parameters.Year.Value);
            }

            // Sorting
            query = parameters.SortBy switch
            {
                CarSortEnum.Price => parameters.SortDescending ? query.OrderByDescending(c => c.Price) : query.OrderBy(c => c.Price),
                CarSortEnum.Year => parameters.SortDescending ? query.OrderByDescending(c => c.Year) : query.OrderBy(c => c.Year),
                _ => parameters.SortDescending ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt),

                
            };

            return await Utility.GetPageAsync<CarModel>(query, parameters.Page);
        }

        public async Task<bool> CreateCarAsync(CreateCarFormModel createCarForm)
        {
            string? imageUrl = await Utility.UploadCarImage(createCarForm.Image!);
            if (imageUrl == null)
            {
                return false;
            }

            CarModel car = new CarModel
            {
                Make = createCarForm.Make.ToUpper(),
                Model = createCarForm.Model.ToUpper(),
                Year = createCarForm.Year,
                Price = createCarForm.Price,
                Description = createCarForm.Description,
                Color = createCarForm.Color.ToUpper(),
                ImageUrl = imageUrl,
            };

            try
            {
                await _databasesContext.Cars.AddAsync(car);
                if (await _databasesContext.SaveChangesAsync() > 0)
                {
                    return true;
                }
            }
            catch
            {
                Utility.DeleteImage(imageUrl);
                throw;
            }

            Utility.DeleteImage(imageUrl);
            return false;
        }

        public async Task<bool> EditCarAsync(CreateCarFormModel createCarForm)
        {
            CarModel? car = await _databasesContext.Cars
                .FirstOrDefaultAsync(c => c.Id == createCarForm.Id);
            if (car == null)
            {
                return false;
            }

            string? oldImageUrl = null;
            string? newImageUrl = null;
            if (createCarForm.Image != null)
            {
               newImageUrl = await Utility.UploadCarImage(createCarForm.Image);
                if (newImageUrl == null)
                {
                    return false;
                }
                oldImageUrl = car.ImageUrl;
                car.ImageUrl = newImageUrl;
            }

            car.Make = createCarForm.Make.ToUpper();
            car.Model = createCarForm.Model.ToUpper();
            car.Year = createCarForm.Year;
            car.Price = createCarForm.Price;
            car.Description = createCarForm.Description;
            car.Color = createCarForm.Color.ToUpper();

            try
            {
                _databasesContext.Cars.Update(car);
                if (await _databasesContext.SaveChangesAsync() > 0)
                {
                    if (oldImageUrl != null)
                    {
                        Utility.DeleteImage(oldImageUrl);
                    }
                    return true;
                }
            }
            catch
            {
                if (newImageUrl != null)
                {
                    Utility.DeleteImage(newImageUrl);
                }
                throw;
            }

            if (newImageUrl != null)
            {
                Utility.DeleteImage(newImageUrl);
            }
            return false;
        }

        public async Task<bool> DeleteCarAsync(int id)
        {
            CarModel? car = await _databasesContext.Cars.FirstOrDefaultAsync(c => c.Id == id);
            if (car == null)
            {
                return false;
            }

            _databasesContext.Cars.Remove(car);
            if (await _databasesContext.SaveChangesAsync() == 0)
            {
                return false;
            }

            Utility.DeleteImage(car.ImageUrl);
            return true;
        }

        public async Task<CarModel?> GetCarByIdAsync(int id)
        {
            return await _databasesContext.Cars
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
