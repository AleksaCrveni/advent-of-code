
using System.Globalization;

bool sample = false;
string path = "input.txt";
if (sample)
  path = "input_sample.txt";

string[] input = File.ReadAllLines(path);

Part1(input);
Part2(input);


void Part1(string[] input)
{
  string[] operators = input[input.Length - 1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
  List<List<int>> data = new();
  for (int i = 0; i < input.Length - 1; i++)
  {
    List<int> row = input[i].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
    data.Add(row);
  }
  long sum = 0;
  string op;
  long start = 0;
  for (int i =0; i < operators.Length; i++)
  {
    op = operators[i];
    start = op == "*" ? 1 : 0;
    for (int j = 0; j < data.Count; j++)
    {
      int val = data[j][i];
      start = op switch
      {
        "*" => start * val,
        "+" => start + val
      };
    }
    sum += start;
  }

  Console.WriteLine($"Part 1 result is {sum}");
}

void Part2(string[] input)
{
  char[][] matrix = input.Select(x => x.ToCharArray()).ToArray();
  int h = matrix.Length;
  int w = matrix[0].Length;
  char op = matrix[h - 1][0];
  int len = 1;
  long sum = 0;
  for (int i = 1; i < w; i++)
  {
    char c = matrix[h - 1][i];
    if (c == ' ')
      len++;
    else
    {
      long num = CalculateColumnsBatch(matrix, i, len, op);
      sum += num;
      op = c;
      len = 1;
    }
  }

  sum += CalculateColumnsBatch(matrix, w + 1, len + 1, op);

  Console.WriteLine($"Part 2 result is {sum}");
}

long CalculateColumnsBatch(char[][] matrix, int endIndex, int len, char op)
{
  long sum = op == '*' ? 1 : 0;
  for (int x = endIndex - 2; x >= endIndex - len; x--)
  {
    int cNum = 0;
    int pow = 1;
    for (int y = matrix.Length - 2; y >= 0; y--)
    {
      char c = matrix[y][x];
      if (c == ' ')
        continue;

      cNum = cNum + pow * CharUnicodeInfo.GetDigitValue(c);
      pow *= 10;
    }

    sum = op switch
    {
      '*' => sum * cNum,
      '+' => sum + cNum
    };
  }
  return sum;
}