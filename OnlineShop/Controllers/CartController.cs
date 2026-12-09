using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;
using OnlineShop.Models;
using OnlineShop.Services.Interfaces;
using OnlineShop.Services.JsonServices;

namespace OnlineShop.Controllers
{
    public class CartController(IProductService productService, ICartService cartService) : Controller
    {
        public IActionResult Index()
        {
            Cart? cart = cartService.GetById(Info.Info.CommonCartId);

            if (cart is null)
            {
                cart = new Cart() { Id = Info.Info.CommonCartId };
            }

            return View((CartViewModel)cart);
        }
        public IActionResult Add(Guid productId)
        {
            Cart? cart = cartService.GetById(Info.Info.CommonCartId);
            Product? product = productService.GetById(productId);

            if (product is null)
                return NotFound();

            if (cart is null)
            {
                cart = new Cart() { Id = Info.Info.CommonCartId, Positions = {new Position(){Product = product, Quantity = 1}} };
                cartService.Add(cart);
            }
            else
            {
                if (cart.Positions.Any(pos => pos.Product.Id == product.Id))
                    cart.Positions.First(pos => pos.Product.Id == productId).Quantity++;
                else
                    cart.Positions.Add(new Position(){Product = product, Quantity = 1});

                cartService.Update(cart);
            }

            return RedirectToAction("Index");
        }
        public IActionResult Update(Guid positionId, string change)
        {
            Cart? cart = cartService.GetById(Info.Info.CommonCartId);

            if (cart is null)
            {
                cart = new Cart() { Id = Info.Info.CommonCartId };
            }

            Position? position = cart.Positions?.FirstOrDefault(position => position.Id == positionId);

            if (position != null)
            {
                if (change == "incr")
                    position.Quantity++;

                else if (position.Quantity <= 1)
                    cart.Positions?.Remove(position);

                else 
                    position.Quantity--;
            }

            cartService.Update(cart);
            
            return RedirectToAction("Index");
        }
        public IActionResult Clear()
        {
            Cart? cart = cartService.GetById(Info.Info.CommonCartId);

            if (cart is null)
            {
                cart = new Cart() { Id = Info.Info.CommonCartId };
            }

            cart.Positions.Clear();
            cartService.Update(cart);

            return RedirectToAction("Index");
        }
    }
}
