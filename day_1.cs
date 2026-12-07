public class Day1
{
    public Day1(){}

    public int IdOccurence()
    {
        Dictionary<int, int > id = new Dictionary<int, int>();
        

        using (StreamReader reader = new StreamReader("input")){
            string line = reader.ReadLine();
            while (line != null){
            int number = int.Parse(line.Trim());

            if (id.ContainsKey(number)){
                id[number]++;
            }
            else
            {
                id[number] = 1;
            }
            line = reader.ReadLine();
        }
        
        }
        // The 3 numbers that occur most often
        /*var topThree = id
            .OrderByDescending(pair => pair.Value)
            .Take(3)
            .Select(pair => pair.Key)
            .ToList();
        */

        // The 3 numberts that occur the least
        var bottomThree = id
            .OrderBy(pair => pair.Value)
            .Take(3)
            .Select(pair => pair.Key)
            .ToList();

        int result = 1;
        foreach (int n in bottomThree)
        {
            result *= n;
        }
        return result;
    }

    
}