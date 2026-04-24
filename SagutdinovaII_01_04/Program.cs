using SagutdinovaII_01_04;

Mobile mobile = new Mobile("mts", 2, 3);
Mobile mobile2 = new Mobile("билайн", 7, 8);
Mobile mobile3 = new Mobile("мегафон", 3, 9);
mobile.Add(mobile);
mobile2.Add(mobile2);
mobile3.Add(mobile3);
Console.WriteLine("Весь список: ");
Mobile.ShowList();
Console.WriteLine($"Среднее значение = {Mobile.Average()}");
Console.WriteLine($"Q = {mobile.Q()}");
Mobile.RemoveAt(2);
Console.WriteLine("После удаления одного элемента:");
Mobile.ShowList();
Console.WriteLine($"Среднее значение = {Mobile.Average()}");
Console.WriteLine($"Q = {mobile.Q()}");

