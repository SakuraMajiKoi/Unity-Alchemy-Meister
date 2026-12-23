// Test oracle: the plain matcher of patch save947 version1, before the equal-run
// shortcut. Adapted from LZSS.C by Haruhiko Okumura (1989); see the attribution
// and evidence limits in Sys4NativeSaveEncoder947.cs.
internal static class NativeSavePlainLzss947
{
    internal static byte[] Compress(byte[] source)
    {
        const int Ring=4096,Longest=18,Shortest=3,Nil=Ring;
        var text=new byte[Ring+Longest-1];
        var left=new int[Ring+1];var right=new int[Ring+257];var parent=new int[Ring+1];
        for(int n=Ring+1;n<right.Length;n++)right[n]=Nil;
        for(int n=0;n<Ring;n++)parent[n]=Nil;
        int matchAt=0,matchLength=0;
        void Insert(int node)
        {
            int compare=1,at=Ring+1+text[node];left[node]=right[node]=Nil;matchLength=0;
            while(true)
            {
                if(compare>=0){if(right[at]!=Nil)at=right[at];else{right[at]=node;parent[node]=at;return;}}
                else{if(left[at]!=Nil)at=left[at];else{left[at]=node;parent[node]=at;return;}}
                int length=1;
                for(;length<Longest;length++){compare=text[node+length]-text[at+length];if(compare!=0)break;}
                if(length>matchLength){matchAt=at;matchLength=length;if(length>=Longest)break;}
            }
            parent[node]=parent[at];left[node]=left[at];right[node]=right[at];parent[left[at]]=node;parent[right[at]]=node;
            if(right[parent[at]]==at)right[parent[at]]=node;else left[parent[at]]=node;
            parent[at]=Nil;
        }
        void Remove(int node)
        {
            if(parent[node]==Nil)return;
            int next;
            if(right[node]==Nil)next=left[node];
            else if(left[node]==Nil)next=right[node];
            else
            {
                next=left[node];
                if(right[next]!=Nil)
                {
                    do next=right[next];while(right[next]!=Nil);
                    right[parent[next]]=left[next];parent[left[next]]=parent[next];left[next]=left[node];parent[left[node]]=next;
                }
                right[next]=right[node];parent[right[node]]=next;
            }
            parent[next]=parent[node];
            if(right[parent[node]]==node)right[parent[node]]=next;else left[parent[node]]=next;
            parent[node]=Nil;
        }
        var output=new byte[checked(source.Length+source.Length/8+2)];int written=1,flagAt=0,mask=1,read=0;
        int tail=0,head=Ring-Longest,ahead=Math.Min(Longest,source.Length);
        Array.Copy(source,0,text,head,ahead);read=ahead;
        for(int n=1;n<=Longest;n++)Insert(head-n);
        Insert(head);
        while(ahead>0)
        {
            if(mask==0x100){flagAt=written++;mask=1;}
            if(matchLength>ahead)matchLength=ahead;
            if(matchLength<Shortest){matchLength=1;output[flagAt]|=(byte)mask;output[written++]=text[head];}
            else{output[written++]=(byte)matchAt;output[written++]=(byte)((matchAt>>4&0xf0)|(matchLength-Shortest));}
            mask<<=1;int used=matchLength;
            for(int n=0;n<used;n++)
            {
                Remove(tail);
                bool more=read<source.Length;
                if(more){byte value=source[read++];text[tail]=value;if(tail<Longest-1)text[tail+Ring]=value;}
                tail=(tail+1)&(Ring-1);head=(head+1)&(Ring-1);
                if(more||--ahead>0)Insert(head);
            }
        }
        Array.Resize(ref output,written);return output;
    }
}
