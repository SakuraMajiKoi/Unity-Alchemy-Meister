using Kamidori.Scripting;

internal static class IntegerSetTests
{
    internal static void Run(string output)
    {
        var set=new Sys4IntegerSet();var oracle=new HashSet<int>();var order=new List<int>();var cases=0;
        void Check(bool value){cases++;if(!value)throw new InvalidOperationException("Authoritative integer set differs.");}
        var random=new Random(1291);
        foreach(var key in new[]{int.MinValue,-1,0,1,63,64,65,(1<<20)-1,1<<20,int.MaxValue}
            .Concat(Enumerable.Range(0,10000).Select(n=>n%3==0?unchecked((int)random.NextInt64(0,1L<<32)):random.Next(1<<20))))
        {
            Check(set.Contains(key)==oracle.Contains(key));
            var added=oracle.Add(key);if(added)order.Add(key);
            Check(set.Add(key)==added);Check(!set.Add(key));Check(set.Contains(key));
        }
        Check(set.Count==oracle.Count&&set.SequenceEqual(order));
        var clone=new Sys4IntegerSet(set);set.Clear();
        Check(set.Count==0&&clone.SequenceEqual(order));
        foreach(var key in order)Check(!set.Contains(key)&&clone.Contains(key));
        foreach(var key in order.Take(100))Check(set.Add(key));
        foreach(var range in new[]{(0,1),(1,63),(63,66),(64,129),(120,1000),
            ((1<<20)-65,65),((1<<20)-4,8),(-5,10),(int.MaxValue-2,8)})
        {
            var ranges=new Sys4IntegerSet();var expected=new HashSet<int>();var inserted=new List<int>();
            for(var repetition=0;repetition<3;repetition++)
            {
                ranges.AddRange(range.Item1,range.Item2);
                for(var offset=0;offset<range.Item2;offset++)
                {var key=unchecked(range.Item1+offset);if(expected.Add(key))inserted.Add(key);}
                Check(ranges.SequenceEqual(inserted)&&ranges.Count==expected.Count);
                foreach(var key in inserted)Check(ranges.Contains(key));
            }
        }
        File.WriteAllText(Path.Combine(output,"integer-set.txt"),$"PASS\ncases={cases}\n");
    }
}
