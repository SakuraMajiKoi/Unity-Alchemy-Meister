#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#include <bcrypt.h>
#include <cstdio>
#include <cstring>
#include <fstream>
#include <vector>
#include <string>
#include <map>
#include "audit480.h"
static_assert(sizeof(void*)==4,"native x86 ABI only");
static void need(bool yes,const char* why){if(!yes){fprintf(stderr,"FAIL:%s\n",why);ExitProcess(4);}}
static LONG WINAPI quiet(EXCEPTION_POINTERS*){ExitProcess(5);return EXCEPTION_EXECUTE_HANDLER;}
static EXCEPTION_DISPOSITION __cdecl handler(EXCEPTION_RECORD*,void*,CONTEXT*,void*){ExitProcess(6);return ExceptionContinueSearch;}
static std::string sha(const unsigned char* data,size_t size){BCRYPT_ALG_HANDLE a=nullptr;BCRYPT_HASH_HANDLE h=nullptr;DWORD n=0,z=0;need(BCryptOpenAlgorithmProvider(&a,BCRYPT_SHA256_ALGORITHM,nullptr,0)==0,"hash provider");need(BCryptGetProperty(a,BCRYPT_OBJECT_LENGTH,(PUCHAR)&n,4,&z,0)==0,"hash object");std::vector<unsigned char> object(n);unsigned char bytes[32];need(BCryptCreateHash(a,&h,object.data(),n,nullptr,0,0)==0&&BCryptHashData(h,(PUCHAR)data,(ULONG)size,0)==0&&BCryptFinishHash(h,bytes,32,0)==0,"hash");BCryptDestroyHash(h);BCryptCloseAlgorithmProvider(a,0);std::string s;for(auto b:bytes){char t[3];sprintf_s(t,"%02X",b);s+=t;}return s;}
static uint32_t get(const unsigned char*p,size_t at){uint32_t x;memcpy(&x,p+at,4);return x;}
static void put(unsigned char*p,size_t at,uint32_t x){memcpy(p+at,&x,4);}
static uintptr_t chain(){uintptr_t x;
 __asm { mov eax,fs:[0]
         mov x,eax }
 return x;}
