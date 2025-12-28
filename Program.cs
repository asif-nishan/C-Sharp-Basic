using System.Data.Common;
using System.Reflection.Metadata;
using System.Security.Cryptography;

class Test
{
    public static void Main(string[] args)
    {
    //     string productName="Apple Iphone 14";
    //     double price=20;
    //     string category="Smart";
    //     bool available=true;
    //   int soldQty=10;
        
    //     System.Console.WriteLine("Mobile Name:"+productName);
    //     System.Console.WriteLine("Price:"+price);
    //     System.Console.WriteLine("Category:"+category);
    //     System.Console.WriteLine("Available:"+available);
    //     System.Console.WriteLine("Sold Qty:"+soldQty);
    // 
    // System.Console.WriteLine("Enter Your user Name:");
    // string userName=Console.ReadLine();
    // System.Console.WriteLine("Enter Your user Name:"+userName);

    //  System.Console.WriteLine("Enter Your Age:");
    // int age =Convert.ToInt32(Console.ReadLine());
    // System.Console.WriteLine("Enter Your Age:"+age);
    // 

 // AND অপারেটর (&&)


// int age=20;
// bool hasVoterId=true;
// if(age<=18 && hasVoterId)
//         {
//             Console.WriteLine("You are Eligible to vote");
//         }
//         else
//         {
//             Console.WriteLine("You are not Eligible for vote");
//         }

// OR অপারেটর (||)
            // bool isStudent = false;
            // bool hasLibraryCard = true;

            // if (isStudent || hasLibraryCard)
            // {
            //     Console.WriteLine("You have access to the library.");
            // }
            // else
            // {
            //     Console.WriteLine("You do not have access to the library.");
            // }

// NOT অপারেটর (!)
            // bool isMarried = false;

            // if (!isMarried)
            // {
            //     Console.WriteLine("You are not married.");
            // }
            // else
            // {
            //     Console.WriteLine("You are married.");
            // }


//টার্নারি অপারেটর

// int age=30;
// string result=(age<=18)?"Eligible to vote":"Not Eligible to Vote";
// Console.WriteLine(result);

// int number=-9;
// string result1=(number>0)?"Positive":(number<0)?"Negative":"Zero";
// Console.WriteLine(result1);



//Switch_Statement
// int day = 3;
// switch (day)
// {
//     case 1:
//         Console.WriteLine("Monday");
//         break;
//     case 2:
//         Console.WriteLine("Tuesday");
//         break;
//     case 3:
//         Console.WriteLine("Wednesday");
//         break;
//     default:
//         Console.WriteLine("Invalid day");
//         break;
// }
//For Loop
// for(int i=0;i<5;i++)
//         {
//             Console.WriteLine("Iterartion:"+i);
//         }
        //While Loop
//         int i = 0;
// while (i < 5)
// {
//     Console.WriteLine("While Loop Iteration: " + i);
//     i++;
// }
//break statement
// for (int i = 0; i < 10; i++)
// {
//     if (i == 5)
//     {
//         break;
//     }
//     Console.WriteLine("Break Example: " + i);
// }

//continue statement
for (int i = 0; i < 10; i++)
{
    if (i % 2 == 0)
    {
        continue;
    }
    Console.WriteLine("Continue Example: " + i);
}



    }
}