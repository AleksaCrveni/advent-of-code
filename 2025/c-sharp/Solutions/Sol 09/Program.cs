using System.Diagnostics;

bool sample = false;
string path = "input.txt";
if (sample)
  path = "input_sample.txt";

string[] input = File.ReadAllLines(path);

Part1(input);
Part2(input);


void Part1(string[] input)
{
  List<Point> points = input.Select(x => x.Split(',').Select(x => Convert.ToInt32(x)).ToArray()).Select(x => new Point(x)).ToList();
  long maxArea = -1;
  for (int i = 0; i < points.Count - 1; i++)
  {
    for (int j = i + 1; j < points.Count; j++)
    {
      long a = GetRectArea(points[i], points[j]);
      if (a > maxArea)
        maxArea = a;
    }
  }
  Console.WriteLine($"Part 1 result is {maxArea}");
}

long GetRectArea(Point a, Point b)
{
  return (long)(Math.Abs(a.x - b.x) + 1) * (long)(Math.Abs(a.y - b.y) + 1);

}
void Part2(string[] input)
{
  List<Point> points = input.Select(x => x.Split(',').Select(x => Convert.ToInt32(x)).ToArray()).Select(x => new Point(x)).ToList();
  // find outline
  List<Point> outlines = new();
  List<(Point a, Point b, long res)> trackingResults = new();
  long maxArea = -1;
  // fill outlines, memory inefficient 
  Point prev = points[points.Count - 1];
  Point curr = null;

  for (int i = 0; i < points.Count; i++)
  {
    for (int j = i + 1; j < points.Count; j++)
    {
      Point p0 = points[i];
      Point p1 = points[j];
      long a = GetRectArea(p0, p1);
      trackingResults.Add((p0, p1, a));
      if (!IsRectInside(points, p0, p1))
        continue;
      if (a > maxArea)
        maxArea = a;
    }
  }
  var s = trackingResults.Where(x => x.res == 4616586187).Select(x => x).ToList();
  Console.WriteLine($"Part 2 result is {maxArea}");
}


