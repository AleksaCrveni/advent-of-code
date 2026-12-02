bool sample = true;
string path = "input.txt";
if (sample)
  path = "input_sample.txt";

string[] input = File.ReadAllLines(path);

Part1(input);
Part2(input);
// .......S.......
// ...............
// .......^.......
// ...............
// ......^.^......
// ...............
// .....^.^.^.....
// ...............
// ....^.^...^....
// ...............
// ...^.^...^.^...
// ...............
// ..^...^.....^..
// ...............
// .^.^.^.^.^...^.
// ...............

void Part1(string[] input)
{
  int counter = 0;
  int width = input[0].Length;
  int height = input.Length;
  int[] signals = new int[width];
  for (int y = 0; y < height; y++)
  {
    for (int x = 0; x < width; x++)
    {
      char c = input[y][x];
      if (c == 'S')
      {
        signals[x] = 1;
      } else if (c == '^')
      { 
        if (signals[x] == 1)
        {
          signals[x] = 0;
          signals[x - 1] = 1;
          signals[x + 1] = 1;
          counter++;
        }
      }
    }
  }
  Console.WriteLine($"Part 1 result is {counter}");
}

void Part2(string[] input)
{
  ulong counter = 0;
  int width = input[0].Length;
  int height = input.Length;
  uint[] signals = new uint[width];
  for (int y = 0; y < height; y++)
  {
    for (int x = 0; x < width; x++)
    {
      char c = input[y][x];
      if (c == 'S')
      {
        signals[x] = 1;
      }
      else if (c == '^')
      {
        if (signals[x] > 0)
        {
          signals[x - 1] += 1;
          signals[x + 1] += 1;
          signals[x] = 0;
        }
      }
    }
  }

  foreach (uint i in signals)
    counter += i;
  Console.WriteLine($"Part 2 result is {counter}");
}



