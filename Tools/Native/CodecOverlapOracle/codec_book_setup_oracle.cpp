// Complete canonical and lifetime leaves. Quantized values/shared init excluded.
#define NOMINMAX
#include "trunc425_helpers.h"
#include "book_audit432.h"
#include <algorithm>
#include <set>
#include <memory>
#include <cstddef>
extern "C" {
#include <vorbis/codec.h>
#include "codebook.h"
extern ogg_uint32_t* _make_words(long*,long,long);
}
static_assert(sizeof(static_codebook)==52&&sizeof(codebook)==44,"decimal native32 sizes");
static_assert(offsetof(static_codebook,allocedp)==48&&offsetof(static_codebook,quantlist)==32&&offsetof(static_codebook,nearest_tree)==36&&offsetof(static_codebook,thresh_tree)==40,"static ownership fields");
static_assert(offsetof(codebook,valuelist)==16&&offsetof(codebook,codelist)==20&&offsetof(codebook,dec_firsttable)==32,"decoded fields");
struct Allocation{std::unique_ptr<Page> page;size_t size;bool freed=false;bool zeroBeforeFree=false;explicit Allocation(size_t n):page(new Page(n)),size(n){}void* pointer(){return page->data+32;}};
static std::vector<std::unique_ptr<Allocation>> allocations;static std::vector<void*> freeOrder;
static bool allowMalloc=false;static size_t mallocSize=0;static unsigned mallocCalls=0,zeroCalls=0;static void* outputAllocation=nullptr;
static void reject(bool b,const char* msg){if(!b){fprintf(stderr,"FAIL callback: %s\n",msg);fflush(stderr);TerminateProcess(GetCurrentProcess(),4);}}
static Allocation* add(size_t n){reject(n>0&&n<=2048,"bounded positive allocation");allocations.emplace_back(new Allocation(n));return allocations.back().get();}
static void* __cdecl owned_malloc(size_t n){reject(allowMalloc&&n==mallocSize&&mallocCalls==0,"exact canonical malloc extent");mallocCalls++;auto a=add(n);outputAllocation=a->pointer();return outputAllocation;}
static void __cdecl owned_free(void* p){if(!p)return;for(auto& a:allocations)if(a->pointer()==p){reject(!a->freed,"no duplicate free");if(a->zeroBeforeFree){for(size_t i=0;i<a->size;i++)reject(static_cast<unsigned char*>(p)[i]==0,"nested/root clear before free");}a->freed=true;freeOrder.push_back(p);return;}reject(false,"free only owned recorded allocation");}
static void* __cdecl owned_memset(void* p,int v,size_t n){reject(v==0&&n==132,"only canonical stack marker memset");MEMORY_BASIC_INFORMATION target{},caller{};unsigned marker=0;reject(VirtualQuery(p,&target,sizeof(target))==sizeof(target)&&VirtualQuery(&marker,&caller,sizeof(caller))==sizeof(caller)&&target.AllocationBase==caller.AllocationBase&&target.State==MEM_COMMIT&&target.Protect==PAGE_READWRITE&&reinterpret_cast<uintptr_t>(p)+n<=reinterpret_cast<uintptr_t>(target.BaseAddress)+target.RegionSize,"canonical marker within committed owned stack");zeroCalls++;return memset(p,v,n);}
static void* __cdecl record_memset(void* p,int v,size_t n){reject(v==0&&(n==44||n==52),"audited record memset extent");bool found=false;for(auto& a:allocations)if(a->pointer()==p&&a->size==n&&!a->freed)found=true;reject(found,"record memset owned extent");zeroCalls++;return memset(p,v,n);}
static void __cdecl cookie_failure(){fputs("FAIL: native cookie failure\n",stderr);fflush(stderr);TerminateProcess(GetCurrentProcess(),5);}
struct NativeCode{
 std::vector<std::unique_ptr<Page>> pages;Page cookie{4};
 explicit NativeCode(const wchar_t* path){
  std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(f.good(),"immutable input");auto n=f.tellg();require(n>0&&n<64*1024*1024,"bounded image");std::vector<unsigned char>b(static_cast<size_t>(n));f.seekg(0);f.read(reinterpret_cast<char*>(b.data()),n);require(f.good()&&sha256(b.data(),b.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","original image hash");
  // Canonical disjoint spans retain their relative addresses within one page.
  pages.emplace_back(new Page(0x1A6));pages.emplace_back(new Page(23));pages.emplace_back(new Page(205));pages.emplace_back(new Page(31));pages.emplace_back(new Page(103));pages.emplace_back(new Page(27));pages.emplace_back(new Page(15));
  for(auto s:BookSpans){require(s.raw+s.length<=b.size()&&sha256(b.data()+s.raw,s.length)==s.hash,"audited complete raw span");memcpy(address(s.start),b.data()+s.raw,s.length);}
  auto s=CookieSnapshot;require(s.start==0x5C6750&&s.length==4&&s.raw+4<=b.size()&&sha256(b.data()+s.raw,4)==s.hash,"cookie snapshot identity");memcpy(cookie.data+32,b.data()+s.raw,4);cookie.protect(PAGE_READONLY);
  for(auto c:BookCalls){auto p=address(c.instruction);uint32_t old;memcpy(&old,p+c.displacement,4);require(p[0]==0xE8&&c.displacement==1&&c.instruction+5+old==c.target,"exact native call relocation");void* target=nullptr;
   if(c.target==0x55C713)target=reinterpret_cast<void*>(owned_malloc);else if(c.target==0x55B5EB)target=reinterpret_cast<void*>(owned_free);else if(c.target==0x556A50)target=reinterpret_cast<void*>(c.instruction==0x548D4E?owned_memset:record_memset);else target=address(c.target);
   uint32_t delta=static_cast<uint32_t>(reinterpret_cast<uintptr_t>(target)-reinterpret_cast<uintptr_t>(p+5));memcpy(p+1,&delta,4);
  }
  for(auto r:BookReads){auto p=address(r.instruction);uint32_t old;memcpy(&old,p+r.displacement,4);require(old==0x5C6750&&r.address==old,"exact cookie operand");void* target=cookie.data+32;memcpy(p+r.displacement,&target,4);}
  auto p=address(0x556EB4);require(p[0]==0x75&&p[1]==2,"cookie conditional native trap branch");auto target=address(0x556EB8);require(target[0]==0xE9,"cookie failure JMP");uint32_t old;memcpy(&old,target+1,4);require(0x556EB8+5+old==0x55DEBC,"cookie failure original destination");uint32_t delta=static_cast<uint32_t>(reinterpret_cast<uintptr_t>(cookie_failure)-reinterpret_cast<uintptr_t>(target+5));memcpy(target+1,&delta,4);
  for(auto& page:pages){page->protect(PAGE_EXECUTE_READ);require(FlushInstructionCache(GetCurrentProcess(),page->data,page->size)!=0,"native code publication");}
 }
 unsigned char* address(unsigned v){static const unsigned starts[]={0x548D00,0x548CA0,0x549360,0x549430,0x549450,0x549580,0x556EAE};static const unsigned lengths[]={0x1A6,23,205,31,103,27,15};for(size_t i=0;i<7;i++)if(v>=starts[i]&&v-starts[i]<lengths[i])return pages[i]->data+v-starts[i];throw std::runtime_error("unproved native target");}
};
static void reset(){for(auto& a:allocations)a->page->guards(32,a->size);allocations.clear();freeOrder.clear();allowMalloc=false;mallocCalls=zeroCalls=0;outputAllocation=nullptr;}
static uint32_t reverse(uint32_t v,unsigned bits){uint32_t out=0;for(unsigned i=0;i<bits;i++)out=(out<<1)|((v>>i)&1);return out;}
// Independent interval allocator on the 2^32 prefix-tree domain. No markers.
static bool model(const std::vector<long>& lengths,bool sparse,std::vector<uint32_t>& words){std::vector<std::pair<uint64_t,uint64_t>> used;for(long len:lengths){if(!len){if(!sparse)words.push_back(0);continue;}require(len>0&&len<=32,"safe model length");uint64_t width=uint64_t(1)<<(32-len),start=0;std::sort(used.begin(),used.end());for(auto r:used){if(start+width<=r.first)break;if(start<r.second)start=((r.second+width-1)/width)*width;}if(start+width>(uint64_t(1)<<32))return false;used.push_back({start,start+width});words.push_back(reverse(static_cast<uint32_t>(start>>(32-len)),static_cast<unsigned>(len)));}return true;}
static unsigned short current_cw(){unsigned short v;__asm{fnstcw v}return v;}
int wmain(int argc,wchar_t**argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
 require(argc==2,"owned immutable source argument");NativeCode code(argv[1]);auto cw=current_cw();auto mx=_mm_getcsr();
 using Words=uint32_t*(__cdecl*)(long*,long,long);using Clear=void(__cdecl*)(void*);using Ilog=unsigned(__cdecl*)(unsigned);using Compare=int(__cdecl*)(const void*,const void*);
 auto words=reinterpret_cast<Words>(code.address(0x548D00));auto ilog=reinterpret_cast<Ilog>(code.address(0x548CA0));auto compare=reinterpret_cast<Compare>(code.address(0x549580));auto clear=reinterpret_cast<Clear>(code.address(0x549450));auto staticClear=reinterpret_cast<Clear>(code.address(0x549360));auto destroy=reinterpret_cast<Clear>(code.address(0x549430));
 size_t wordCases=0,invalidCases=0,ilogCases=0,compareCases=0,clearCases=0,staticCases=0,bytes=0;std::vector<unsigned char> transcript;
 std::vector<std::vector<long>> fixtures={{1},{1,1},{2,1,2},{0,2,1,0,2},{32},{1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,32},{0,0,0},{1,1,1},{2,2,2,2,2}};
 uint32_t seed=0x43254958;for(unsigned sample=0;sample<128;sample++){std::vector<long> v={1,1};unsigned leaves=2+sample%127;while(v.size()<leaves){seed=seed*1664525u+1013904223u;size_t i=seed%v.size();if(v[i]>=31)continue;long depth=v[i]+1;v[i]=depth;v.push_back(depth);}for(size_t i=v.size();i>1;i--){seed=seed*1664525u+1013904223u;std::swap(v[i-1],v[seed%i]);}if(sample&1)for(size_t i=0;i<v.size();i+=3)v[i]=0;fixtures.push_back(v);}
 for(const auto& v:fixtures)for(bool sparse:{false,true}){
  reset();size_t used=static_cast<size_t>(std::count_if(v.begin(),v.end(),[](long n){return n>0;}));if(sparse&&!used)continue;std::vector<uint32_t> expected;bool valid=model(v,sparse,expected);Page input{v.size()*4};memcpy(input.data+32,v.data(),v.size()*4);input.protect(PAGE_READONLY);allowMalloc=true;mallocSize=(sparse?used:v.size())*4;
  auto actual=words(reinterpret_cast<long*>(input.data+32),static_cast<long>(v.size()),sparse?static_cast<long>(used):0);allowMalloc=false;auto pub=_make_words(const_cast<long*>(v.data()),static_cast<long>(v.size()),sparse?static_cast<long>(used):0);
  require(mallocCalls==1&&zeroCalls==1,"canonical allocation/stack zero calls");require((actual!=nullptr)==valid&&(pub!=nullptr)==valid,"independent tree validity");
  if(valid){require(actual==outputAllocation&&freeOrder.empty()&&expected.size()*4==mallocSize,"canonical output ownership");require(memcmp(actual,expected.data(),mallocSize)==0&&memcmp(actual,pub,mallocSize)==0,"native/public/independent canonical words");bytes+=mallocSize*2;auto p=reinterpret_cast<unsigned char*>(actual);transcript.insert(transcript.end(),p,p+mallocSize);std::set<uint32_t> distinct;size_t at=0;for(long length:v){if(!sparse||length){if(length)require(distinct.insert(reverse(actual[at],32)).second,"valid nonzero codes unique for native qsort");at++;}}}
  else{require(freeOrder.size()==1&&allocations[0]->freed,"overfull releases exact allocation");invalidCases++;}
  free(pub);require(memcmp(input.data+32,v.data(),v.size()*4)==0,"length input preserved");input.guards(32,v.size()*4);wordCases++;
 }
 reset();for(unsigned i=0;i<65536;i++){unsigned expected=0;for(unsigned j=0;j<32;j++)if(i&(1u<<j))expected=j+1;require(ilog(i)==expected,"unsigned ilog independent scan");ilogCases++;}for(unsigned bit=16;bit<32;bit++)for(unsigned v:{(1u<<bit)-1,1u<<bit,(1u<<bit)+1}){unsigned expected=0;for(unsigned j=0;j<32;j++)if(v&(1u<<j))expected=j+1;require(ilog(v)==expected,"unsigned ilog high boundaries");ilogCases++;}
 for(uint32_t a:{0u,1u,0x7FFFFFFFu,0x80000000u,0xFFFFFFFEu,0xFFFFFFFFu})for(uint32_t b:{0u,1u,0x7FFFFFFFu,0x80000000u,0xFFFFFFFEu,0xFFFFFFFFu}){auto p=&a,q=&b;require(compare(&p,&q)==(a>b?1:-1),"native unsigned comparator including authored equal=-1");compareCases++;}
 for(unsigned mask=0;mask<32;mask++){reset();auto record=add(44);memset(record->pointer(),0xA5,44);auto native=reinterpret_cast<codebook*>(record->pointer());auto pub=codebook{};memset(&pub,0xA5,44);std::vector<void*> expected;
  void** ptrs[]={reinterpret_cast<void**>(&native->valuelist),reinterpret_cast<void**>(&native->codelist),reinterpret_cast<void**>(&native->dec_index),reinterpret_cast<void**>(&native->dec_codelengths),reinterpret_cast<void**>(&native->dec_firsttable)};
  void** refs[]={reinterpret_cast<void**>(&pub.valuelist),reinterpret_cast<void**>(&pub.codelist),reinterpret_cast<void**>(&pub.dec_index),reinterpret_cast<void**>(&pub.dec_codelengths),reinterpret_cast<void**>(&pub.dec_firsttable)};
  for(unsigned i=0;i<5;i++){*ptrs[i]=nullptr;*refs[i]=nullptr;if(mask&(1u<<i)){*ptrs[i]=add(32)->pointer();*refs[i]=malloc(32);expected.push_back(*ptrs[i]);}}
  clear(native);vorbis_book_clear(&pub);require(freeOrder==expected&&zeroCalls==1&&memcmp(native,&pub,44)==0,"decoded clear full bytes/free order/public");clear(native);require(freeOrder==expected&&zeroCalls==2,"decoded repeated clear idempotent");clearCases++;bytes+=88;
 }
 for(unsigned owned=0;owned<2;owned++)for(unsigned mask=0;mask<16;mask++)for(bool destruction:{false,true}){
  reset();auto record=add(52);memset(record->pointer(),0xA5,52);auto b=reinterpret_cast<static_codebook*>(record->pointer());b->allocedp=owned;b->quantlist=nullptr;b->lengthlist=nullptr;b->nearest_tree=nullptr;b->thresh_tree=nullptr;b->pigeon_tree=reinterpret_cast<encode_aux_pigeonhole*>(add(36)->pointer());std::vector<void*> expected;
  if(mask&1){b->quantlist=reinterpret_cast<long*>(add(32)->pointer());expected.push_back(b->quantlist);}if(mask&2){b->lengthlist=reinterpret_cast<long*>(add(32)->pointer());expected.push_back(b->lengthlist);}
  if(mask&4){auto a=add(24);a->zeroBeforeFree=true;b->nearest_tree=reinterpret_cast<encode_aux_nearestmatch*>(a->pointer());auto t=b->nearest_tree;t->ptr0=reinterpret_cast<long*>(add(32)->pointer());t->ptr1=reinterpret_cast<long*>(add(32)->pointer());t->p=reinterpret_cast<long*>(add(32)->pointer());t->q=reinterpret_cast<long*>(add(32)->pointer());expected.insert(expected.end(),{t->ptr0,t->ptr1,t->p,t->q,t});}
  if(mask&8){auto a=add(16);a->zeroBeforeFree=true;b->thresh_tree=reinterpret_cast<encode_aux_threshmatch*>(a->pointer());auto t=b->thresh_tree;t->quantthresh=reinterpret_cast<float*>(add(32)->pointer());t->quantmap=reinterpret_cast<long*>(add(32)->pointer());expected.insert(expected.end(),{t->quantthresh,t->quantmap,t});}
  auto before=*b;if(!owned)expected.clear();if(owned&&destruction){record->zeroBeforeFree=true;expected.push_back(b);}auto operation=destruction?destroy:staticClear;operation(b);
  static_codebook zero{};require(freeOrder==expected&&zeroCalls==owned&&memcmp(b,owned?&zero:&before,52)==0,"static clear/destroy flag/full bytes/free order/zero before free");
  if(!destruction||!owned){operation(b);require(freeOrder==expected&&zeroCalls==owned,"static repeated clear/destroy idempotent");}
  for(auto& a:allocations)if(a->pointer()==before.pigeon_tree)require(!a->freed,"native/public pigeon pointer omitted from cleanup");staticCases++;bytes+=104;
 }
 reset();require(current_cw()==cw&&_mm_getcsr()==mx,"integer leaves preserve FPU profile");code.cookie.guards(32,4);
 printf("{\"status\":\"PASS_SCOPED_NATIVE_BOOK_SETUP_ORACLE\",\"wordCases\":%zu,\"invalidCases\":%zu,\"ilogCases\":%zu,\"compareCases\":%zu,\"clearCases\":%zu,\"staticCases\":%zu,\"comparedBytes\":%zu,\"canonicalSha256\":\"%s\",\"auditedInstructions\":297,\"scope\":\"Complete canonical words/public1.0/independent prefix interval tree, unsigned bitcount/comparator, guarded decoded and static clear/destroy/free order. Typed owned allocation/zero/free; private native cookie snapshot; actual CRT allocator/math/root/shared init/header/live timing/Unity/production/C3 excluded.\"}\n",wordCases,invalidCases,ilogCases,compareCases,clearCases,staticCases,bytes,sha256(transcript.data(),transcript.size()).c_str());return 0;
 }catch(const std::exception&e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}}
