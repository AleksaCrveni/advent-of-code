bool sample = false;
string filename = "input.txt";
if (sample)
  filename = "input_sample.txt";

string[] input = File.ReadAllLines(filename);
int width = input[0].Length;
int height = input.Length;
byte[] arr = new byte[width * height];
int pos = 0;
foreach (string line in input)
{
  foreach (char c in line)
  {
    arr[pos++] = (byte)c;
  }
}  



Part1(arr, width, height);
Part2(arr, width, height);

void Part1(byte[] grid, int width, int height) 
{
  int squareCount = 0;
  for (int y = 0; y < height; y++)
  {
    for (int x = 0; x < width; x++)
    {
      int curr = grid[y * width + x];
      if (curr == '#')
      {
        for (int z = x + 1; z < width; z++)
        {
          int inRow = grid[y * width + z];
          if (inRow == '#') 
          {
            // we now know that we have 2 vertices in one line 
            // now we have to calcualte edge length and check if 2 bottom vertices exist by peeking in the grid
            int edgeLen = z - x;

            // check if bottom right exists
            int nextPos = (y + edgeLen) * width + z;
            if (nextPos >= grid.Length)
              continue; // this should be prob break to ease compute
            int bottomRight = grid[nextPos];
            if (bottomRight != '#')
              continue;

            nextPos = (y + edgeLen) * width + x;
            if (nextPos >= grid.Length)
              continue;
            int bottomLeft = grid[nextPos];
            if (bottomLeft != '#')
              continue;

            squareCount++;
          }
        }
      }
    }
  }

  Console.WriteLine($"Part1 result is: {squareCount}");
}

void Part2(byte[] grid, int width, int height)
{
  int squareCount = 0;
  for (int y = 0; y < height; y++)
  {
    for (int x = 0; x < width; x++)
    {
      int curr = grid[y * width + x];
      if (curr == '#')
      {
        // do normal aligned check check 
        for (int z = x + 1; z < width; z++) 
        {
          int inRow = grid[y * width + z];
          if (inRow == '#')
          {
            // we now know that we have 2 vertices in one line 
            // now we have to calcualte edge length and check if 2 bottom vertices exist by peeking in the grid
            int edgeLen = z - x;

            // check if bottom right exists
            int bottomRightPos = (y + edgeLen) * width + z;
            // lmao this check isn't really right, it only works here becasue squares are aligned and bottom left or bottom right 
            // won't ever be left or right of top vertices ever. But this doesn't work for non aligned squares
            if (bottomRightPos >= grid.Length) 
              continue; // this should be prob break to ease compute
            int bottomRight = grid[bottomRightPos];
            if (bottomRight != '#')
              continue;

            int bottomLeftPos = (y + edgeLen) * width + x;
            if (bottomLeftPos >= grid.Length)
              continue;
            int bottomLeft = grid[bottomLeftPos];
            if (bottomLeft != '#')
              continue;

            squareCount++;
          }
        }

        // do non aligned check 
        for (int o = y + 1; o < height; o++)
        {
          for (int z = x + 1; z < width; z++)
          {
            int rightVertex = grid[o * width + z];
            if (rightVertex == '#')
            {
              // check if 'bottom' right and 'bottom' left
              int xDistance = z - x;
              int yDistance = o - y;

              int row = (o + xDistance);
              int column = (z - yDistance);
              if (row >= height || column < 0)
                continue;
              int bottomRightVertex =  row * width + column;
              
              if (grid[bottomRightVertex] != '#')
                continue;

              row = (y + xDistance);
              column = (x - yDistance);
              if (row >= height || column < 0)
                continue;
              int bottomLeftVertex = row * width + column;
              if (grid[bottomLeftVertex] != '#')
                continue;

              squareCount++;
            }
          }
        }

      }
    }
  }

  Console.WriteLine($"Part2 result is : {squareCount}");
}
