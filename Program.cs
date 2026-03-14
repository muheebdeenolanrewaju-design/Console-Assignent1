// See https://aka.ms/new-console-template for more information



// ASSIGNMENT 

// Task 1 — Arithmetic Operators
 
 /*int a = 60;
 int b = 25;
 int addedResult = a + b;
 int subtractionResults = a - b;
 int multiplicationResult = a * b;
 double divisionResults = (double)a / b;
 int remainderResults = a % b;*/

//Console.WriteLine($"a plus b = {addedResult}"); // string interpolation
// Console.WriteLine($"a minus b  = {subtractionResults}"); // string interpolation
// Console.WriteLine($"a multiplied by b  = {multiplicationResult}"); // string interpolation
// Console.WriteLine($"a divided by b  = {divisionResults}");
// Console.WriteLine($"Remainder values = {remainderResults}");



 // Task 2 — Integer vs Double Division
 /*int a = 10;
 int b = 4;*/
// int divisionResults = a / b;
// double divisionResults2 = (double) a / b;

// Console.WriteLine($"a divided by b  = {divisionResults}");
// Console.WriteLine($"a divided by b  = {divisionResults2}");





// Task 3 — Large Numbers

 /*long population = 250000000000;
 int increase = 300000;
long newpopulation = population + increase;
Console.WriteLine($"new population = {newpopulation}");*/




// Task 4 — Shop Calculator

/*decimal price = 1500.75m;
int quantity = 3;
decimal TotalPrice =  price * quantity;
Console.WriteLine($"Total Price = {TotalPrice}");*/




// Task 5 — Bonus Challenge
/*int number1 = 30;
int number2 = 50;
int number3 = 10;
int average = (number1 + number2 + number3)/3;
// or
// int average = (number1, number2, number3).AVERAGE; // DID NOT WORK

Console.WriteLine($"average: {average}");*/



// challenge 1

using System.ComponentModel.Design;

 /*bool paidFees = true;
 bool hasIDCard = true;
 bool hasDoneMatric = false; 
 bool isCitizen = false;
 
 if ((paidFees && hasIDCard) || hasDoneMatric || isCitizen) // student would be cleared since the input in the bracket with AND logis is true, Authomaticaly everything becomes true
 {
  Console.WriteLine("student cleared");
 }
 else
 {
  Console.WriteLine("student not cleared");
 }*/
 
 
 // Challenge 2 – Access to School Portal 
 
 
 /*bool paidFees = false, hasIDCard = true, hasDoneRegistration = true, isCitizen = false; //trying a faster method to see if its going to work out
 
 if ((hasDoneRegistration && paidFees) || (isCitizen && hasIDCard)) // since the left side is false and the right side is also false, the rsult will also be false since it need at least one true to be true. the access would be denied
 {
  Console.WriteLine("Access granted");
 }
 else
 {
  Console.WriteLine("Access denied");
 }*/
 
 

 // challenge 3 – Grading System 

 /*int score = 45;
 int score = 55;
 int score = 65;
 int score = 85;*/

 /*if (score >= 80)
 {
  Console.WriteLine($"score: {score}, grade: A");
 }
 else if (score >= 60)
 {
  Console.WriteLine($"score: {score}, grade: B");
 }
 else if (score >= 50)
 {
  Console.WriteLine($"score: {score}, grade: C");
 }
 else
 {
  Console.WriteLine($"score: {score}, grade: F");
 }*/




 // Alternate method 2
 /*int []  givenscores = {45, 55, 65, 85}; // to declare all the grades at once

 foreach (int score in givenscores)
 {

  if (score >= 80)
  {
   Console.WriteLine($"score: {score}, grade: A");
  }
  else if (score >= 60)
  {
   Console.WriteLine($"score: {score}, grade: B");
  }
  else if (score >= 50)
  {
   Console.WriteLine($"score: {score}, grade: C");
  }
  else
  {
   Console.WriteLine($"score: {score}, grade: F");
  }

 }*/



// Alternate method 3 (just one single output command for all)
 /*int[] scores = { 45, 55, 65, 85 };

 foreach (int score in scores)
 {
  string grade;

  if (score >= 80)
  {
   grade = "A";
  }
  else if (score >= 60)
  {
   grade = "B";
  }
  else if (score >= 50)
  {
   grade = "C";
  }
  else
  {
   grade = "Fail";
  }

  Console.WriteLine($"Score: {score} | Grade: {grade}"); // just one single output command for all
 }*/
 
 
 
 // Challenge 4 – Library Borrowing Rules 
 
 /*bool paidFees = true, hasIDCard = true, isStaff = false, bookReserved = false;
 
if (paidFees && hasIDCard || isStaff && !bookReserved ) // the paidfee and hasIDcard are both true which automatically mean the entire logic is true
{
    Console.WriteLine("student can borrow");
}
else
{
 Console.WriteLine("student cannot borrow");
}*/




 // Challenge 5 – Complex 5-Variable Logic 

 /*bool paidFees = true, hasIDCard = true, hasDoneMatric = false, hasDoneRegistration = false, isCitizen = false;

 if (paidFees && hasIDCard && (hasDoneMatric || hasDoneRegistration) || isCitizen && hasIDCard) // Prioritizing the operation in the bracket which gives a false result 
// and then combining all the AND statement on the left hand side (paidFees && hasIDCard && the False result we had from the bracket operation)  gives a false
//  combing the AND Statemnt on the left hand side (isCitizen && hasIDCard) gives false
 // now combining the two sides with an OR operaton (false OR false) gives a false
 // WHICH MEAN THE RESULT OF THIS OPERATION IS "STUDENT IS NOT FULLY VERIFIES FOR ALL SCHOOL PROCESSESS"
 
 {
  Console.WriteLine("student is fully verified for all school processes:");
 }
 else
 {
  Console.WriteLine("student is not fully verified for all school processes:");
  }*/


 /*int i = 1;

 do
 {
  Console.WriteLine(i) ;
  i++;
 } while (i <=5);*/
 


 for (int i = 125; i<= 176; i++)
 {
    Console.WriteLine(i); 
 }
 */
 