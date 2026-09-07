using OnlineShop.Db.Enums;
using OnlineShop.Db.Models;
using OnlineShopWebApp.ViewModels;

namespace OnlineShopWebApp.Helpers
{
    public static class Mapping
    {
        public static AdminProductsViewModel ToAdminProductsViewModel(this List<Book> books)
            => new(books.ToBookForDisplayViewModels());

        public static List<BookForDisplayViewModel> ToBookForDisplayViewModels(this List<Book> books)
            => [.. books.Select(x => x.ToBookForDisplayViewModel())];

        public static BookForDisplayViewModel ToBookForDisplayViewModel(this Book book) => new()
        {
            Id = book.Id,
            Name = book.Name,
            Author = book.Author,
            Cost = book.Cost,
            NumberOfPages = book.NumberOfPages,
            Description = book.Description,
            Genre = book.Genre,
            Cover = book.Cover
        };

        public static Book ToBook(this BookViewModel bookViewModel) => new()
        {
            Name = bookViewModel.Name,
            Author = bookViewModel.Author ?? "Не указан",
            NumberOfPages = bookViewModel.NumberOfPages ?? 1,
            Cost = bookViewModel.Cost ?? decimal.Zero,
            Description = bookViewModel.Description,
            Cover = bookViewModel.Cover ?? CoverType.unknown,
            Genre = bookViewModel.Genre ?? Genres.unknown
        };

        public static BasketViewModel ToBasketViewModel(this Basket basket) => new()
        {
            Id = basket.Id,
            UserId = basket.UserId,
            PositionsInBasket = basket.PositionsInBasket
        };
         
        public static PositionInBasketViewModel ToPositionInBasketViewModel(this PositionInBasket positionInBasket) => new()
        {
            Id = positionInBasket.Id,
            BookId = positionInBasket.BookId,
            BasketId = positionInBasket.BasketId,
            Book = positionInBasket.Book,
            Basket = positionInBasket.Basket,
            Quantity = positionInBasket.Quantity
        };

        public static List<OrderViewModel> ToOrderViewModels(this List<Order> orders)
            => [.. orders.Select(x => x.ToOrderViewModel())];

        public static OrderViewModel ToOrderViewModel(this Order order) => new()
        {
            Id = order.Id,
            UserId = order.UserId,
            UserLogin = order.UserLogin,
            UserName = order.UserName,
            Address = order.Address,
            Phone = order.Phone,
            TotalPrice = order.Price,
            OrderItemViewModels = order.OrderItems.ToOrderItemViewModels(),
            DateTime = order.DateTime,
            Status = order.Status
        };

        public static List<OrderItemViewModel> ToOrderItemViewModels(this List<OrderItem> orderItems)
            => [.. orderItems.Select(x => x.ToOrderItemViewModel())];

        public static OrderItemViewModel ToOrderItemViewModel(this OrderItem orderItem) => new()
        {
            Id = orderItem.Id,
            BookName = orderItem.BookName,
            Quantity = orderItem.Quantity,
            Price = orderItem.Price
        };

        public static List<RoleViewModel> ToRoleViewModels(this List<Role> roles)
            => [.. roles.Select(x => x.ToRoleViewModel())];

        public static RoleViewModel ToRoleViewModel(this Role role) => new()
        {
            Id = role.Id,
            Name = role.Name!
        };

        public static Role ToRole(this RoleViewModel roleViewModel) => new()
        {
            Id = roleViewModel.Id,
            Name = roleViewModel.Name
        };

        public static List<OrderItem> ToOrderItems(this List<PositionInBasket> positionInBaskets)
            => [.. positionInBaskets.Select(x => x.ToOrderItem())];

        public static OrderItem ToOrderItem(this PositionInBasket positionInBasket) => new()
        {
            BookName = positionInBasket.Book.Name,
            Quantity = positionInBasket.Quantity,
            Price = positionInBasket.Book.Cost,
        };
    }
}