namespace Tipograf.Api.Services
{
    public class OrderService
    {
        public decimal CalculateOrderSum(int тираж, decimal ценаЗаЕд)
        {
            if (тираж <= 0)
                throw new ArgumentException("Тираж должен быть > 0");

            if (ценаЗаЕд <= 0)
                throw new ArgumentException("Цена должна быть > 0");

            return тираж * ценаЗаЕд;
        }

        public bool IsValidStatus(string статус)
        {
            return статус is "Новый" or "В работе" or "Завершён";
        }
    }
}
