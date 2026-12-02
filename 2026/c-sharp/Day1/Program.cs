bool sample = false;
string filename = "input.txt";
if (sample)
  filename = "input_sample.txt";

string[] lines = File.ReadAllLines(filename);


Part1(lines);
Part2(lines);

void Part1(string[] lines)
{
  // other solution would be just to sort this ids array and iterate over it and print first 3 different results
  int[] ids = lines.Select(x => int.Parse(x)).ToArray<int>();
  Dictionary<int, int> dict = new Dictionary<int, int>();
  foreach (var id in ids)
    if (dict.ContainsKey(id))
      dict[id]++;
    else
      dict.Add(id, 1);
  var res = from entry in dict orderby entry.Value descending select entry.Key;

  Console.WriteLine($"Part 1 result is: {res.ElementAt(0) * res.ElementAt(1) * res.ElementAt(2)}");
}

void Part2(string[] lines)
{
  // other solution would be just to sort this ids array and iterate over it and print first 3 different results
  int[] ids = lines.Select(x => int.Parse(x)).ToArray<int>();
  Dictionary<int, int> dict = new Dictionary<int, int>();
  foreach (var id in ids)
    if (dict.ContainsKey(id))
      dict[id]++;
    else
      dict.Add(id, 1);
  var res = from entry in dict orderby entry.Value ascending select entry.Key;

  Console.WriteLine($"Part 2 result is: {res.ElementAt(0) * res.ElementAt(1) * res.ElementAt(2)}");
}