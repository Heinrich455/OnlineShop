using Microsoft.AspNetCore.Mvc;

namespace OnlineShopWebApp.Helpers
{
    public static class CheckModelState
    {
        public static IActionResult? ModelStateIsNotValid(this ControllerBase controller)
        {
            if (!controller.ModelState.IsValid)
            {
                var errors = controller.ModelState
                    .Where(m => m.Value?.Errors.Count > 0)
                    .ToDictionary(
                        m => m.Key,
                        m => m.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return new JsonResult(new { success = false, errors });
            }
            return null;
        }
    }
}