static std::vector<int> calls;
static unsigned cookieValue;
static void __fastcall cookie(unsigned value){need(value==cookieValue,"actual native cookie relation");}
static void* __cdecl copy(void*d,const void*s,size_t n){need(n<=8192,"bounded native copy");if(n)memcpy(d,s,n);return d;}
static void* __cdecl move(void*d,const void*s,size_t n){need(n<=8192,"bounded native move");if(n)memmove(d,s,n);return d;}
static void* __cdecl fill(void*d,int value,size_t n){need(n<=8192,"bounded native fill");if(n)memset(d,value,n);return d;}
static int __cdecl diagnostic(char*,const char*,...){need(false,"unassessed native diagnostic capability");return 0;}
static void __fastcall diagnosticOwner(void*,void*,const char*){need(false,"unassessed native diagnostic owner");}
static char* __fastcall error(void*,void*,int){need(false,"unassessed native HRESULT mapper");return nullptr;}
static void __cdecl unreachable(){need(false,"unassessed virtual method");}
struct Code{
 unsigned char* memory=nullptr;unsigned char* identities=nullptr;std::map<unsigned,void*> globals;
 static constexpr unsigned Start=0x4034C0,End=0x48C0C4;
 Code(const wchar_t* path){std::ifstream input(path,std::ios::binary);std::vector<unsigned char> data((std::istreambuf_iterator<char>(input)),{});need(sha(data.data(),data.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","immutable image");need(CookieRaw480+4<=data.size()&&sha(data.data()+CookieRaw480,4)==CookieHash480,"cookie identity");memcpy(&cookieValue,data.data()+CookieRaw480,4);
 memory=(unsigned char*)VirtualAlloc(nullptr,End-Start,MEM_COMMIT|MEM_RESERVE,PAGE_READWRITE);identities=(unsigned char*)VirtualAlloc(nullptr,4096,MEM_COMMIT|MEM_RESERVE,PAGE_NOACCESS);need(memory&&identities,"private code/opaque identities");memset(memory,0xCC,End-Start);
 for(auto&s:Spans480){need(s.raw+s.length<=data.size()&&sha(data.data()+s.raw,s.length)==s.sha,"audited native span");memcpy(memory+s.start-Start,data.data()+s.raw,s.length);}
 auto kernel=GetModuleHandleW(L"kernel32.dll");globals[0x5C6750]=&cookieValue;
 for(auto q:std::initializer_list<std::pair<unsigned,const char*>>{{0x574078,"EnterCriticalSection"},{0x57407C,"LeaveCriticalSection"},{0x5740B0,"InterlockedDecrement"},{0x5740B4,"InterlockedIncrement"}}){auto cell=(void**)VirtualAlloc(nullptr,4096,MEM_COMMIT|MEM_RESERVE,PAGE_READWRITE);need(cell!=nullptr,"owned IAT");*cell=(void*)GetProcAddress(kernel,q.second);need(*cell!=nullptr,"Windows typed import");globals[q.first]=cell;}
 auto fmt=(void**)VirtualAlloc(nullptr,4096,MEM_COMMIT|MEM_RESERVE,PAGE_READWRITE);need(fmt!=nullptr,"owned diagnostic IAT");*fmt=(void*)&diagnostic;globals[0x574320]=fmt;
 for(auto&i:GlobalsRows480){uintptr_t p=(uintptr_t)globals.at(i.target);memcpy(memory+i.instruction-Start+i.offset,&p,4);}
 std::map<unsigned,void*> external{{0x556EAE,(void*)&cookie},{0x556EF0,(void*)&copy},{0x557260,(void*)&move},{0x556A50,(void*)&fill},{0x4034E0,(void*)&diagnosticOwner},{0x48C120,(void*)&error},{0x47D3D0,(void*)&diagnostic}};
 for(auto&i:CallsRows480){void* target=i.target>=Start&&i.target<End?(void*)(memory+i.target-Start):external.at(i.target);intptr_t delta=(unsigned char*)target-(memory+i.instruction-Start+i.offset+4);memcpy(memory+i.instruction-Start+i.offset,&delta,4);}
 std::map<unsigned,uintptr_t> literal;
 for(auto&i:LiteralsRows480){if(!literal.count(i.target))literal[i.target]=(i.target==0x5728A8||i.target==0x572AF8)?(uintptr_t)&handler:(uintptr_t)(identities+literal.size()*16);auto p=literal.at(i.target);memcpy(memory+i.instruction-Start+i.offset,&p,4);}
 DWORD old;need(VirtualProtect(memory,End-Start,PAGE_EXECUTE_READ,&old)&&FlushInstructionCache(GetCurrentProcess(),memory,End-Start),"RX native ring family");}
 template<class R,class... A>R invoke(unsigned address,void* self,A...args){using F=R(__thiscall*)(void*,A...);return ((F)(memory+address-Start))(self,args...);}
 ~Code(){VirtualFree(memory,0,MEM_RELEASE);VirtualFree(identities,0,MEM_RELEASE);for(auto&q:globals)if(q.first!=0x5C6750)VirtualFree(q.second,0,MEM_RELEASE);}
};
struct Chunk{int status;std::vector<unsigned char> data;};
struct Decoder{void** table;std::vector<Chunk> chunks;int next=0,rewinds=0;std::vector<unsigned char> data;};
static int __fastcall decode(Decoder*d,void*){need(calls.size()<10000,"bounded scripted decoder progress");calls.push_back(1);if(d->next==(int)d->chunks.size()){d->data.clear();return 0;}auto&c=d->chunks[d->next++];d->data=c.data;return c.status;}
static int __fastcall length(Decoder*d,void*){calls.push_back(2);return(int)d->data.size();}
static void* __fastcall bytes(Decoder*d,void*){calls.push_back(3);return d->data.data();}
static void __fastcall ownedRewind480(Decoder*d,void*){calls.push_back(4);d->next=0;d->rewinds++;}
struct Buffer{void** table;std::vector<unsigned char> ring;bool locked=false;unsigned offset=0,count=0;};
static HRESULT __stdcall lock(Buffer*b,DWORD offset,DWORD count,void**first,DWORD*n,void**second,DWORD*m,DWORD flags){need(!b->locked&&flags==0&&offset<=b->ring.size()&&count<=b->ring.size()-offset,"owned contiguous native lock capability");calls.insert(calls.end(),{10,(int)offset,(int)count});b->locked=true;b->offset=offset;b->count=count;*first=b->ring.data()+offset;*n=count;*second=nullptr;*m=0;return 0;}
static HRESULT __stdcall unlock(Buffer*b,void*first,DWORD n,void*second,DWORD m){need(b->locked&&first==b->ring.data()+b->offset&&n==b->count&&!second&&m==0,"owned unlock identity");calls.push_back(11);b->locked=false;return 0;}
static HRESULT __stdcall play(Buffer*,DWORD a,DWORD c,DWORD flags){need(a==0&&c==0&&flags==1,"native looping Play arguments");calls.push_back(12);return 0;}
static HRESULT __stdcall stop(Buffer*){calls.push_back(13);return 0;}
static HRESULT __stdcall position(Buffer*,DWORD offset){need(offset==0,"native position-zero");calls.push_back(14);return 0;}
static HRESULT __stdcall restore(Buffer*){need(false,"healthy fixture unexpectedly restores");return 0;}
static int integer(std::ifstream&f){int x;need((bool)f.read((char*)&x,4),"complete fixture integer");return x;}
static void array(const std::vector<int>&values){printf("[");for(size_t i=0;i<values.size();i++)printf("%s%d",i?",":"",values[i]);printf("]");}
int wmain(int argc,wchar_t**argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(quiet);need(argc==3,"immutable image and owned fixture arguments");Code code(argv[1]);std::ifstream fixture(argv[2],std::ios::binary);need(integer(fixture)==0x48052494&&integer(fixture)==1,"owned fixture version");int count=integer(fixture);need(count==12,"bounded ring cases");void* decoderTable[6];for(auto&p:decoderTable)p=(void*)&unreachable;decoderTable[2]=(void*)&decode;decoderTable[3]=(void*)&bytes;decoderTable[4]=(void*)&length;decoderTable[5]=(void*)&ownedRewind480;void* bufferTable[21];for(auto&p:bufferTable)p=(void*)&unreachable;bufferTable[11]=(void*)&lock;bufferTable[12]=(void*)&play;bufferTable[13]=(void*)&position;bufferTable[18]=(void*)&stop;bufferTable[19]=(void*)&unlock;bufferTable[20]=(void*)&restore;bool comma=false;printf("[");
 for(int c=0;c<count;c++){int bits=integer(fixture),size=integer(fixture),chunks=integer(fixture);need((bits==8||bits==16)&&size==16&&chunks>0&&chunks<=3,"owned fixture capability");Decoder decoder{decoderTable};for(int i=0;i<chunks;i++){int status=integer(fixture),n=integer(fixture);need((status==0||status==1)&&n>=0&&n<=32,"owned chunk capability");Chunk q{status,std::vector<unsigned char>(n)};if(n)need((bool)fixture.read((char*)q.data.data(),n),"complete owned chunk");decoder.chunks.push_back(std::move(q));}int actions=integer(fixture);need(actions==17,"bounded ring actions");Buffer buffer{bufferTable,std::vector<unsigned char>(size,0xCC)};std::vector<unsigned char> storage(0x2480+64,0xCD);auto root=storage.data()+32;CRITICAL_SECTION gate;InitializeCriticalSection(&gate);LONG counter=0;unsigned values[4]={10,11,12,13};auto before=chain();need(code.invoke<void*>(0x48B400,root,&buffer,2,values,&gate,&counter)==root&&chain()==before,"actual constructor and nested SEH chain restored");put(root,0x40C,(unsigned)(uintptr_t)&buffer);put(root,0x247C,(unsigned)(uintptr_t)&decoder);put(root,0x444,size);put(root,0x2454,bits);for(unsigned i=0;i<4;i++)put(root,0x424+i*8,i*size/4);
  for(int j=0;j<actions;j++){int op=integer(fixture),arg=integer(fixture),status=1;calls.clear();switch(op){case 0:status=code.invoke<int>(0x48B500,root);break;case 1:status=code.invoke<int>(0x48BD20,root,arg);break;case 2:need(arg>=0&&arg<4,"native quarter capability");status=code.invoke<int>(0x48B5D0,root,arg);break;case 3:put(root,0x2464,1);status=code.invoke<int>(0x48BD20,root,(int)get(root,0x2450));break;case 4:put(root,0x246C,arg);break;case 5:InterlockedIncrement(&counter);break;default:need(false,"unknown fixture action");}need(!buffer.locked&&chain()==before,"native action releases lock and restores SEH chain");for(size_t i=0;i<32;i++)need(storage[i]==0xCD&&storage[storage.size()-1-i]==0xCD,"native root guards");printf("%s{\"caseId\":%d,\"action\":%d,\"status\":%d,\"ring\":\"",comma?",":"",c,j,status);comma=true;for(auto b:buffer.ring)printf("%02X",b);printf("\",\"state\":");std::vector<int>state;for(auto offset:{0x244C,0x2450,0x2458,0x245C,0x2460,0x2464,0x2468,0x246C,0x2470})state.push_back((int)get(root,offset));state.push_back(counter);array(state);printf(",\"decoder\":");array({decoder.next,decoder.rewinds});printf(",\"calls\":");array(calls);printf("}");}
  DeleteCriticalSection(&gate);
 }need(fixture.peek()==EOF,"fixture trailing bytes rejected");printf("]\n");return 0;}

