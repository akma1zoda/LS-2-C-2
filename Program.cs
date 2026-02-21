// using System;
// using System.Collections.Generic;
// using Domain.Models;
// using System.Linq;
// using System.Reflection.Emit;

// var orders = new List<Order>()
// {
//     new Order
//     {
//         Id = 1,
//         CustomerName = "Alijon",
//         TotalAmount = 1200m,
//         ItemsCount = 3,
//         IsDelivered = false,
//         CreatedAt = DateTime.Now.AddDays(-2)
//     },
//     new Order
//     {
//         Id = 2,
//         CustomerName = "Zarina",
//         TotalAmount = 4500m,
//         ItemsCount = 8,
//         IsDelivered = true,
//         CreatedAt = DateTime.Now.AddDays(-10)
//     },
//     new Order
//     {
//         Id = 3,
//         CustomerName = "Farrukh",
//         TotalAmount = 900m,
//         ItemsCount = 1,
//         IsDelivered = false,
//         CreatedAt = DateTime.Now.AddDays(-1)
//     }
// };

// System.Console.WriteLine(orders.Count);
// var deliveredOrders = orders.Where(o => o.IsDelivered == true).ToList();
// var pendingOrders = orders.Where(o => !o.IsDelivered).ToList();

// System.Console.WriteLine($"Delivered: {deliveredOrders.Count}");
// System.Console.WriteLine($"Pending: {pendingOrders.Count}");
// orders.ForEach(o =>
// {
//  if (o.ItemsCount > 5)
//  {
//  o.TotalAmount *= 1.1m;
//  }
// });
// System.Console.WriteLine(orders.First(o => o.Id == 2).TotalAmount);

// orders.RemoveAll(o => !o.IsDelivered && o.GetOrderAgeInDays() > 7);
// System.Console.WriteLine(orders.Count);

// var maxOrder = orders.OrderByDescending(o => o.TotalAmount).First();
// System.Console.WriteLine(maxOrder.CustomerName + " " + maxOrder.TotalAmount);

// int index = orders.FindIndex(o => o.Id == 3);
// if (index != -1)
// {
//  var newOrder = new Order { Id = 4, CustomerName = "Muhammad", TotalAmount = 1000m, ItemsCount = 1, IsDelivered = true, CreatedAt = DateTime.Now.AddDays(-1) };
//  orders[index] = newOrder;
// }

// System.Console.WriteLine(orders[index].Id);

// var totalRevenue = orders.Sum(o => o.TotalAmount);
// var averageAmount = orders.Average(o => o.TotalAmount);

// Console.WriteLine(totalRevenue);
// Console.WriteLine(averageAmount);

// var groups = orders.GroupBy(o => o.IsDelivered);
// foreach (var g in groups)
// {
//  System.Console.WriteLine($"{g.Key}: {g.Count()}");
// }

// var shortInfo = orders.Select(o => new { o.CustomerName, o.TotalAmount }).ToList();
// foreach (var x in shortInfo)
// {
//  System.Console.WriteLine($"{x.CustomerName} — {x.TotalAmount}");
// }

//Home Task
//Home Task
//Home Task
//Home Task

// // Task1;
// List<int> numbers = new(){1, 2, 3, 4, 5, 6, 7, 8, 9};

// System.Console.WriteLine(numbers[numbers.Count-1]);



// Task2;
// List<int> numbers1 = new() { 1, 2, 3, 4, 5, 6, 7, 8, 9};

// var numbers2 = numbers1.ToList();

// foreach (var i in numbers2)
// {
//     System.Console.WriteLine(i);
// }



// Task3;
// List<int> numbers = new(){5, 8, 9, 10, 20, 10, 30, 40, 50};

// numbers.Sort();
// numbers.Reverse();

// foreach (var item in numbers)
// {
//     System.Console.WriteLine(item);
// }


// Task4;
// List<int> ints = new(){1,2,3,4};

// if(ints.Count == 0)
// {
//     System.Console.WriteLine("List is empty");
// }

// foreach (var i in ints)
// {
//     System.Console.WriteLine(i);
// }



// Task5;
// var lists = new List<int> { 1, 2, 4, 6, 8, 9, 8 };

// var s = lists.GetRange(2, 4);

// foreach (var item in s)
// {
//     System.Console.WriteLine(item);
// }



// // Task6;
// var lists = new List<int> { 7, 3, 5, 6, 1, 8};

// lists.Sort();

// foreach (var item in lists)
// {
//     System.Console.WriteLine(item);
// }



// Task7;
// var lists = new List<int> { 8, 5, 6, 9, 1, 2, 3};

// lists.Clear();

// System.Console.WriteLine(lists.Count);


// Task8;
// var lists = new List<int> { 7, 2, 9, 1, 5, 8, 3, 6, 4 };
// System.Console.WriteLine(lists.Max());
// System.Console.WriteLine(lists.Min());



// Tas9;
// var lists = new List<int> { 7, 2, 9, 1, 5, 8, 3, 6, 4 };
// lists.RemoveAll(x => x < 7);
// foreach (var item in lists)
// {
//     System.Console.WriteLine(item);
// }



// Task10;
// var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7};
// var rd = new Random();
// for (int i = numbers.Count - 1; i > 0; i--)
// {
//     int j = rd.Next(i + 1);
//     (numbers[i], numbers[j]) = (numbers[j], numbers[i]);
// }
// Console.WriteLine(string.Join(", ", numbers));