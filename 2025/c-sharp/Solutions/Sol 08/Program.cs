using System.Diagnostics;
using System.Numerics;

bool sample = false;
string path = "input.txt";
if (sample)
  path = "input_sample.txt";

string[] input = File.ReadAllLines(path);

Part1(input);
Part2(input);


void Part1(string[] input)
{
  List<Vector3> allBoxes = new();
  foreach (string l in input)
    allBoxes.Add(new Vector3(l.Split(',').Select(float.Parse).ToArray().AsSpan()));
  // dist is just sqrt(pow((v1.x - v2.x), 2) + pow((v1.y - q1.y) 2) + pow((v1.z - q1.z), 2)), but will uuse v3 built in since its prob more optimized
  List<List<Vector3>> circuits = new List<List<Vector3>>();

  int connected = 0;
  int ind = 0;
  do
  {
    float min = float.MaxValue;
    int v1Index = -1;
    int v2Index = -1;
    for (int i = 0; i < allBoxes.Count; i++)
    {

      for (int j = 0; j < allBoxes.Count; j++)
      {
        if (j == i)
          continue;
        if (IsPartOfCircuit(circuits, allBoxes[j]) >= 0)
          continue;
        Vector3 v1 = allBoxes[i];
        Vector3 v2 = allBoxes[j];
        float dist = Vector3.Distance(v1, v2);
        if (dist < min)
        {
          min = dist;
          v1Index = i;
          v2Index = j;
        }
      } 
    }
    //-1
    if (v1Index == v2Index)
      break;
    Debug.Assert(v1Index != v2Index);
    int v1Exist = IsPartOfCircuit(circuits, allBoxes[v1Index]);
    int v2Exist = IsPartOfCircuit(circuits, allBoxes[v2Index]);

    // both are alreayd parts of ciruits
    if (v1Exist >= 0 && v2Exist >= 0)
      break;

    // join second to first
    if (v1Exist >= 0)
      circuits[v1Exist].Add(allBoxes[v2Index]);
    else if (v2Exist >= 0)// join first to second
      circuits[v2Exist].Add(allBoxes[v1Index]);
    else
    {
      List<Vector3> vs = new();
      vs.Add(allBoxes[v1Index]);
      vs.Add(allBoxes[v2Index]);
      circuits.Add(vs);
    }
    ind++;
  } while (true);


  Console.WriteLine();
}

// returns -1 if not part of cirtuit or index of cirtuion so we know to which one we can append to!
int IsPartOfCircuit(List<List<Vector3>> circuits, Vector3 v)
{
  for (int i =0; i < circuits.Count; i++)
    foreach (Vector3 v3 in circuits[i])
      if (v3.Equals(v))
        return i;
  return -1;
}
void Part2(string[] input)
{
  
}