using OnlineShop.Db.Enums;

namespace OnlineShopWebApp.Helpers
{
    public static class StatusButtonClass
    {
        public static string GetStatusButtonClass(Status status)
        {
            return status switch
            {
                Status.created => "btn-warning",
                Status.processed => "btn-info",
                Status.on_the_way => "btn-primary",
                Status.delivered => "btn-success",
                Status.cancelled => "btn-danger",
                _ => "btn-secondary"
            };
        }
    }
}