using System;

namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            if (count <= 0 || price <= 0 || discount < 0 || discount > 100)
            {
                return -1;
            }

            float categoryCoefficient;

            switch (categoryId)
            {
                case 1:
                    categoryCoefficient = 2.3f;
                    break;

                case 2:
                    categoryCoefficient = 4.5f;
                    break;

                default:
                    return -1;
            }

            // процент потерь поставщика
            float supplierLoss;

            switch (supplierId)
            {
                case 1:
                    supplierLoss = 0.001f;
                    break;

                case 2:
                    supplierLoss = 0.005f;
                    break;

                default:
                    return -1;
            }

            // базовый объём закупки
            double baseQuantity = count * price * (1 - discount / 100.0) * categoryCoefficient;

            // учёт страхового запаса
            double result = baseQuantity / (1 - supplierLoss);

            if (double.IsNaN(result) || double.IsInfinity(result) || result > int.MaxValue)
            {
                return -1;
            }

            return (int)Math.Ceiling(result);
        }
    }
}