using Linq_Task.Data;

namespace Linq_Task;

internal class Program
{
    static void Main(string[] args)
    {
        using var context = new ApplicationDbContext();

        // 1 - List all customers' first and last names along with their email addresses.

        var customers = context.Customers
            .Select(customer => new
            {
                customer.FirstName,
                customer.LastName,
                customer.Email
            });

        foreach (var customer in customers)
        {
            Console.WriteLine($"Name: {customer.FirstName} {customer.LastName}, Email: {customer.Email}");
        }



        // 2 - Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).

        var ordersByStaff = context.Orders
            .Where(order => order.StaffId == 3);

        foreach (var order in ordersByStaff)
        {
            Console.WriteLine($"Order ID: {order.OrderId}, Customer ID: {order.CustomerId}, Order Status: {order.OrderStatus}, Order Date: {order.OrderDate}, Required Date: {order.RequiredDate}, Shipped Date: {order.ShippedDate}, Store ID: {order.StoreId}, Staff ID: {order.StaffId}");
        }




        // 3 - Get all products that belong to a category named "Mountain Bikes".

        var productsWithCategory = context.Products
            .Join(
                context.Categories,
                product => product.CategoryId,
                category => category.CategoryId,
                (product, category) => new { Product = product, Category = category })
            .Where(item => item.Category.CategoryName == "Mountain Bikes");

        foreach (var item in productsWithCategory)
        {
            Console.WriteLine($"Product ID: {item.Product.ProductId}, Product Name: {item.Product.ProductName}, Brand ID: {item.Product.BrandId}, Category ID: {item.Product.CategoryId}, Model Year: {item.Product.ModelYear}, List Price: {item.Product.ListPrice}, Category Name: {item.Category.CategoryName}");
        }




        // 4 - Count the total number of orders per store.

        var orderCountsPerStore = context.Orders
            .GroupBy(order => new { order.StoreId, order.Store.StoreName })
            .Select(group => new
            {
                group.Key.StoreId,
                group.Key.StoreName,
                TotalOrders = group.Count()
            });

        foreach (var store in orderCountsPerStore)
        {
            Console.WriteLine($"Store ID: {store.StoreId}, Store Name: {store.StoreName}, Total Orders: {store.TotalOrders}");
        }




        // 5 - List all orders that have not been shipped yet (shipped_date is null).

        var unshippedOrders = context.Orders
            .Where(order => order.ShippedDate == null);

        foreach (var order in unshippedOrders)
        {
            Console.WriteLine($"Order ID: {order.OrderId}, Customer ID: {order.CustomerId}, Order Status: {order.OrderStatus}, Order Date: {order.OrderDate}, Required Date: {order.RequiredDate}, Shipped Date: {order.ShippedDate}, Store ID: {order.StoreId}, Staff ID: {order.StaffId}");
        }



        // 6 - Display each customer's full name and the number of orders they have placed.

        var customerOrderCounts = context.Customers
            .GroupJoin(
                context.Orders,
                customer => customer.CustomerId,
                order => order.CustomerId,
                (customer, customerOrders) => new
                {
                    FullName = customer.FirstName + " " + customer.LastName,
                    OrderCount = customerOrders.Count()
                });

        foreach (var customer in customerOrderCounts)
        {
            Console.WriteLine($"Customer: {customer.FullName}, Orders: {customer.OrderCount}");
        }



        // 7 - List all products that have never been ordered (not found in order_items).

        var productsNeverOrdered = context.Products
            .Where(product => !context.OrderItems.Any(orderItem => orderItem.ProductId == product.ProductId))
            .Select(product => new
            {
                product.ProductId,
                product.ProductName,
                product.BrandId,
                product.CategoryId,
                product.ModelYear,
                product.ListPrice
            });

        foreach (var product in productsNeverOrdered)
        {
            Console.WriteLine($"Product ID: {product.ProductId}, Product Name: {product.ProductName}");
        }



        // 8 - Display products that have a quantity of less than 5 in any store stock.

        var lowStockProducts = context.Products
            .SelectMany(product => product.Stocks
                .Where(stock => stock.Quantity < 5)
                .Select(stock => new
                {
                    product.ProductId,
                    product.ProductName,
                    stock.StoreId,
                    stock.Quantity
                }));

        foreach (var product in lowStockProducts)
        {
            Console.WriteLine($"Product ID: {product.ProductId}, Product Name: {product.ProductName}, Store ID: {product.StoreId}, Quantity: {product.Quantity}");
        }



        // 9 - Retrieve the first product from the products table.

        var firstProduct = context.Products
            .FirstOrDefault();

        if (firstProduct is not null)
        {
            Console.WriteLine($"First Product: {firstProduct.ProductName}, Product ID: {firstProduct.ProductId}, List Price: {firstProduct.ListPrice}");
        }



        // 10 - Retrieve all products from the products table with a certain model year.

        var productsByModelYear = context.Products
            .Where(product => product.ModelYear == 2018);

        foreach (var product in productsByModelYear)
        {
            Console.WriteLine($"2018 Product: {product.ProductName}, Product ID: {product.ProductId}");
        }


        // 11 - Display each product with the number of times it was ordered.

        var productOrderCounts = context.Products
            .Select(product => new
            {
                product.ProductId,
                product.ProductName,
                OrderCount = product.OrderItems
                    .Select(orderItem => orderItem.OrderId)
                    .Distinct()
                    .Count()
            });

        foreach (var product in productOrderCounts)
        {
            Console.WriteLine($"Product: {product.ProductName}, Orders: {product.OrderCount}");
        }


        // 12 - Count the number of products in a specific category.

        var productsInCategory = context.Products
            .Where(product => product.Category.CategoryName == "Children Bicycles")
            .Count();

        Console.WriteLine($"Category: Children Bicycles, Products: {productsInCategory}");


        // 13 - Calculate the average list price of products.


        var averageListPrice = context.Products
            .Select(product => (decimal?)product.ListPrice)
            .Average() ?? 0;

        Console.WriteLine($"Average List Price: {averageListPrice:F2}");


        // 14 - Retrieve a specific product from the products table by ID.

        var productById = context.Products
            .FirstOrDefault(product => product.ProductId == 1);

        if (productById is not null)
        {
            Console.WriteLine($"Product ID: {productById.ProductId}, Product Name: {productById.ProductName}, List Price: {productById.ListPrice}");
        }


        // 15 - List all products that were ordered with a quantity greater than 3 in any order.

        var productsWithLargeOrders = context.Products
            .Where(product => product.OrderItems.Any(orderItem => orderItem.Quantity > 3))
            .Select(product => new
            {
                product.ProductId,
                product.ProductName
            });

        foreach (var product in productsWithLargeOrders)
        {
            Console.WriteLine($"Product ID: {product.ProductId}, Product Name: {product.ProductName}");
        }


        // 16 - Display each staff member's name and how many orders they processed.

        var staffOrderCounts = context.Staffs
            .Select(staff => new
            {
                FullName = staff.FirstName + " " + staff.LastName,
                OrderCount = staff.Orders.Count()
            });

        foreach (var staff in staffOrderCounts)
        {
            Console.WriteLine($"Staff: {staff.FullName}, Orders: {staff.OrderCount}");
        }



        // 17 - List all active staff members along with their phone numbers.

        var activeStaff = context.Staffs
            .Where(staff => staff.Active == 1)
            .Select(staff => new
            {
                FullName = staff.FirstName + " " + staff.LastName,
                staff.Phone
            });

        foreach (var staff in activeStaff)
        {
            Console.WriteLine($"Staff: {staff.FullName}, Phone: {staff.Phone}");
        }



        // 18 - List all products with their brand name and category name.

        var productsWithBrandAndCategory = context.Products
            .Join(
                context.Brands,
                product => product.BrandId,
                brand => brand.BrandId,
                (product, brand) => new { product, brand })
            .Join(
                context.Categories,
                item => item.product.CategoryId,
                category => category.CategoryId,
                (item, category) => new
                {
                    item.product.ProductId,
                    item.product.ProductName,
                    BrandName = item.brand.BrandName,
                    CategoryName = category.CategoryName
                });

        foreach (var product in productsWithBrandAndCategory)
        {
            Console.WriteLine($"Product: {product.ProductName}, Brand: {product.BrandName}, Category: {product.CategoryName}");
        }



        // 19 - Retrieve orders that are completed.


        var completedOrders = context.Orders
            .Where(order => order.OrderStatus == 4);

        foreach (var order in completedOrders)
        {
            Console.WriteLine($"Completed Order ID: {order.OrderId}, Order Date: {order.OrderDate}, Store ID: {order.StoreId}");
        }



        // 20 - List each product with the total quantity sold.

        var productQuantitiesSold = context.OrderItems
            .GroupBy(orderItem => new
            {
                orderItem.ProductId,
                orderItem.Product.ProductName
            })
            .Select(group => new
            {
                group.Key.ProductId,
                group.Key.ProductName,
                TotalQuantitySold = group.Sum(orderItem => orderItem.Quantity)
            });

        foreach (var product in productQuantitiesSold)
        {
            Console.WriteLine($"Product ID: {product.ProductId}, Product Name: {product.ProductName}, Total Quantity Sold: {product.TotalQuantitySold}");
        }
    }
}