bool IsRectInside(List<Point> points, Point p0, Point p1)
{
  // compute other 2 points
  // p0 and p1 are opposite points
  // p2 and p3 and other 2 opposite points
  Point p2 = new(); // is on same x axis as p0
  Point p3 = new(); // is on same x asis as p1
  // upper
  // p0 is left
  p2.x = p0.x;
  p2.y = p1.y;
  p3.x = p1.x;
  p3.y = p0.y;

  // 3 scenarios
  // 1. Point is red tile
  // 2. Point is green tile between 2 connected red tiles
  // 3. Point is somewhere inside of big area
  Point prev = points[points.Count - 1];
  bool p2Ok = prev == p2;
  bool p3Ok = prev == p3;
  if (p2Ok && p3Ok)
    return true;
  for (int i = 0; i < points.Count; i++)
  {
    Point curr = points[i];
    // scenario 1
    if (!p2Ok)
      p2Ok = curr == p2;
    if (!p3Ok)
      p3Ok = curr == p3;

    // scenario 2
    if (!p2Ok && curr.y == p2.y && prev.y == p2.y)
      p2Ok = prev.InBetweenIncX(curr, p2);
    else if (!p2Ok && curr.x == p2.x && prev.x == p2.x)
      p2Ok = prev.InBetweenIncY(curr, p2);

    if (!p3Ok && curr.y == p3.y && prev.y == p3.y)
      p3Ok = prev.InBetweenIncX(curr, p3);
    else if (!p3Ok && curr.x == p3.x && prev.x == p3.x)
      p3Ok = prev.InBetweenIncY(curr, p3);
  
    if (p2Ok && p3Ok)
      return true;
    prev = points[i];
  }

  // scenario 3
  // 3.1 dot is on one of the axis of the points
  // 3.2 dot is somewhere in the area but not on axis of any point
  prev = points[points.Count - 1];
  
  for (int i = 0; i < points.Count; i++)
  {
    Point curr = points[i];
    if (!p2Ok)
    {
      if (curr.y == p2.y)
      {
        Debug.Assert(curr.x != p2.x);
        if (curr.x < p2.x)
          p2.xLeftAxis++;
        else
          p2.xRightAxis++;
      } else if (prev.InBetweenY(curr, p2))
      {
        if (curr.x < p2.x)
          p2.xLeft++;
        else
          p2.xRight++;
      }

      if (curr.x == p2.x)
      {
        if (curr.y < p2.y)
          p2.yTopAxis++;
        else
          p2.yBottomAxis++;
      }
      else if (prev.InBetweenX(curr, p2))
      {
        if (curr.y < p2.y)
          p2.yTop++;
        else
          p2.yBottom++;
      }
    }

    if (!p3Ok)
    {
      if (curr.y == p3.y)
      {
        Debug.Assert(curr.x != p3.x);
        if (curr.x < p3.x)
          p3.xLeftAxis++;
        else
          p3.xRightAxis++;
      }
      else if (prev.InBetweenY(curr, p3))
      {
        if (curr.x < p3.x)
          p3.xLeft++;
        else
          p3.xRight++;
      }

      if (curr.x == p3.x)
      {
        if (curr.y < p3.y)
          p3.yTopAxis++;
        else
          p3.yBottomAxis++;
      }
      else if (prev.InBetweenX(curr, p3))
      {
        if (curr.y < p3.y)
          p3.yTop++;
        else
          p3.yBottom++;
      }
    }
    prev = points[i];
  }

  // TODO: count 
  if (!p2Ok)
    p2Ok = (p2.xLeft + p2.xLeftAxis / 2) % 2 == 1 && (p2.xRight + p2.xRightAxis / 2) % 2 == 1 && (p2.yTop + p2.yTopAxis / 2) % 2 == 1 && (p2.yBottom + p2.yBottomAxis / 2) % 2 == 1;
  if (!p3Ok)
    p3Ok = (p3.xLeft + p3.xLeftAxis / 2) % 2 == 1 && (p3.xRight + p3.xRightAxis / 2) % 2 == 1 && (p3.yTop + p3.yTopAxis / 2) % 2 == 1 && (p3.yBottom + p3.yBottomAxis / 2) % 2 == 1;
  if (!p2Ok || !p3Ok)
    return false;
  return true;
}


(int l, int t, int r, int b) CountWindings(List<Point> points, Point p)
{
  return (0, 0, 0, 0);
}

record Point()
{
  // not very efficient but w/e, could have just used class
  public Point(int[] ints) : this()
  {
    x = ints[0];
    y = ints[1];
  }
  public int x;
  public int y;

  public int xLeft;
  public int xRight;
  public int yTop;
  public int yBottom;

  public int xLeftAxis;
  public int xRightAxis;
  public int yTopAxis;
  public int yBottomAxis;
  public bool InBetweenIncX(Point next, Point myPoint)
  {
    // goes left 
    if (next.x < x)
      return myPoint.x >= next.x && myPoint.x <= x;
    // goes right
    return myPoint.x >= x && myPoint.x <= next.x;
  }
  public bool InBetweenIncY(Point next, Point myPoint)
  {
    // goes up
    if (next.y < y)
      return myPoint.y >= next.y && myPoint.y <= y;
    // goes down
    return myPoint.y >= y && myPoint.y <= next.y;
  }

  public bool InBetweenX(Point next, Point myPoint)
  {
    // goes left 
    if (next.x < x)
      return myPoint.x > next.x && myPoint.x < x;
    // goes right
    return myPoint.x > x && myPoint.x < next.x;
  }
  public bool InBetweenY(Point next, Point myPoint)
  {
    // goes up
    if (next.y < y)
      return myPoint.y > next.y && myPoint.y < y;
    // goes down
    return myPoint.y > y && myPoint.y < next.y;
  }
}