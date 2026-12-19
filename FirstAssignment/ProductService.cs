using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    using System;
    using System.Collections.Generic;

    public static class ProductService
    {
        public static List<Product> SearchProducts(
            List<Product> products, Func<Product, bool> condition)
        {
            List<Product> result = new();

            foreach (Product product in products)
            {
                if (condition(product))
                    result.Add(product);
            }

            return result;
        }


        public static void PrintReport(
            List<Product> products, Action<Product> action)
        {
            foreach (Product product in products)
            {
                action(product);
            }
        }

 
        public static List<string> TransformProducts(
            List<Product> products, Func<Product, string> transform)
        {
            List<string> result = new();

            foreach (Product product in products)
            {
                result.Add(transform(product));
            }

            return result;
        }

        public static List<Product> FilterProducts(
            List<Product> products, Predicate<Product> condition)
        {
            return SearchProducts(products, p => condition(p));
        }
    }
}
