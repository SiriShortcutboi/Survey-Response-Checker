using System;

public class Program
{
    
    /*   Simulate 5 survey responses using a string[]. Some responses may be null.

Loop through and:

Count how many responded

Replace nulls with "No response"

Print the cleaned list and the response count. */	
	static string[] surveyBank = {"Bluey", "Bingo", "airport", "null", "null"};
    static string[] newBank = {"fake", "bank", "new"};

	static string responseAmount = "yeet";
	
	public static void Main() //I think this was built wrong for the intended assignment, 
    //theres no previous git commits, dang it 
    {
		responseAmount = surveyBank.Length.ToString();
		//   secretWord = surveyBank[rand.Next(wordBank.Length)];
		Console.WriteLine("We have collected " + responseAmount + " responses.");
        for (int i = 0; i < surveyBank.Length; i++)
        {
            if (surveyBank[i] == "null")
            {
                surveyBank[i] = "No response";
            }

          /*  if (surveyBank[i] == "airport")
            {
              // Console.WriteLine(newBank[0]);
               // Console.WriteLine(newBank[1]);
              //  Console.WriteLine(newBank[2]);
                break;
            }
            Console.WriteLine(surveyBank[i]); */
            if (surveyBank[i] == "No response")
            {
                
            }
            else
            {
                newBank[i] = surveyBank[i];
            }
        } 
        


        Console.WriteLine(newBank[0]);
        Console.WriteLine(newBank[1]);
        Console.WriteLine(newBank[2]);

        Console.WriteLine("Null responses have been accounted for");

        Console.WriteLine(newBank.Length.ToString() + " Valid responses have been kept");
    } 

}