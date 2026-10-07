// Numeric-only MPEG-1 PES header audit. Does not decode payload or define VM time.
internal static class PacketHeaderProof
{
    internal static object Read(byte[] bytes)
    {
        var timestamps = new List<(int Offset,int Stream,long Pts)>();
        for (var offset=0;offset+6<=bytes.Length;)
        {
            if(bytes[offset]!=0||bytes[offset+1]!=0||bytes[offset+2]!=1)
                throw new InvalidDataException("Program-stream packet boundary differs.");
            var stream=bytes[offset+3];
            if(stream==0xB9) break;
            if(stream==0xBA) { offset+=12; continue; } // MPEG-1 pack header, bounded resource.
            var end=offset+6+(bytes[offset+4]<<8|bytes[offset+5]);
            if(end>bytes.Length) throw new InvalidDataException("PES exceeds payload.");
            if(stream==0xC0||stream==0xE0)
            {
                var p=offset+6;
                while(p<end&&bytes[p]==255) p++;
                if(p<end&&(bytes[p]&0xC0)==0x40) p+=2; // Optional STD buffer field.
                if(p+5<=end&&(bytes[p]>>4 is 2 or 3))
                {
                    if((bytes[p]&bytes[p+2]&bytes[p+4]&1)!=1) throw new InvalidDataException("PES timestamp marker invalid.");
                    var pts=((long)(bytes[p]&14)<<29)|((long)bytes[p+1]<<22)|
                        ((long)(bytes[p+2]&254)<<14)|((long)bytes[p+3]<<7)|((long)bytes[p+4]>>1);
                    timestamps.Add((offset,stream,pts));
                }
            }
            if(end<=offset) throw new InvalidDataException("Empty program-stream packet boundary.");
            offset=end;
        }
        if(!timestamps.Any(t=>t.Stream==0xC0)||!timestamps.Any(t=>t.Stream==0xE0))
            throw new InvalidDataException("Authored movie lacks expected audio/video timestamp headers.");
        return new {status="PASS",scope="raw-PES-headers:no-clock-normalization:no-presentation",
            streams=timestamps.GroupBy(t=>t.Stream).Select(g=>new {stream=g.Key,headers=g.Count(),
                firstPtsTicks=g.First().Pts,minPtsTicks=g.Min(t=>t.Pts),maxPtsTicks=g.Max(t=>t.Pts)}),
            headers=timestamps.Select(t=>new{offset=t.Offset,stream=t.Stream,ptsTicks=t.Pts})};
    }
}
