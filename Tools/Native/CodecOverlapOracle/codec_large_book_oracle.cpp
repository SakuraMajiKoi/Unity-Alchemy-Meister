// Complete native decoded books with actual frozen438 maptype1 math.
#define NOMINMAX
#include "book432_helpers.h"
#include "float434_helpers.h"
#include "root_audit436.h"
#include "trunc425_math_helpers.h"
#include "math_audit438.h"
#include "power438_helpers.h"
static unsigned rootMallocs=0,rootCallocs=0,rootSorts=0,rootZeroes=0;static void* rootDestination=nullptr;static size_t rootUsed=0;static void* rootComparator=nullptr;static std::vector<size_t> expectedCallocs;
static void* __cdecl root_malloc(size_t n){reject(rootMallocs<3&&n==(rootMallocs==2?rootUsed:rootUsed*4)&&n>0&&n<=1048576,"root exact code/index/length allocation order and extent");rootMallocs++;return add(n)->pointer();}
static void* __cdecl root_calloc(size_t count,size_t n){reject(rootCallocs<expectedCallocs.size()&&count==expectedCallocs[rootCallocs]&&n==4&&count>0&&count*4<=1048576,"root exact value/table calloc order and extent");rootCallocs++;auto p=add(count*4)->pointer();memset(p,0,count*4);return p;}
static void* __cdecl root_memset(void*p,int v,size_t n){reject(p==rootDestination&&v==0&&n==44&&rootZeroes==0,"root complete initial clear");rootZeroes++;return memset(p,v,n);}
static bool owned_word(void* p){for(auto& a:allocations)if(a->pointer()==outputAllocation&&!a->freed){uintptr_t start=reinterpret_cast<uintptr_t>(p),base=reinterpret_cast<uintptr_t>(a->pointer());return start>=base&&start+4<=base+a->size&&(start-base)%4==0;}return false;}
static void __cdecl root_qsort(void* p,size_t count,size_t width,int(__cdecl*compare)(const void*,const void*)){
 reject(count==rootUsed&&width==4&&reinterpret_cast<void*>(compare)==rootComparator&&rootSorts==0,"root qsort exact owned comparator/count");MEMORY_BASIC_INFORMATION input{},caller{};unsigned marker=0;reject(VirtualQuery(p,&input,sizeof(input))==sizeof(input)&&VirtualQuery(&marker,&caller,sizeof(caller))==sizeof(caller)&&input.AllocationBase==caller.AllocationBase&&input.Protect==PAGE_READWRITE&&reinterpret_cast<uintptr_t>(p)+count*4<=reinterpret_cast<uintptr_t>(input.BaseAddress)+input.RegionSize,"root qsort committed scratch stack");auto rows=static_cast<uint32_t**>(p);std::set<uint32_t> values;for(size_t i=0;i<count;i++)reject(owned_word(rows[i])&&values.insert(*rows[i]).second,"qsort unique valid canonical codes");rootSorts++;qsort(p,count,width,compare);for(size_t i=1;i<count;i++)reject(*rows[i-1]<*rows[i],"root sorted unique codewords");
}
struct RootCode{
 NativeCode integers;Float434::FloatCode floating;MathCode math;std::vector<std::unique_ptr<Page>>pages;
 explicit RootCode(const wchar_t*path):integers(path),floating(path),math(path){rootComparator=integers.address(0x549580);std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);auto n=f.tellg();require(n>0&&n<64*1024*1024,"root source bounds");std::vector<unsigned char>b(static_cast<size_t>(n));f.seekg(0);f.read(reinterpret_cast<char*>(b.data()),n);require(f.good()&&sha256(b.data(),b.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","root immutable identity");
  for(auto s:RootSpans){require(s.raw+s.length<=b.size()&&sha256(b.data()+s.raw,s.length)==s.hash,"root full audited span");pages.emplace_back(new Page(s.length));memcpy(pages.back()->data,b.data()+s.raw,s.length);}
  for(auto c:RootCalls){auto p=address(c.instruction);uint32_t old;memcpy(&old,p+c.displacement,4);require(p[0]==0xE8&&c.displacement==1&&c.instruction+5+old==c.target,"root exact call relocation");void* target=nullptr;
   switch(c.target){case 0x556A50:target=reinterpret_cast<void*>(root_memset);break;case 0x55C713:target=reinterpret_cast<void*>(root_malloc);break;case 0x55CA45:target=reinterpret_cast<void*>(root_calloc);break;case 0x55B5EB:target=reinterpret_cast<void*>(owned_free);break;case 0x55BF30:target=reinterpret_cast<void*>(root_qsort);break;case 0x548EB0:target=math.address(c.target);break;case 0x548CC0:target=floating.address(c.target);break;case 0x548D00:case 0x549450:case 0x548CA0:case 0x556EAE:target=integers.address(c.target);break;default:target=address(c.target);}
   uint32_t delta=static_cast<uint32_t>(reinterpret_cast<uintptr_t>(target)-reinterpret_cast<uintptr_t>(p+5));memcpy(p+1,&delta,4);
  }
  for(auto r:RootReads){auto p=address(r.instruction);uint32_t old;memcpy(&old,p+r.displacement,4);require(old==0x5C6750&&r.address==old,"root exact cookie snapshot operand");void* target=integers.cookie.data+32;memcpy(p+r.displacement,&target,4);}
  auto push=address(0x549665);uint32_t old;memcpy(&old,push+1,4);require(push[0]==0x68&&old==0x549580,"root comparator immediate");memcpy(push+1,&rootComparator,4);
  auto jump=address(0x55CAA1);memcpy(&old,jump+1,4);require(jump[0]==0xE9&&0x55CAA1+5+old==0x556EC0,"aligned stack probe branch");uint32_t delta=static_cast<uint32_t>(reinterpret_cast<uintptr_t>(address(0x556EC0))-reinterpret_cast<uintptr_t>(jump+5));memcpy(jump+1,&delta,4);
  for(auto&p:pages){p->protect(PAGE_EXECUTE_READ);require(FlushInstructionCache(GetCurrentProcess(),p->data,p->size)!=0,"root code publication");}
 }
 unsigned char*address(unsigned v){for(size_t i=0;i<pages.size();i++){auto s=RootSpans[i];if(v>=s.start&&v-s.start<s.length)return pages[i]->data+v-s.start;}throw std::runtime_error("unproved root target");}
};
struct Profile436{__declspec(align(16)) unsigned char saved[512];unsigned short cw;explicit Profile436(int bits):cw(bits==24?0x007F:0x027F){auto p=saved;auto control=cw;unsigned mx=0x1F80;
 __asm{
  mov eax,p
  fxsave [eax]
  fninit
  fldcw control
  ldmxcsr mx
 }
 }~Profile436(){auto p=saved;
 __asm{
  mov eax,p
  fxrstor [eax]
 }
 }};
// Independent integer quantlist cardinality; no floating power/floor dependency.
static size_t quant_count439(size_t entries,unsigned dim){size_t q=1;for(;;q++){size_t product=1;for(unsigned i=0;i<dim;i++){if(product>entries/(q+1)){product=entries+1;break;}product*=q+1;}if(product>entries)return q;}}
static uint32_t reverse436(uint32_t v){uint32_t out=0;for(unsigned i=0;i<32;i++)out=(out<<1)|((v>>i)&1);return out;}
static unsigned short cw436(){unsigned short value;__asm{fnstcw value}return value;}
static void checked_array(const void*a,const void*b,size_t bytes){require((a!=nullptr)==(b!=nullptr),"root array presence");if(bytes){require(a&&b&&memcmp(a,b,bytes)==0,"root complete native/public array bytes");}}
int wmain(int argc,wchar_t**argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
 require(argc==2,"immutable root argument");RootCode code(argv[1]);using Init=int(__cdecl*)(codebook*,const static_codebook*);auto initialize=reinterpret_cast<Init>(code.address(0x5495A0));size_t cases=0,rejects=0,compared=0;std::vector<unsigned char>transcript;
 std::vector<std::vector<long>> lengths;
 for(unsigned n:{511u,512u,513u,1023u,1024u,1025u,2047u,2048u,2049u,4096u}){unsigned bits=0;while((1u<<bits)<n)bits++;std::vector<long>v(n,bits);lengths.push_back(v);std::vector<long>sparse(n*2+1,0);for(unsigned i=0;i<n;i++)sparse[i*2+1]=bits;lengths.push_back(sparse);}
 unsigned widthMask=0;
 for(int bits:{24,53})for(unsigned feature:{0u,1u})for(unsigned conversion:{1u})for(unsigned runtime:{0u}){Profile436 profile(bits);code.math.initialize(feature,runtime,conversion);for(const auto& l:lengths)for(int map:{0,1,2})for(unsigned dim:{1u,3u,8u})for(int sequence:{0,1}){
  reset();rootMallocs=rootCallocs=rootSorts=rootZeroes=0;rootUsed=static_cast<size_t>(std::count_if(l.begin(),l.end(),[](long v){return v>0;}));auto destination=add(44);rootDestination=destination->pointer();memset(rootDestination,0xA5,44);size_t quantCount=map==1?quant_count439(l.size(),dim):l.size()*dim;OwnedBookBuffer input{52},lengthPage{l.size()*4},quantPage{quantCount*4};memcpy(lengthPage.data+32,l.data(),l.size()*4);std::vector<long>quant(quantCount);for(size_t i=0;i<quant.size();i++)quant[i]=static_cast<long>((i*32749u+dim*17u)%65536u);memcpy(quantPage.data+32,quant.data(),quant.size()*4);auto source=reinterpret_cast<static_codebook*>(input.data+32);memset(source,0,52);source->dim=dim;source->entries=static_cast<long>(l.size());source->lengthlist=reinterpret_cast<long*>(lengthPage.data+32);source->maptype=map;source->q_min=static_cast<long>(0xE2800001u);source->q_delta=static_cast<long>(0x60155555u);source->q_quant=16;source->q_sequencep=sequence;source->quantlist=reinterpret_cast<long*>(quantPage.data+32);auto original=*source;input.protect(PAGE_READONLY);lengthPage.protect(PAGE_READONLY);quantPage.protect(PAGE_READONLY);
  unsigned ilog=0;for(unsigned bit=0;bit<32;bit++)if(rootUsed&(size_t(1)<<bit))ilog=bit+1;int firstbits=std::max(5,std::min(8,static_cast<int>(ilog)-4));expectedCallocs.clear();if(map!=0)expectedCallocs.push_back(rootUsed*dim);expectedCallocs.push_back(size_t(1)<<firstbits);
  allowMalloc=true;mallocSize=rootUsed*4;auto native=reinterpret_cast<codebook*>(rootDestination);int result=initialize(native,source);allowMalloc=false;require(cw436()==profile.cw&&(_mm_getcsr()&~0x3Fu)==0x1F80,"whole native book preserves selected CW/MXCSR controls");codebook candidate{};int expected=vorbis_book_init_decode(&candidate,source);require(result==expected&&rootZeroes==1&&mallocCalls==1,"full root return/initial/canonical ownership");
  if(result){codebook zero{};require(memcmp(native,&zero,44)==0&&memcmp(&candidate,&zero,44)==0&&rootSorts==0&&rootMallocs==0&&rootCallocs==0&&freeOrder.size()==1,"overfull root native clear/error/free");rejects++;compared+=88;}
  else{require(rootSorts==1&&rootMallocs==3&&rootCallocs==static_cast<unsigned>(map!=0?2:1),"root complete allocation/sort dependency order counts");auto normalized=*native,other=candidate;normalized.valuelist=other.valuelist=nullptr;normalized.codelist=other.codelist=nullptr;normalized.dec_index=other.dec_index=nullptr;normalized.dec_codelengths=other.dec_codelengths=nullptr;normalized.dec_firsttable=other.dec_firsttable=nullptr;require(memcmp(&normalized,&other,44)==0,"root full normalized object bytes/public");require(native->c==nullptr&&native->used_entries==rootUsed&&native->dec_firsttablen==firstbits,"root exact independent firsttable width");widthMask|=1u<<firstbits;
   checked_array(native->codelist,candidate.codelist,rootUsed*4);checked_array(native->dec_index,candidate.dec_index,rootUsed*4);checked_array(native->dec_codelengths,candidate.dec_codelengths,rootUsed);checked_array(native->dec_firsttable,candidate.dec_firsttable,size_t(1u<<native->dec_firsttablen)*4);checked_array(native->valuelist,candidate.valuelist,map!=0?rootUsed*dim*4:0);require(map!=0||native->valuelist==nullptr,"maptype0 value absence");
   auto canonical=_make_words(const_cast<long*>(l.data()),static_cast<long>(l.size()),static_cast<long>(rootUsed));std::vector<std::pair<uint32_t,int>>ordered;size_t at=0;for(size_t i=0;i<l.size();i++)if(l[i])ordered.push_back({reverse436(canonical[at++]),static_cast<int>(i)});free(canonical);std::sort(ordered.begin(),ordered.end());for(size_t i=0;i<ordered.size();i++)require(native->codelist[i]==ordered[i].first&&native->dec_index[i]==ordered[i].second&&native->dec_codelengths[i]==l[ordered[i].second],"independent sorted key/index/length relationships");
   size_t n=rootUsed*4;auto p=reinterpret_cast<unsigned char*>(native->codelist);transcript.insert(transcript.end(),p,p+n);if(map!=0){p=reinterpret_cast<unsigned char*>(native->valuelist);transcript.insert(transcript.end(),p,p+rootUsed*dim*4);}compared+=88+rootUsed*9+size_t(1u<<native->dec_firsttablen)*4+(map!=0?rootUsed*dim*4:0);
   auto clear=reinterpret_cast<void(__cdecl*)(void*)>(code.integers.address(0x549450));clear(native);codebook zero{};require(memcmp(native,&zero,44)==0,"constructed native book retirement zeros complete object");for(auto&a:allocations)if(a.get()!=destination)require(a->freed,"every constructed allocation retired once");vorbis_book_clear(&candidate);
  }
  require(memcmp(source,&original,52)==0&&memcmp(lengthPage.data+32,l.data(),l.size()*4)==0&&memcmp(quantPage.data+32,quant.data(),quant.size()*4)==0,"root complete read-only input graph preserved");code.math.guards();input.guards(32,52);lengthPage.guards(32,l.size()*4);quantPage.guards(32,quant.size()*4);cases++;
 }}
 reset();require(widthMask==0x1E0,"all firsttable widths5..8 exercised");printf("{\"status\":\"PASS_SCOPED_NATIVE_LARGE_BOOK_ORACLE\",\"cases\":%zu,\"overfullRejects\":%zu,\"comparedBytes\":%zu,\"outputSha256\":\"%s\",\"auditedRootInstructions\":724,\"scope\":\"Complete native decode-book root/canonical/sort/float unpack/maptype0/1/2 unquantization/firsttable/retirement under nearest24/53 and math0/1, conversion1/runtime0 explicit fixtures; all firsttable widths5..8, guarded source/allocation graph against public1.0 full normalized object/arrays and independent sorted key/index relationships. Owned unique-code qsort callback; native CRT qsort/live math flags/policy, zero-used/allocator failure/invalid domains/general context/header/shared DSP/audio/Unity/production/C3 excluded.\"}\n",cases,rejects,compared,sha256(transcript.data(),transcript.size()).c_str());return 0;
 }catch(const std::exception&e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}}
