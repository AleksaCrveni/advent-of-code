using System.Text;

bool sample = false;
string filename = "input.txt";
if (sample)
  filename = "input_sample.txt";

string[] lines = File.ReadAllLines(filename);
var arr = lines.SelectMany(x => Encoding.ASCII.GetBytes(x)).ToArray();

int width = lines[0].Length;
int height = lines.Length;

Part1(arr, width, height);
Part2(arr, width, height);

void Part1(byte[] grid, int width, int height)
{
  
  HashSet<int> antinodes = new HashSet<int>();
  Dictionary<char, List<Point>> map = new Dictionary<char, List<Point>>();
  for (int y = 0; y < height; y++)
  {
    for (int x = 0; x < width; x++)
    {
      char c = (char)grid[y * width + x];
      if (c == '.')
        continue;
      if (map.ContainsKey(c))
      {
        Point p = new Point(x, y);
        map[c].Add(p);
      }
      else
      {
        List<Point> points = new List<Point>();
        Point p = new Point(x, y);
        points.Add(p);
        map.Add(c, points);
      }
    }      
  }

  foreach (KeyValuePair<char, List<Point>> kvp in map)
  {
    foreach (Point p1 in kvp.Value)
    {
      foreach (Point p2 in kvp.Value)
      {
        if (p1 == p2)
          continue;

        int dx = p1.x - p2.x;
        int dy = p1.y - p2.y;
        int absDx = Math.Abs(dx);
        int absDy = Math.Abs(dy);
        Point top = GetTopPoint(p1, p2);
        Point bottom = GetBottomPoint(p1, p2);
        Point left = GetLeftPoint(p1, p2);
        Point right = GetRightPoint(p1, p2);

        // figure out direction of the line
        if (dx == 0) // both points are in same column
        {
          int y0 = top.y - absDy;
          int y1 = bottom.y + absDy;
          if (y0 >= 0 && y1 < height)
          {
            antinodes.Add(y0 * width + p1.x); // top antindoe
            antinodes.Add(y1 * width + p1.x); // bottom antinode
          }
        }
        else if (dy == 0) // both points are in same row
        {
          int x0 = left.x - absDx;
          int x1 = right.x + absDx;
          if (x0 >= 0 && x1 < width)
          {
            antinodes.Add(p1.y * width + x0); // left
            antinodes.Add(p1.y * width + x1); // right
          }
        }
        else if (dx < 0) // means that p1 is leftmost
        {
          if (dy < 0) // means that p1 is on top
          {
            int x0 = p1.x - absDx;
            int y0 = p1.y - absDy;
            int x1 = p2.x + absDx;
            int y1 = p2.y + absDy;
            if (x0 >= 0 && y0 >= 0)
            {
              antinodes.Add(y0 * width + x0);
            }

            if (x1 < width && y1 < height)
            {
              antinodes.Add(y1 * width + x1);
            }
          }
          else // means that p1 is on bottom left
          {
            // so top rightmost point is p2 and direction is swapped
            int x0 = p2.x + absDx;
            int y0 = p2.y - absDy;
            int x1 = p1.x - absDx;
            int y1 = p1.y + absDy;
            if (x0< width && y0 >= 0)
            {
              antinodes.Add(y0 * width + x0);
            }
            if (x1 >= 0 && y1 < height)
            {
              antinodes.Add(y1 * width + x1);
            }
          }
        }
        else if (dx > 0) // means that p1 is rightmost
        {
          if (dy < 0) // means that p1 is topright
          {
            int x0 = p1.x + absDx;
            int y0 = p1.y - absDy;
            int x1 = p2.x - absDx;
            int y1 = p2.y + absDy;
            if (x0 < width && y0 >= 0)
            {
              antinodes.Add(y0 * width + x0);
            }
            if (x1 >= 0 && y1 < height)
            {
              antinodes.Add(y1 * width + x1);
            }
          }
          else // means that p2 is top leftmost
          {
            int x0 = p2.x - absDx;
            int y0 = p2.y - absDy;
            int x1 = p1.x + absDx;
            int y1 = p1.y + absDy;
            if (x0 >= 0 && y0 >= 0)
            {
              antinodes.Add(y0 * width + x0);
            }
            if (x1 < width && y1 < height)
            {
              antinodes.Add(y1 * width + x1);
            }
          }
        }
      }
    }
  }
  Console.WriteLine($"Part 1 solution is: {antinodes.Count}");
}
void Part2(byte[] grid, int width, int height)
{
  HashSet<int> antinodes = new HashSet<int>();
  Dictionary<char, List<Point>> map = new Dictionary<char, List<Point>>();
  for (int y = 0; y < height; y++)
  {
    for (int x = 0; x < width; x++)
    {
      char c = (char)grid[y * width + x];
      if (c == '.')
        continue;
      if (map.ContainsKey(c))
      {
        Point p = new Point(x, y);
        map[c].Add(p);
      }
      else
      {
        List<Point> points = new List<Point>();
        Point p = new Point(x, y);
        points.Add(p);
        map.Add(c, points);
      }
    }
  }

  foreach (KeyValuePair<char, List<Point>> kvp in map)
  {
    foreach (Point p1 in kvp.Value)
    {
      foreach (Point p2 in kvp.Value)
      {
        if (p1 == p2)
          continue;

        int dx = p1.x - p2.x;
        int dy = p1.y - p2.y;
        int absDx = Math.Abs(dx);
        int absDy = Math.Abs(dy);
        Point top = GetTopPoint(p1, p2);
        Point bottom = GetBottomPoint(p1, p2);
        Point left = GetLeftPoint(p1, p2);
        Point right = GetRightPoint(p1, p2);

        // add antenas themselves since they are in line and there is no more len rule 
        // anthenas can become antindoes as well
        antinodes.Add(p1.y * width + p1.x);
        antinodes.Add(p2.y * width + p2.x);

        // figure out direction of the line
        if (dx == 0) // both points are in same column
        {
          int y0 = top.y - absDy;
          int y1 = bottom.y + absDy;
          
          while (y0 >= 0 && y1 < height)
          {
            antinodes.Add(y0 * width + p1.x); // top antindoe
            antinodes.Add(y1 * width + p1.x); // bottom antinode
            y0 -= absDy;
            y1 += absDy;
          }
        }
        else if (dy == 0) // both points are in same row
        {
          int x0 = left.x - absDx;
          int x1 = right.x + absDx;
          while (x0 >= 0 && x1 < width)
          {
            antinodes.Add(p1.y * width + x0); // left
            antinodes.Add(p1.y * width + x1); // right
            x0 -= absDx;
            x1 += absDx;
          }

        }
        else if (dx < 0) // means that p1 is leftmost
        {
          if (dy < 0) // means that p1 is on top
          {
            int x0 = p1.x - absDx;
            int y0 = p1.y - absDy;
            int x1 = p2.x + absDx;
            int y1 = p2.y + absDy;
            while (x0 >= 0 && y0 >= 0)
            {
              antinodes.Add(y0 * width + x0);
              x0 -= absDx;
              y0 -= absDy;
            }

            while (x1 < width && y1 < height)
            {
              antinodes.Add(y1 * width + x1);
              x1 += absDx;
              y1 += absDy;
            }
          }
          else // means that p1 is on bottom left
          {
            // so top rightmost point is p2 and direction is swapped
            int x0 = p2.x + absDx;
            int y0 = p2.y - absDy;
            int x1 = p1.x - absDx;
            int y1 = p1.y + absDy;
            while (x0 < width && y0 >= 0)
            {
              antinodes.Add(y0 * width + x0);
              x0 += absDx;
              y0 -= absDy;
            }
            while (x1 >= 0 && y1 < height)
            {
              antinodes.Add(y1 * width + x1);
              x1 -= absDx;
              y1 += absDy;
            }
          }
        }
        else if (dx > 0) // means that p1 is rightmost
        {
          if (dy < 0) // means that p1 is topright
          {
            int x0 = p1.x + absDx;
            int y0 = p1.y - absDy;
            int x1 = p2.x - absDx;
            int y1 = p2.y + absDy;
            while (x0 < width && y0 >= 0)
            {
              antinodes.Add(y0 * width + x0);
              x0 += absDx;
              y0 -= absDy;
            }
            while (x1 >= 0 && y1 < height)
            {
              antinodes.Add(y1 * width + x1);
              x1 -= absDx;
              y1 += absDy;
            }
          }
          else // means that p2 is top leftmost
          {
            int x0 = p2.x - absDx;
            int y0 = p2.y - absDy;
            int x1 = p1.x + absDx;
            int y1 = p1.y + absDy;
            while (x0 >= 0 && y0 >= 0)
            {
              antinodes.Add(y0 * width + x0);
              x0 -= absDx;
              y0 -= absDy;
            }
            while (x1 < width && y1 < height)
            {
              antinodes.Add(y1 * width + x1);
              x1 += absDx;
              y1 += absDy;
            }
          }
        }
      }
    }
  }
  Console.WriteLine($"Part 2 solution is: {antinodes.Count}");
}

Point GetTopPoint(Point p1, Point p2) => (p1.y <= p2.y) ? p1 : p2;
Point GetBottomPoint(Point p1, Point p2) => (p1.y >= p2.y) ? p1 : p2;
Point GetLeftPoint(Point p1, Point p2) => (p1.x <= p2.x) ? p1 : p2;
Point GetRightPoint(Point p1, Point p2) => (p1.x >= p2.x) ? p1 : p2;
class Point
{
  public int x;
  public int y;
  public Point(int x, int y)
  {
    this.x = x;
    this.y = y;
  }

  public static bool operator ==(Point p1,  Point p2) => p1.x == p2.x && p1.y == p2.y;
  public static bool operator !=(Point p1, Point p2) => p1.x != p2.x || p1.y != p2.y;
}

