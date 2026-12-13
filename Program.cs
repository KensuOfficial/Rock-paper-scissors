using System;

namespace handGame;

class handGame
{
   public static void Main(string[] args)
   {
      int playerScore = 0;
      int computerScore = 0;
      int tie = 0;
      int rounds = 0;
      Console.WriteLine("Welcome to Rock, Paper, and Scissors Game!");
      Console.WriteLine("Test your luck.");
      Dictionary<string, string> beats = new()
      {
         ["rock"] = "scissor",
         ["paper"] = "rock",
         ["scissor"] = "paper"
      };

      while (rounds < 5)
      {
         Console.Write("Choose rock, paper, or scissor: ");
         string player = Console.ReadLine()?.Trim().ToLower()??"";

         if (!beats.ContainsKey(player))
         {
            Console.WriteLine("Invalid choice! Please type rock, paper, or scissor.");
            continue;
         }

         string[] choices = {"rock", "paper", "scissor"};
         string computer = choices[Random.Shared.Next(choices.Length)];
         Console.WriteLine($"Computer chose: {computer}");

         if (player == computer)
         {
            Console.WriteLine("I'ts a tie.");
            tie +=1;
         }
         else if (beats[player] == computer)
         {
            Console.WriteLine("You win this round.");
            playerScore +=1;
         }
         else
         {
            Console.WriteLine("Computer win this round.");
            computerScore +=1;
         }
         rounds +=1;
      }
      if (rounds == 5)
      {
         Console.WriteLine($"Final Score: You = {playerScore} || Computer = {computerScore} || Tie = {tie}");
      }
      if (playerScore < computerScore)
      {
         Console.WriteLine("Game Over! Computer had the highest wins!");
      }
      else if (playerScore > computerScore)
      {
         Console.WriteLine("Congratulations! You had the highest wins!");
      }
      else
      {
         Console.WriteLine("It's a TIE!");
      }
   }
}