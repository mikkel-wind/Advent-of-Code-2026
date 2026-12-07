public class Day2{
    public Day2(){}


    public long DistanceTraveled(){
        long result = 0;
        using(StreamReader reader = new StreamReader("day2/color"))
        {
            string line = reader.ReadLine();
            char[] chars = {'r','o','y','g','b','v'};
            int current = Array.IndexOf(chars, 'r');
            foreach(char c in line){
                int target = Array.IndexOf(chars, c);

                int distance = target-current;
                if(distance < 1 ){
                    distance += 6;
                }
                result += distance;
                current = target;
                

            }
            
        }
        return result;
    }
    
    public long FurthestDistancePossible()
    {
        char[] chars = { 'r', 'o', 'y', 'g', 'b', 'v' };
        string line = File.ReadAllText("day2/color").Trim();

        long n = line.Count(c => Array.IndexOf(chars, c) != -1);

        for (int i = 1; i < 6; i++)
        {
            if (line.Contains(chars[i]))
                return 6 * n - (6 - i);
        }

        return 6 * n;  
    }
}