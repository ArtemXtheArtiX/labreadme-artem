using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabReadMe_ArtemSh
{
    /// <summary>
    /// Класс для расчёта скидок в системе заказов компании «Аптека-Плюс».
    /// </summary>
    public class DiscountCalculator
    {
        /// <summary>
        /// Процент скидки при отсутствии заказов в прошлом месяце (10%).
        /// </summary>
        public decimal DiscountRate { get; } = 0.10m;

        /// <summary>
        /// Возвращает название компании.
        /// </summary>
        /// <returns>Название компании в виде строки.</returns>
        public string GetCompanyName()
        {
            return "Аптека-Плюс";
        }

        /// <summary>
        /// Рассчитывает цену со скидкой 10%, если по товару не было заказов в прошлом месяце.
        /// </summary>
        /// <param name="basePrice">Базовая цена лекарства.</param>
        /// <param name="hasOrdersLastMonth">Были ли заказы в прошлом месяце.</param>
        /// <returns>Цена со скидкой или базовая цена.</returns>
        public decimal GetDiscountedPrice(decimal basePrice, bool hasOrdersLastMonth)
        {
            if (hasOrdersLastMonth)
                return basePrice;

            return basePrice * (1.0m - DiscountRate);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var calculator = new DiscountCalculator();
            decimal price = 1000m;
            decimal discounted = calculator.GetDiscountedPrice(price, false);

            Console.WriteLine($"Компания: {calculator.GetCompanyName()}");
            Console.WriteLine($"Базовая цена: {price} руб.");
            Console.WriteLine($"Цена со скидкой (нет заказов в прошлом месяце): {discounted} руб.");

            Console.WriteLine("Автор: Артём Шмулевский, Группа: И-42");
        }
    }
}
