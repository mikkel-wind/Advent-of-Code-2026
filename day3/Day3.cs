public class Day3{
    public Day3(){}


    public int AmountOfSquares(){

        string[] grid = File.ReadAllLines("day3/trees");
        int rows = grid.Length;
        int cols = grid[0].Length;
        int squareCount = 0;


        for(int row = 0 ; row < rows; row++)
        {
            for (int col = 0 ; col < cols; col++)
            {
                if (grid[row][col] != '#')
                {
                    continue;
                }

                for (int size = 1; row + size < rows && col + size < cols; size++)
                {
                    if (grid[row][col + size] == '#' &&          
                        grid[row + size][col] == '#' &&          
                        grid[row + size][col + size] == '#')     
                    {
                        squareCount++;
                    }
                }
            }
        }
        

        return squareCount;

    }


    public int CountRotatedSquares()
    {
        string[] grid = File.ReadAllLines("day3/trees");

        
        var trees = new List<(int Row, int Col)>();

        for (int row = 0; row < grid.Length; row++)
        {
            for (int col = 0; col < grid[row].Length; col++)
            {
                if (grid[row][col] == '#')
                    {
                        trees.Add((row,col));
                    }
            }

        }

        var treeSet = new HashSet<(int, int)>(trees);
        int count = 0;

        foreach (var a in trees)
        {
            foreach (var b in trees)
            {
                if (a == b) continue;

                
                int dr = b.Row - a.Row;
                int dc = b.Col - a.Col;

                if (treeSet.Contains((a.Row + dc, a.Col - dr)) &&
                    treeSet.Contains((b.Row + dc, b.Col - dr)))
                {
                    count++;
                }
            }
        }

        return count / 4;   // each square is found once from each of its 4 sides
    }
}