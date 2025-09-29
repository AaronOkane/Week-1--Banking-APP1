/*
 * *Class name: Banking APP
 * Version 1
 * Author: Aaron O'kane
 */

// Function and methods should be verbs
// With C# pascal case should be used with fuction names
// Starting with a capital letter for each word
// Function names should not have underscores in thier names

using System.Xml.Serialization;

void BuildBankingApp()
{
    // Initialise variable
    // Note that an amount s not assigned to the varible
    int Choice;
    double depositAmount;
    double accountBalance = 1000.00;

    // Display the main menu screen 
    Console.WriteLine("Please cgoose an option");
    Console.WriteLine("=======================");
    Console.WriteLine("1- Deposit or withdraw funds");
    Console.WriteLine("2 - View current accoumt imformation)";
    Console.WriteLine("Please choose an option (1-2)");


    // Read useres choice menu choice
    // Convert the string to an integer 
    // using explicit typecasting

    Choice = Convert.ToInt32(Console.ReadLine());

    if (Choice == 1 || Choice == 2)
    {
        // valid menu choice
        if (Choice == 1)
        {
            // Deposit or withdraw funds
            Console.WriteLine("You have chcosen to deposit or withdraw funds");
            Console.WriteLine(" How much do you want to deposit?)";
            Console.WriteLine(" Enter amount including pence using a decimal point");

            depositAmount = Convert.ToDouble(Console.ReadLine());

            accountBalance += depositAmount;
            Console.WriteLine($"Your new account balance is {accountBalance}");
        }
        if (Choice == 2) 
        {
            Console.WriteLine("You have chosen to view current account information");
            Console.WriteLine($" Your current account balance is {accountBalance}");
        }
        else
        {
            // View current account information
            Console.WriteLine("You have chosen to view current account information");
        }
    }

    else
    {
        // Invalid menu choice
        Console.WriteLine("Invalid choice, plaease choose 1 or 2");
    }

}

BuildBankingApp();
{
   
}
