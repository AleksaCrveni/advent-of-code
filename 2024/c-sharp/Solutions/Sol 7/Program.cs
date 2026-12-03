bool sample = true;
string filename = "input.txt";
if (sample)
  filename = "input_sample.txt";

string[] lines = File.ReadAllLines(filename);

Span<string> operators = ["*", "+"];
Part1(lines);
Part2();
void Part1(string[] lines)
{
  foreach (string line in lines)
  {
    string[] split = line.Split(' ');
    ulong res = Convert.ToUInt64(split[0].AsSpan().Slice(0, split[0].Length - 1).ToString()); 
    Span<ulong> numbers = split.AsSpan().Slice(1).ToArray().Select(UInt64.Parse).ToArray();

    int dimension = numbers.Length - 1;
    

  }

}
void Part2()
{

}

int Evaluator(Span<int> numbes, Span<string> operators)
{
  return 0;
}

