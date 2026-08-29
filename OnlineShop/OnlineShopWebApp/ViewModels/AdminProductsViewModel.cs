namespace OnlineShopWebApp.ViewModels
{
    public class AdminProductsViewModel(List<BookForDisplayViewModel> books)
    {
        public List<BookForDisplayViewModel> BookForDisplayViewModels { get; set; } = books;
        public BookViewModel BookViewModel { get; set; } = new();
    }
}
