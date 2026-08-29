using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace OnlineShopWebApp.Helpers
{
    public static class DisplayName
    {
        public static string GetDisplayName(this Enum enumValue)
        {
            if (enumValue == null || string.IsNullOrWhiteSpace(enumValue.ToString()))
            {
                return "Не указан";
            }

            var enumType = enumValue.GetType();
            string enumName = enumValue.ToString();

            if (int.TryParse(enumName, out _)) // Проверяем, является ли строка числом
            {
                var defaultValue = Enum.ToObject(enumType, 0); // Получаем первое значение (обычно 0)
                return ((Enum)defaultValue).GetDisplayName(); // Рекурсивно получаем правильное название
            }

            var member = enumType.GetMember(enumName).FirstOrDefault();
            if (member == null)
            {
                return "Не указан"; // Или другое подходящее значение
            }

            var displayAttribute = member.GetCustomAttribute<DisplayAttribute>();
            if (displayAttribute != null && !string.IsNullOrEmpty(displayAttribute.Name))
            {
                return displayAttribute.Name;
            }

            return enumName; // Возвращаем само значение, если атрибут отсутствует
        }
    }
}