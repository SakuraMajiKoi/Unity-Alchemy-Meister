// Native unpack includes actual CRT control/frexp/set-exponent instructions.
#define NOMINMAX
#include "trunc425_helpers.h"
#include "float_audit434.h"
#include <memory>
#include <algorithm>
extern "C" {float _float32_unpack(long);}
static void __cdecl unproved_math(){fputs("FAIL: excluded native math exception/special route\n",stderr);fflush(stderr);TerminateProcess(GetCurrentProcess(),5);}
struct FloatCode{
 std::vector<std::unique_ptr<Page>> pages,constants;
 explicit FloatCode(const wchar_t* path){
  std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(f.good(),"immutable float source");auto n=f.tellg();require(n>0&&n<64*1024*1024,"bounded image");std::vector<unsigned char>b(static_cast<size_t>(n));f.seekg(0);f.read(reinterpret_cast<char*>(b.data()),n);require(f.good()&&sha256(b.data(),b.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","original float image identity");
  for(auto s:FloatSpans){require(s.raw+s.length<=b.size()&&s.length<=4096&&sha256(b.data()+s.raw,s.length)==s.hash,"complete audited float function");pages.emplace_back(new Page(s.length));memcpy(pages.back()->data,b.data()+s.raw,s.length);}
  for(auto s:FloatConstants){require(s.raw+s.length<=b.size()&&s.length<=16&&sha256(b.data()+s.raw,s.length)==s.hash,"readonly CRT constant");constants.emplace_back(new Page(s.length));memcpy(constants.back()->data+32,b.data()+s.raw,s.length);constants.back()->protect(PAGE_READONLY);}
  for(auto c:FloatCalls){auto p=address(c.instruction);uint32_t old;memcpy(&old,p+c.displacement,4);require(p[0]==0xE8&&c.displacement==1&&c.instruction+5+old==c.target,"exact float call operand");void* target=reinterpret_cast<void*>(unproved_math);for(auto s:FloatSpans)if(c.target==s.start)target=address(c.target);uint32_t delta=static_cast<uint32_t>(reinterpret_cast<uintptr_t>(target)-reinterpret_cast<uintptr_t>(p+5));memcpy(p+1,&delta,4);}
  for(auto r:FloatReads){auto p=address(r.instruction);uint32_t old;memcpy(&old,p+r.displacement,4);require(old==r.address,"exact float readonly operand");void* replacement=nullptr;for(size_t i=0;i<constants.size();i++)if(FloatConstants[i].start==r.address)replacement=constants[i]->data+32;require(replacement!=nullptr,"all float globals owned");memcpy(p+r.displacement,&replacement,4);}
  for(auto& p:pages){p->protect(PAGE_EXECUTE_READ);require(FlushInstructionCache(GetCurrentProcess(),p->data,p->size)!=0,"private float code publication");}
 }
 unsigned char* address(unsigned v){for(size_t i=0;i<pages.size();i++){auto s=FloatSpans[i];if(v>=s.start&&v-s.start<s.length)return pages[i]->data+v-s.start;}throw std::runtime_error("unproved float target");}
};
static uint32_t raw(float v){uint32_t out;memcpy(&out,&v,4);return out;}
// Integer-only exact rational-to-binary32 round-to-nearest/ties-even model.
static uint32_t unpack_model(uint32_t packed){uint32_t sign=packed&0x80000000u,mant=packed&0x1FFFFFu;if(!mant)return sign;int exp=static_cast<int>((packed>>21)&1023),lead=0;for(unsigned i=0;i<21;i++)if(mant&(1u<<i))lead=static_cast<int>(i);int unbiased=lead+exp-788;if(unbiased>127)return sign|0x7F800000u;if(unbiased>=-126)return sign|(static_cast<uint32_t>(unbiased+127)<<23)|((mant<<(23-lead))&0x7FFFFFu);
 int shift=exp-639;uint32_t fraction=0;if(shift>=0)fraction=mant<<shift;else{unsigned bits=static_cast<unsigned>(-shift);if(bits<32){fraction=mant>>bits;uint32_t remainder=mant&((1u<<bits)-1),half=1u<<(bits-1);if(remainder>half||(remainder==half&&(fraction&1)))fraction++;}}return sign|fraction;
}
struct Profile{__declspec(align(16)) unsigned char saved[512];unsigned short cw;explicit Profile(int bits):cw(bits==24?0x007F:bits==53?0x027F:0x037F){auto p=saved;unsigned mx=0x1F80;auto control=cw;
 __asm{
  mov eax,p
  fxsave [eax]
  fninit
  fldcw control
  ldmxcsr mx
 }
 }~Profile(){auto p=saved;
 __asm{
  mov eax,p
  fxrstor [eax]
 }
 }};
static unsigned short current_cw(){unsigned short v;__asm{fnstcw v}return v;}
int wmain(int argc,wchar_t**argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
 require(argc==2,"immutable float argument");FloatCode code(argv[1]);using Unpack=float(__cdecl*)(long);using Frexp=double(__cdecl*)(double,int*);using Setexp=double(__cdecl*)(double,int);auto unpack=reinterpret_cast<Unpack>(code.address(0x548CC0));auto frexpNative=reinterpret_cast<Frexp>(code.address(0x569537));auto setexp=reinterpret_cast<Setexp>(code.address(0x5694A4));
 std::vector<uint32_t> cases;for(unsigned exp=0;exp<1024;exp++)for(unsigned mant:{0u,1u,2u,3u,0xFFFFFu,0x100000u,0x1FFFFFu})for(unsigned sign:{0u,0x80000000u})cases.push_back(sign|(exp<<21)|mant);
 uint32_t seed=0x434548CC;for(unsigned i=0;i<65536;i++){seed=seed*1664525u+1013904223u;cases.push_back(seed);}size_t comparisons=0,frexpCases=0;std::string hashes;
 for(int bits:{24,53,64}){Profile profile(bits);std::vector<uint32_t> outputs;outputs.reserve(cases.size());for(auto packed:cases){auto actual=raw(unpack(static_cast<long>(packed))),candidate=raw(_float32_unpack(static_cast<long>(packed))),expected=unpack_model(packed);if(actual!=expected||candidate!=expected)fprintf(stderr,"Mismatch bits=%d packed=%08X native=%08X public=%08X integer=%08X\n",bits,packed,actual,candidate,expected);require(actual==expected&&candidate==expected,"native/public/integer-only unpack bits");require(current_cw()==profile.cw&&(_mm_getcsr()&~0x3Fu)==0x1F80,"unpack restores caller CW/MXCSR controls");outputs.push_back(actual);comparisons+=2;}
  for(int value:{-2097151,-1048576,-3,-2,-1,1,2,3,1048576,2097151}){Page expPage{4};auto output=reinterpret_cast<int*>(expPage.data+32);*output=0x43434343;double input=static_cast<double>(value);int lead=0;unsigned magnitude=static_cast<unsigned>(value<0?-value:value);for(unsigned i=0;i<21;i++)if(magnitude&(1u<<i))lead=static_cast<int>(i);int expected=lead+1;double fraction=frexpNative(input,output);uint64_t original;memcpy(&original,&input,8);uint64_t fractionBits=(original&0x800FFFFFFFFFFFFFull)|(uint64_t(1022)<<52);double expectedFraction;memcpy(&expectedFraction,&fractionBits,8);require(*output==expected&&memcmp(&fraction,&expectedFraction,8)==0,"native frexp mantissa/exponent independent bits");double restored=setexp(fraction,expected);require(memcmp(&restored,&input,8)==0,"native set exponent exact restoration");expPage.guards(32,4);frexpCases++;}
  if(!hashes.empty())hashes+=",";hashes+="{\"bits\":"+std::to_string(bits)+",\"sha256\":\""+sha256(reinterpret_cast<const unsigned char*>(outputs.data()),outputs.size()*4)+"\"}";
 }
 for(size_t i=0;i<code.constants.size();i++)code.constants[i]->guards(32,FloatConstants[i].length);
 printf("{\"status\":\"PASS_SCOPED_NATIVE_FLOAT_UNPACK_ORACLE\",\"inputs\":%zu,\"comparisons\":%zu,\"frexpCases\":%zu,\"auditedInstructions\":%u,\"rows\":[%s],\"scope\":\"Encoded finite integer mantissa and authored exponent domain, including binary32 underflow/overflow and signed zero, actual native ldexp/control/frexp/setexp under nearest24/53/64; public1.0 plus independent integer rational-to-binary32 model. Native CRT special/error routes trap; no unquantize/quantvals/power/header/shared setup/live context/audio/Unity/production/C3.\"}\n",cases.size(),comparisons,frexpCases,FloatAuditedInstructions,hashes.c_str());return 0;
 }catch(const std::exception&e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}}
