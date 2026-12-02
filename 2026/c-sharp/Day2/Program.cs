using System.Security.Cryptography;

bool sample = false;
string filename = "input.txt";
if (sample)
  filename = "input_sample.txt";

byte[] input = File.ReadAllBytes(filename);



int pLen = 6; // pattern length (roygbv)



Part1(input);
Part2(input);


void Part1(byte[] input)
{
  ulong currPos = 0;
  foreach (byte b in input)
  {
    ulong patternOffset = GetPatternOffset(b);
    ulong currentOffsetInSubPattern = currPos % (uint)pLen;

    int positionsToMove = 0;
    if (patternOffset == currentOffsetInSubPattern)
    {
      positionsToMove = pLen;
    }
    else if (currentOffsetInSubPattern < patternOffset)
    {
      positionsToMove = (int)(patternOffset - currentOffsetInSubPattern);
    }
    else
    {
      positionsToMove = (int)(pLen - (int)(currentOffsetInSubPattern - patternOffset));
    }

    currPos += (uint)positionsToMove;
  }

  Console.WriteLine($"Part 1 result is: {currPos}");
}



void Part2(byte[] input)
{
  // alternative is to have stack array of 6 uints and just count/access via % index
  Dictionary<byte, int> count = new Dictionary<byte, int>();
  foreach (byte b in input)
  {
    if (count.ContainsKey(b))
      count[b]++;
    else
      count.Add(b, 1);
  }

  ulong currPos = 0;
  int uniqueInstructions = count.Keys.Count;
  for (int i = 0; i < uniqueInstructions; i++)
  {
    ulong currentOffsetInSubPattern = currPos % (uint)pLen;
    // Get next best key that fits us
    int largestDistance = -1;
    byte key = 0;
    foreach (KeyValuePair<byte, int> kvp in count)
    {
      ulong patternOffset = GetPatternOffset(kvp.Key);
      int positionsToMove = 0;
      if (patternOffset == currentOffsetInSubPattern)
      {
        positionsToMove = pLen;
      }
      else if (currentOffsetInSubPattern < patternOffset)
      {
        positionsToMove = (int)(patternOffset - currentOffsetInSubPattern);
      }
      else
      {
        positionsToMove = (int)(pLen - (int)(currentOffsetInSubPattern - patternOffset));
      }

      if (positionsToMove > largestDistance)
      {
        largestDistance = positionsToMove;
        key = kvp.Key;
      } 
    }

    int instructionCount = count[key];
    currPos += (uint)largestDistance; // move to next waypoint (it may not be pLen)
    instructionCount--;
    currPos += (uint)(instructionCount * pLen); // count rest of instruction that will be pLen
    count.Remove(key);
  }

  Console.WriteLine($"Part 2 result is: {currPos}");
}

ulong GetPatternOffset(byte b) => (char)b switch
{
  'r' => 0,
  'o' => 1,
  'y' => 2,
  'g' => 3,
  'b' => 4,
  'v' => 5,
  _ => throw new InvalidDataException("Invalid waypoint!")
};

