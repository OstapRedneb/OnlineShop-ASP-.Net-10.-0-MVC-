using System;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;

namespace OnlineShop.Db.Services;

public class CartServiceDb(DatabaseContext database) : ICartService
{
    public List<Cart> GetAll()
    {
        return database
            .Carts
            .Include(cart => cart.Positions)
            .ThenInclude(position => position.Product)
            .AsNoTracking()
            .ToList();
    }
    public Cart? GetById(Guid id)
    {
        return database
            .Carts
            .Include(cart => cart.Positions)
            .ThenInclude(position => position.Product)
            .AsNoTracking()
            .FirstOrDefault(cart => cart.Id == id);
    }
    public bool Add(Cart? cart)
    {
        if (cart is null || database.Carts.Any(cartInMemory => cartInMemory.Id == cart.Id))
            return false;

        database.Carts.Add(cart);
        database.SaveChanges();

        return true;
    }
    public void AddRange(params List<Cart> carts)
    {
        carts.ForEach(cart => Add(cart));
    }
    public bool Update(Cart cart)
    {
        if (!database.Carts.Any(cartDb => cartDb.Id == cart.Id))
        {
            return Add(cart);
        }
        database.Carts.Update(cart);
        database.SaveChanges();
        return true;
    }
    public void Clear()
    {
        database.Carts.AddRange(database.Carts);
        database.SaveChanges();
    }
}
