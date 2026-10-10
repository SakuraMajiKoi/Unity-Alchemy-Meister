"""Extend frozen synthetic header ownership to pinned encoded Ogg setup graphs."""
from pathlib import Path
import argparse,hashlib,json,subprocess,sys
r=Path.cwd().resolve();a=r/'Tools/Artifacts/CombatC3Animated';p=argparse.ArgumentParser();p.add_argument('--output-directory',required=True);out=(r/p.parse_args().output_directory).resolve()
assert out.is_relative_to(r/'Tools/Artifacts') and not out.exists()
def verify(q):assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper()
m=json.loads((a/'NativeOuterHeader465ReviewedAcceptance.json').read_text(encoding='utf-8-sig'));assert m['status']=='PASS_SCOPED_NATIVE_OUTER_HEADER_ORACLE'
for key in ('sources','static','reports','regressions','dependencies'):
    for q in m.get(key,[]):verify(q)
verify(m['reviewedOriginal'])
subprocess.run([sys.executable,str(r/'Tools/Automation/Generate-NativeOuterHeader465Headers.py'),'--output-directory',str(out)],check=True)
def body(s,signature,text):
    left=s.index('{',s.index(signature));right=left+1;depth=1
    while depth:depth+=(s[right]=='{')-(s[right]=='}');right+=1
    return s[:left]+'{'+text+'}'+s[right:]
p=out/'header460_helpers.h';s=p.read_text(encoding='utf-8')
s=s.replace('a->zeroBeforeFree=(bytes==52||bytes==1120||bytes==1812||bytes==3208);memset', 'a->zeroBeforeFree=(n==1&&(width==52||width==1120||width==1812||width==3208));memset')
s=s.replace('a->zeroBeforeFree=(bytes==52||bytes==1120||bytes==1812||bytes==3208);allocBytes', 'a->zeroBeforeFree=false;allocBytes')
p.write_text(s,encoding='utf-8')
p=out/'shared464_helpers.h';s=p.read_text(encoding='utf-8')
s=s.replace('a->size==132&&(at-base)%44==0','a->size%44==0&&a->size<=256*44&&(at-base)%44==0')
s=body(s,'static void sortBook464(void*p', '''
    reject(count>0&&count<=6561&&width==4&&(void*)compare==rootComparator,"stream bounded native book sort ABI");
    MEMORY_BASIC_INFORMATION target{},caller{};unsigned marker=0;
    reject(VirtualQuery(p,&target,sizeof(target))==sizeof(target)&&VirtualQuery(&marker,&caller,sizeof(caller))==sizeof(caller)&&target.AllocationBase==caller.AllocationBase&&target.Protect==PAGE_READWRITE&&(uintptr_t)p+count*4<=(uintptr_t)target.BaseAddress+target.RegionSize,"stream sort within committed owned stack");
    Allocation*canonical=nullptr;for(auto&a:allocations)if(a->pointer()==outputAllocation&&!a->freed)canonical=a.get();
    reject(canonical&&canonical->size==count*4,"stream actual canonical allocation extent");
    auto rows=(unsigned**)p;std::set<unsigned*>pointers;std::set<unsigned>codes;
    for(size_t i=0;i<count;i++)reject(owned_word(rows[i])&&pointers.insert(rows[i]).second&&codes.insert(*rows[i]).second,"stream unique owned canonical pointers/codes");
    qsort(p,count,width,compare);for(size_t i=1;i<count;i++)reject(*rows[i-1]<*rows[i],"stream sorted native unsigned canonical codes");
''')
p.write_text(s,encoding='utf-8')
s=(r/'Tools/Native/CodecOverlapOracle/codec_outer_header_oracle465.cpp').read_text(encoding='utf-8').split('int wmain(',1)[0]
(out/'outer465_helpers.h').write_text(s,encoding='utf-8')
print('PASS pinned outer/shared graphs with bounded variable-book allocator/sort composition; no execution')
