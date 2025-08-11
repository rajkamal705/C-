// EXAMPLE: 1

// void DisplayWhetherReport(double temp)
// {
//     if (temp < 20.0)
//     {
//         Console.WriteLine("cold");
//     }
//     else
//     {
//         Console.WriteLine("hot");
//     }
// }

// DisplayWhetherReport(15.0);
// DisplayWhetherReport(25.0);


// EXAMPLE 2:
// void DisplayMeasurement(double value)
// {
//     if (value < 0 || value > 100)
//     {
//         Console.WriteLine("value not acceptable");
//     }

//     Console.WriteLine($"The measurement value is {value}");
// }
// DisplayMeasurement(20);
// DisplayMeasurement(-1);
// DisplayMeasurement(202);

// EXAMPLE 3:
// DisplayCharacter('f');
// DisplayCharacter('R');
// DisplayCharacter('8');
// DisplayCharacter(',');

// void DisplayCharacter(char ch)
// {
//     if (char.IsUpper(ch))
//     {
//         Console.WriteLine($"An uppercase letter: {ch}");
//     }
//     else if (char.IsLower(ch))
//     {
//         Console.WriteLine($"An Lowercase letter: {ch}");
//     }
//     else if (char.IsDigit(ch))
//     {
//         Console.WriteLine($"Digit is: {ch}");
//     }
//     else
//     {
//         Console.WriteLine($"not alphanumeric character {ch}");
//     }
// }

// EXAMPLE 4: SWITCH CASE: 
// static void DisplayMeasurement(double measurement)
// {
//     switch (measurement)
//     {
//         case < 0.0:
//             Console.WriteLine($"measured value is {measurement}; too low.");
//             break;

//         case > 15.0:
//             Console.WriteLine($"measured value is {measurement}; too high");
//             break;

//         case double.NaN:
//             Console.WriteLine("Failed measurement");
//             break;

//         default:
//             Console.WriteLine($"Measured value is {measurement}");
//             break;
//     }
// }

// DisplayMeasurement(double.NaN);
// DisplayMeasurement(-5);
// DisplayMeasurement(30);
// DisplayMeasurement(5);


