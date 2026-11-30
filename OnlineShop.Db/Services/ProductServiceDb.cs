using System;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;

namespace OnlineShop.Db.Services;

public class ProductServiceDb(DatabaseContext database) : IProductService
{
    public List<Product> GetAll()
    {
        return database
            .Products
            .AsNoTracking()
            .Include(p => p.Positions)
            .Where(product => !product.IsDeleted)
            .ToList();
    }
    public List<Product> GetAllWithDeleted()
    {
        return database
            .Products
            .AsNoTracking()
            .Include(p => p.Positions)
            .ToList();
    }
    public Product? GetById(Guid id)
    {
        Product product = database.Products.AsNoTracking().FirstOrDefault(product => product.Id == id);
        database.Entry(product).Collection(prod => prod.Positions).Load();
        return product;
    }
    public bool Add(Product? product)
    {
        if (product is null || database.Products.Any(productInMemory => productInMemory.Id == product.Id))
            return false;

        database.Products.Add(product);
        database.SaveChanges();

        return true;
    }
    public void AddRange(params List<Product> products)
    {
        products.ForEach(product => Add(product));
    }
    public bool Update(Product product)
    {
        if (!database.Products.Any(productDb => productDb.Id == product.Id))
        {
            return Add(product);
        }
        database.Products.Update(product);
        database.SaveChanges();
        return true;
    }
    public void Clear()
    {
        database.Products.AddRange(database.Products);
        database.SaveChanges();
    }
}
