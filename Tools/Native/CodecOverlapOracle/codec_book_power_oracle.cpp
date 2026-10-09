// Actual native quantvals/power/floor/control/truncation on owned math tables.
#define NOMINMAX
#include "trunc425_helpers.h"
#include "float434_math_helpers.h"
#include "trunc425_math_helpers.h"
#include "math_audit438.h"
#include <memory>
#include <algorithm>
extern "C" {
#include <vorbis/codec.h>
#include "codebook.h"
}
static void __cdecl excluded_math(){fputs("FAIL: excluded native generic math route\n",stderr);fflush(stderr);TerminateProcess(GetCurrentProcess(),5);}
// Numeric tables have independently guarded committed extents; vector bases stay16-aligned.
struct NumericTable{
 unsigned char* base=nullptr;unsigned char* committed=nullptr;unsigned char* data=nullptr;size_t pageSize=0,capacity=0,length=0;
 explicit NumericTable(size_t n):length(n){SYSTEM_INFO si;GetSystemInfo(&si);pageSize=si.dwPageSize;require(n>0&&n<=4112,"audited numeric extent");capacity=((n+pageSize-1)/pageSize)*pageSize;
  base=static_cast<unsigned char*>(VirtualAlloc(nullptr,capacity+2*pageSize,MEM_RESERVE,PAGE_NOACCESS));require(base!=nullptr,"numeric guard reservation");committed=static_cast<unsigned char*>(VirtualAlloc(base+pageSize,capacity,MEM_COMMIT,PAGE_READWRITE));require(committed==base+pageSize,"numeric guarded commit");memset(committed,0xCC,capacity);data=committed+capacity-n;require(reinterpret_cast<uintptr_t>(data)%(n%16==0?16:n%8==0?8:n%4==0?4:2)==0,"numeric table alignment");}
 NumericTable(const NumericTable&)=delete;NumericTable&operator=(const NumericTable&)=delete;
 ~NumericTable(){if(base)VirtualFree(base,0,MEM_RELEASE);}
 void protect(){DWORD old;require(VirtualProtect(committed,capacity,PAGE_READONLY,&old)!=0,"numeric table read-only");}
 void guards()const{for(size_t i=0;i<capacity-length;i++)require(committed[i]==0xCC,"numeric table prefix canary");}
};
struct MathCode{
 Float434::FloatCode floating;Trunc425::Code conversion;std::vector<std::unique_ptr<Page>> pages;std::vector<std::unique_ptr<NumericTable>> tables;Page feature{4},policy{4},anchor{4};
 explicit MathCode(const wchar_t*path):floating(path),conversion(path){require(IsProcessorFeaturePresent(PF_XMMI64_INSTRUCTIONS_AVAILABLE)!=FALSE,"owned host SSE2 support");std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);auto n=f.tellg();require(n>0&&n<64*1024*1024,"math source bounded");std::vector<unsigned char>b(static_cast<size_t>(n));f.seekg(0);f.read(reinterpret_cast<char*>(b.data()),n);require(f.good()&&sha256(b.data(),b.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","immutable math image");
  for(auto s:MathSpans){require(s.raw+s.length<=b.size()&&s.length<=4096&&sha256(b.data()+s.raw,s.length)==s.hash,"complete math spans");pages.emplace_back(new Page(s.length));memcpy(pages.back()->data,b.data()+s.raw,s.length);}
  for(auto s:MathConstants){require(s.raw+s.length<=b.size()&&s.length<=4112&&sha256(b.data()+s.raw,s.length)==s.hash,"numeric table snapshot");tables.emplace_back(new NumericTable(s.length));memcpy(tables.back()->data,b.data()+s.raw,s.length);tables.back()->protect();}
  anchor.protect(PAGE_NOACCESS);
  for(auto c:MathCalls){void*target=nullptr;if(c.target==0x557C30)target=conversion.entry;else if(c.target==0x568C52)target=floating.address(c.target);else target=known(c.target)?address(c.target):reinterpret_cast<void*>(excluded_math);transfer(c,target);}
  for(auto c:MathBranches){if(same_span(c.instruction,c.target))continue;transfer(c,known(c.target)?address(c.target):reinterpret_cast<void*>(excluded_math));}
  for(auto r:MathReads){auto p=address(r.instruction);uint32_t old;memcpy(&old,p+r.displacement,4);require(old==r.address,"math exact absolute/table displacement");void*target=nullptr;if(r.address==0x5CE844)target=feature.data+32;else if(r.address==0x5CC960)target=policy.data+32;else for(size_t i=0;i<tables.size();i++)if(MathConstants[i].start==r.address){require(r.size<=MathConstants[i].length,"math constant access extent");target=tables[i]->data;}require(target!=nullptr,"every math read owned");memcpy(p+r.displacement,&target,4);}
  for(auto r:MathAnchors){auto p=address(r.instruction);uint32_t old;memcpy(&old,p+r.displacement,4);require(old==r.address&&old==0x5C6788,"opaque math descriptor address only");void*target=anchor.data;memcpy(p+r.displacement,&target,4);}
  for(auto&p:pages){p->protect(PAGE_EXECUTE_READ);require(FlushInstructionCache(GetCurrentProcess(),p->data,p->size)!=0,"math private code publication");}
 }
 bool known(unsigned v){for(auto s:MathSpans)if(v>=s.start&&v-s.start<s.length)return true;return false;}
 bool same_span(unsigned a,unsigned b){for(auto s:MathSpans)if(a>=s.start&&a-s.start<s.length&&b>=s.start&&b-s.start<s.length)return true;return false;}
 unsigned char*address(unsigned v){for(size_t i=0;i<pages.size();i++){auto s=MathSpans[i];if(v>=s.start&&v-s.start<s.length)return pages[i]->data+v-s.start;}throw std::runtime_error("math target outside complete audit");}
 void transfer(MathTransfer c,void*target){auto p=address(c.instruction);require(c.width==4,"cross-span transfer must be rel32");uint32_t old;memcpy(&old,p+c.displacement,4);require(c.instruction+static_cast<unsigned>(c.size)+old==c.target,"exact math direct transfer operand");uint32_t replacement=static_cast<uint32_t>(reinterpret_cast<uintptr_t>(target)-reinterpret_cast<uintptr_t>(p+c.size));memcpy(p+c.displacement,&replacement,4);}
 void initialize(unsigned mathFeature,unsigned runtime,unsigned conversionFeature){feature.protect(PAGE_READWRITE);policy.protect(PAGE_READWRITE);memcpy(feature.data+32,&mathFeature,4);memcpy(policy.data+32,&runtime,4);feature.protect(PAGE_READONLY);policy.protect(PAGE_READONLY);require(conversion.initialize(conversionFeature?2:1)==conversionFeature,"owned conversion flag initialized");}
 void guards(){feature.guards(32,4);policy.guards(32,4);for(size_t i=0;i<tables.size();i++)tables[i]->guards();}
};
struct Profile438{__declspec(align(16)) unsigned char saved[512];unsigned short cw;explicit Profile438(int bits):cw(bits==24?0x007F:0x027F){auto p=saved;auto control=cw;unsigned mx=0x1F80;
 __asm{
  mov eax,p
  fxsave [eax]
  fninit
  fldcw control
  ldmxcsr mx
 }
 }~Profile438(){auto p=saved;
 __asm{
  mov eax,p
  fxrstor [eax]
 }
 }};
static unsigned short cw438(){unsigned short out;__asm{fnstcw out}return out;}
static uint64_t power_limit(unsigned base,unsigned dim,uint64_t limit){uint64_t out=1;for(unsigned i=0;i<dim;i++){if(base&&out>limit/base)return limit+1;out*=base;}return out;}
static unsigned independent_root(unsigned entries,unsigned dim){unsigned low=1,high=entries+1;while(low+1<high){unsigned mid=low+(high-low)/2;if(power_limit(mid,dim,entries)<=entries)low=mid;else high=mid;}return low;}
int wmain(int argc,wchar_t**argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
 require(argc==2,"immutable math source required");MathCode code(argv[1]);using Quantvals=long(__cdecl*)(const static_codebook*);auto native=reinterpret_cast<Quantvals>(code.address(0x548EB0));std::vector<std::pair<unsigned,unsigned>> inputs;
 for(unsigned dim=1;dim<=8;dim++)for(unsigned entries=1;entries<=4096;entries++)inputs.push_back({entries,dim});
 for(unsigned dim=1;dim<=16;dim++){for(unsigned q=1;q<=255;q++){auto power=power_limit(q,dim,65536);if(power>65536)break;for(int step:{-1,0,1})if(power+step>=1&&power+step<=65536)inputs.push_back({static_cast<unsigned>(power+step),dim});}for(unsigned n:{4097u,8191u,8192u,16383u,16384u,32767u,32768u,65535u,65536u})inputs.push_back({n,dim});}
 uint32_t seed=0x438548EB;for(unsigned i=0;i<4096;i++){seed=seed*1664525u+1013904223u;unsigned n=1+(seed&65535);seed=seed*1664525u+1013904223u;inputs.push_back({n,1+(seed&15)});}std::vector<unsigned> expected;for(auto input:inputs){auto q=independent_root(input.first,input.second);require(power_limit(q+1,input.second,0x7FFFFFFFu)<=0x7FFFFFFFu,"accepted final integer bracket does not overflow signed32");expected.push_back(q);}
 size_t comparisons=0;std::string rows;
 for(int bits:{24,53})for(unsigned feature:{0u,1u})for(unsigned conversion:{0u,1u})for(unsigned runtime:{0u,1u}){Profile438 profile(bits);code.initialize(feature,runtime,conversion);std::vector<long>outputs;outputs.reserve(inputs.size());Page source{52};auto book=reinterpret_cast<static_codebook*>(source.data+32);memset(book,0,52);
  for(size_t i=0;i<inputs.size();i++){book->dim=inputs[i].second;book->entries=inputs[i].first;auto before=*book;long actual=native(book);long other=_book_maptype1_quantvals(book);if(actual!=static_cast<long>(expected[i])||other!=actual)fprintf(stderr,"Mismatch bits=%d feature=%u conversion=%u runtime=%u entries=%u dim=%u native=%ld public=%ld integer=%u\n",bits,feature,conversion,runtime,inputs[i].first,inputs[i].second,actual,other,expected[i]);require(actual==static_cast<long>(expected[i])&&other==actual,"native/public/independent integer quantvals");require(memcmp(book,&before,52)==0&&cw438()==profile.cw&&(_mm_getcsr()&~0x3Fu)==0x1F80,"quantvals source/profile unchanged");outputs.push_back(actual);comparisons+=2;}
  source.guards(32,52);code.guards();if(!rows.empty())rows+=",";rows+="{\"bits\":"+std::to_string(bits)+",\"mathFeatureFixture\":"+std::to_string(feature)+",\"conversionFeatureFixture\":"+std::to_string(conversion)+",\"runtimePolicyFixture\":"+std::to_string(runtime)+",\"sha256\":\""+sha256(reinterpret_cast<const unsigned char*>(outputs.data()),outputs.size()*4)+"\"}";
 }
 printf("{\"status\":\"PASS_SCOPED_NATIVE_BOOK_POWER_ORACLE\",\"inputs\":%zu,\"profiles\":16,\"comparisons\":%zu,\"auditedInstructions\":1118,\"rows\":[%s],\"scope\":\"Actual native maptype1 quantvals/SSE and x87 power/floor/control/truncation with guarded numeric tables and explicit nearest24/53 plus separately labelled feature/conversion/runtime0/1 fixtures. Complete output versus public1.0 and independent integer root. Positive entries1..65536/dim1..16 sampled/exhaustive subdomain; generic exception routes trap. Original live flags/context/policy and complete headers/shared DSP/audio/Unity/production/C3 excluded.\"}\n",inputs.size(),comparisons,rows.c_str());return 0;
 }catch(const std::exception&e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}}
