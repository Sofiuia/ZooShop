using ZooShop.Components.Models;

namespace ZooShop.Components.Services;

public class CartService
{
    public event Action? OnChange;
    private readonly List<CartItem> _items = new();

    public void AddItem(Product product)
    {
        var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            _items.Add(new CartItem { Product = product, Quantity = 1 });
        }
        OnChange?.Invoke();
    }

    public void RemoveFromCart(Product product)
    {
        var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);
        if (existing != null)
        {
            _items.Remove(existing);
            OnChange?.Invoke();
        }
    }

    public void DecreaseQuantity(Product product)
    {
        var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);
        if (existing != null)
        {
            existing.Quantity--;
            if (existing.Quantity <= 0)
                _items.Remove(existing);

            OnChange?.Invoke();
        }
    }

    public void ClearCart()
    {
        _items.Clear();
        OnChange?.Invoke();
    }

    public int GetTotalItems() => _items.Sum(i => i.Quantity);
    public List<CartItem> GetItems() => _items;
    public decimal GetTotalPrice() => _items.Sum(i => i.Product.Price * i.Quantity);
}
