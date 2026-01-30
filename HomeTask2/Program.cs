//#1
//void message(string p, string m)
//{
//    Console.WriteLine(p + m);
//}
//message("ERROR:", "Text1");
//message("WARNING:", "Text2");
//message("INFO:", "Text3");

//#2 
//class DataDatabaseService
//{
//    public static string DB = "Server=myServer;Database=myDb;User Id=myUser;Password=myPass;";
//}
//public class DatabaseConnect
//{
//    public void Connect()
//    {
//        string Connect = DataDatabaseService.DB;
//    }
//}
//class LoggingService
//{
//    public void Log(string message)
//    {
//        string Log = DataDatabaseService.DB;
//    }
//}

//#3
//void ProcessNumbers(int[] numbers)
//{
//    if (numbers != null && numbers.Length > 0) 
//    {
//        foreach (var number in numbers)
//        {
//        if (number > 0) { Console.WriteLine(number); }
//        }
//    }
//}

//#4
//void PrintPositiveNumbers(int[] numbers)
//{
//    if(numbers != null)
//    {
//        foreach (var c in numbers)
//        {
//            if (c > 0) Console.WriteLine(c);
//        }
//    }
//}

//#5 
//int Divide(int a, int b)
//{
//    if (a == 0 && b == 0) return 0;
//    return a / b;
//}

//#6
//public class User
//{
//    public string Name { get; set; }

//    public string Email { get; set; }

//    public string Address { get; set; }
//}
//public class SavetoDateBase
//{
//    public void SaveToDatabase(User UserBD) { }
//}
//public class SendEmai
//{
//    public void SendEmail(User UserEmail) { }
//}

//#7 
//public class FileReader
//{
//    public string ReadFile(string f)
//    {
//        return File.ReadAllText(f);
//    }
//}

//#8 
//class PDF
//{
//    public void PDFLogic() { }
//}
//class Excel
//{
//    public void ExcelLogic() { }
//}