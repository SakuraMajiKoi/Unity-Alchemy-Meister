#pragma once
// Tools-only private native oracle. Typed observation forwards actual native
// virtual calls and Windows APIs; no fake rewind/decode/ring implementation.
static OwnerCode472* code482=nullptr;
static const wchar_t* image482=nullptr;
static PublicInitialization471 public482;
static size_t epochs482=0,publications482=0,integerBytes482=0,compared482=0;
static std::vector<int> calls482;
struct Publication482 {int status;unsigned short cw;std::vector<unsigned char> bytes;};
static std::vector<Publication482> chunks482;
// Same owned safety preparation as frozen residue417/genuine467 oracle.
// A bridge constructed on main does not commit the worker's stack pages.
__declspec(noinline) static void prepareStack482(){volatile unsigned char*bytes=(volatile unsigned char*)_alloca(16384);for(int i=0;i<16384;i+=4096)bytes[i]=0;bytes[16383]=0;}
static volatile LONG phase482=0;
static LONG WINAPI fault482(EXCEPTION_POINTERS*p){
 unsigned native=0;uintptr_t at=(uintptr_t)p->ExceptionRecord->ExceptionAddress;
 if(code482)for(auto&r:code482->regions)if(at>=(uintptr_t)r.memory&&at-(uintptr_t)r.memory<r.size)native=r.start+(unsigned)(at-(uintptr_t)r.memory);
 fprintf(stderr,"FAIL:joined exception code=%08X native=%08X phase=%ld thread=%lu accessed=%08X\n",p->ExceptionRecord->ExceptionCode,native,phase482,GetCurrentThreadId(),p->ExceptionRecord->NumberParameters>1?(unsigned)p->ExceptionRecord->ExceptionInformation[1]:0);
 fflush(stderr);TerminateProcess(GetCurrentProcess(),3);return EXCEPTION_EXECUTE_HANDLER;
}
static void finish482(){
 if(!activeDecode472)return;
 GenuineStreamStats467 stats{};owned_decode_finish472(activeDecode472,&stats);
 compared482+=stats.comparedBytes;activeDecode472=nullptr;mirror472=nullptr;
 public482.clear();epochs482++;
}
static void prepareMirror482(){
 public482.init(*input471);
 auto*ni=(vorbis_info*)(owner471+0x25C0);auto*nc=(vorbis_comment*)(owner471+0x25E0);auto*nd=(vorbis_dsp_state*)(owner471+0x25F0);auto*nb=(vorbis_block*)(owner471+0x2660);
 require(get470(owner471,0x26E0)==public482.remaining&&activeCursor470->current==public482.position&&readCounts471==public482.reads,"joined public/native initialization read ownership");
 std::vector<unsigned char> graph;compared482+=compareInfo465(ni,&public482.info,graph)+compareComment465(nc,&public482.comment,graph)+graph466(nd,&public482.dsp,graph);
 cleanupExpected471=freeOrder;auto retired=retirement464(nd);auto*ci=(codec_setup_info*)ni->codec_setup;auto split=std::find(retired.begin(),retired.end(),ci->mode_param[0]);require(split!=retired.end(),"joined typed retirement boundary");
 cleanupExpected471.insert(cleanupExpected471.end(),retired.begin(),split);auto comments=commentRetirement465(nc);cleanupExpected471.insert(cleanupExpected471.end(),comments.begin(),comments.end());cleanupExpected471.insert(cleanupExpected471.end(),split,retired.end());
 mirror472=&public482;activeDecode472=owned_decode_create472(image482,nd,&public482.dsp,nb,&public482.block);
}
static void* __fastcall initialize482(void*root,void*,void*source,int index){
 require(root==owner471,"joined actual current initialization owner");finish482();
 codecEvents471.clear();readCounts471.clear();events470.clear();priorHasPcm471=get470(owner471,0x26D4);initialReleaseReady471=99;initialization471=true;
 void*result=code482->call<void*>(0x46D350,root,source,index);initialization471=false;
 require(initialReleaseReady471==0&&get470(owner471,0x26FC)==1,"joined initialization readiness before release");prepareMirror482();return result;
}
static int __fastcall decode482(void*root,void*){try{
 prepareStack482();phase482=10;require(root==owner471&&activeDecode472,"joined genuine decoder owner");calls482.push_back(1);require(chunks482.size()<10000,"bounded joined decoder progress");
 unsigned short context=cw436();int result=code482->call<int>(0x46D9F0,root);require(cw436()==context&&(result==0||result==1),"joined decode return/control context");
 require(get470(owner471,0x26E0)==public482.remaining&&activeCursor470->current==public482.position&&depth470==0,"joined decode resource cursor");
 Publication482 p{result,context,{}};
 if(result){size_t samples=0;auto*expected=owned_decode_publication472(activeDecode472,&samples);unsigned length=get470(root,0x26DC);require(length==samples*2&&length<=8192&&get470(root,0x26FC)==1,"joined complete genuine PCM extent");
  p.bytes.assign(owner471+0x408,owner471+0x408+length);
  for(size_t i=0;i<samples;i++){int x=IntegerOwner427::reference_convert(expected[i],context,false),y=IntegerOwner427::reference_convert(expected[i],context,true);require(x==y,"joined independent integer routes");short value=(short)std::max(-32768,std::min(32767,x));require(memcmp(p.bytes.data()+i*2,&value,2)==0,"joined public/native PCM sample");}
  publications482++;integerBytes482+=length;compared482+=length;
 }else require(get470(root,0x26FC)==0&&get470(root,0x26DC)==0,"joined genuine EOF clears graph");
 chunks482.push_back(std::move(p));return result;
 }catch(const std::exception&e){fprintf(stderr,"FAIL:joined decode:%s\n",e.what());fflush(stderr);ExitProcess(4);}
}
static void* __fastcall data482(void*root,void*){calls482.push_back(3);auto*p=code482->call<void*>(0x46CCC0,root);require(p==owner471+0x408,"actual joined native data getter");return p;}
static int __fastcall length482(void*root,void*){calls482.push_back(2);return code482->call<int>(0x46CCD0,root);}
static void __fastcall rewind482(void*root,void*){calls482.push_back(4);code482->call<void*>(0x46D910,root);}

struct Worker482;
static Worker482* worker482=nullptr;
struct Worker482 {
 alignas(8) unsigned char root[0x744]{};unsigned char*code=nullptr;void**imports=nullptr;HANDLE events[53]{},done=nullptr,thread=nullptr;DWORD id=0;unsigned dispatched=0,completed=0;bool pending=false;
 CRITICAL_SECTION* gate(){return(CRITICAL_SECTION*)(root+0x5D8);}LONG*counter(){return(LONG*)(root+0x710);}
 static void WINAPI leave(CRITICAL_SECTION*p){
  require(worker482&&p==worker482->gate()&&GetCurrentThreadId()==worker482->id&&worker482->pending,"actual worker same-bank exit ownership");
  require((cw436()&0x300)==0x200&&(_mm_getcsr()&~0x3Fu)==0x1F80,"real worker unforced53 context");
  LeaveCriticalSection(p);worker482->completed++;worker482->pending=false;require(SetEvent(worker482->done)!=0,"owned worker completion after native decrement/unlock");
 }
 Worker482(const wchar_t*image,Ring482::Code&ring,void*channel){
  worker482=this;auto bytes=read(image,32*1024*1024);auto&s=Spans476[1];require(sha(bytes.data(),bytes.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"&&s.entry==0x48A570&&sha(bytes.data()+s.raw,s.length)==s.sha,"joined audited native worker");
  code=(unsigned char*)VirtualAlloc(nullptr,4096,MEM_COMMIT|MEM_RESERVE,PAGE_READWRITE);imports=(void**)VirtualAlloc(nullptr,4096,MEM_COMMIT|MEM_RESERVE,PAGE_READWRITE);require(code&&imports,"joined private worker allocation");memcpy(code,bytes.data()+s.raw,s.length);
  auto kernel=GetModuleHandleW(L"kernel32.dll");for(size_t i=0;i<5;i++){imports[i]=strcmp(ImportNames476[i],"LeaveCriticalSection")==0?(void*)&leave:(void*)GetProcAddress(kernel,ImportNames476[i]);require(imports[i],"joined typed worker API");}
  for(auto&i:Iats476){uintptr_t p=(uintptr_t)&imports[i.index];memcpy(code+i.instruction-s.entry+i.offset,&p,4);}
  intptr_t delta=ring.memory+0x48B5D0-Ring482::Code::Start-(code+RefillCall476-s.entry+RefillOffset476+4);memcpy(code+RefillCall476-s.entry+RefillOffset476,&delta,4);
  DWORD old;require(VirtualProtect(code,4096,PAGE_EXECUTE_READ,&old)&&FlushInstructionCache(GetCurrentProcess(),code,s.length),"joined worker RX");
  done=CreateEventW(nullptr,FALSE,FALSE,nullptr);require(done,"joined completion event");for(int i=0;i<53;i++){events[i]=CreateEventW(nullptr,FALSE,FALSE,nullptr);require(events[i],"joined53 native events");memcpy(root+0x424+i*4,&events[i],4);}memcpy(root+0x5A4,&channel,4);for(int i=0;i<13;i++)InitializeCriticalSection((CRITICAL_SECTION*)(root+0x5D8+i*24));
 }
 void start(){thread=CreateThread(nullptr,0,(LPTHREAD_START_ROUTINE)code,root,CREATE_SUSPENDED,&id);require(thread&&ResumeThread(thread)!=DWORD(-1),"actual native worker starts after channel initialization");}
 void dispatch(int quarter){require(quarter>=0&&quarter<4&&!pending&&dispatched==completed,"joined event ownership");pending=true;dispatched++;require(SetEvent(events[quarter])&&WaitForSingleObject(done,30000)==WAIT_OBJECT_0&&completed==dispatched&&!pending,"bounded completed actual ring refill");}
 void stop(){require(thread&&SetEvent(events[52])&&WaitForSingleObject(thread,30000)==WAIT_OBJECT_0,"joined worker stop before retirement");DWORD exit=1;require(GetExitCodeThread(thread,&exit)&&exit==0,"joined actual worker return");CloseHandle(thread);thread=nullptr;}
 ~Worker482(){require(!thread&&!pending&&completed==dispatched,"joined worker logically stopped");for(int i=0;i<13;i++)DeleteCriticalSection((CRITICAL_SECTION*)(root+0x5D8+i*24));for(auto event:events)CloseHandle(event);CloseHandle(done);VirtualFree(code,0,MEM_RELEASE);VirtualFree(imports,0,MEM_RELEASE);worker482=nullptr;}
};
struct Buffer482{void**table;std::vector<unsigned char>ring;bool locked=false;unsigned offset=0,count=0;};
static HRESULT __stdcall lock482(Buffer482*b,DWORD offset,DWORD count,void**first,DWORD*n,void**second,DWORD*m,DWORD flags){require(!b->locked&&!flags&&offset<=b->ring.size()&&count<=b->ring.size()-offset,"joined contiguous ring lock");calls482.insert(calls482.end(),{10,(int)offset,(int)count});b->locked=true;b->offset=offset;b->count=count;*first=b->ring.data()+offset;*n=count;*second=nullptr;*m=0;return 0;}
static HRESULT __stdcall unlock482(Buffer482*b,void*first,DWORD n,void*second,DWORD m){require(b->locked&&first==b->ring.data()+b->offset&&n==b->count&&!second&&!m,"joined actual unlock identity");b->locked=false;calls482.push_back(11);return 0;}
static HRESULT __stdcall play482(Buffer482*,DWORD a,DWORD b,DWORD flags){require(!a&&!b&&flags==1,"joined native Play");calls482.push_back(12);return 0;}
static HRESULT __stdcall stop482(Buffer482*){calls482.push_back(13);return 0;}
static HRESULT __stdcall position482(Buffer482*,DWORD at){require(at==0,"joined native position");calls482.push_back(14);return 0;}
static void integers482(const std::vector<int>&values){printf("[");for(size_t i=0;i<values.size();i++)printf("%s%d",i?",":"",values[i]);printf("]");}
static void hex482(const std::vector<unsigned char>&values){printf("\"");for(auto b:values)printf("%02X",b);printf("\"");}

int wmain(int argc,wchar_t**argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(fault482);try{
 require(argc==6,"joined immutable image and four owned fixtures");image482=argv[1];
 HeaderCode460 header(argv[1]);OuterCode465 outer(argv[1],header);TrigCode trig(argv[1]);Mdct464::MdctConstructionCode math(argv[1]);Window464::WindowConstructionCode window(argv[1]);FloorCode446 floor(argv[1]);ResidueCode448 residue(argv[1]);math464=&math;window464=&window;floor464=&floor;residue464=&residue;Mdct464::activeMath=&math;Mdct464::activeTrig=Window464::activeTrig=&trig;SharedCode464 shared(argv[1],header);ClearCode462 clear(argv[1],floor,residue);header471=&header;outer471=&outer;shared471=&shared;clear471=&clear;block471=owned_block_create471(argv[1]);Code469 ogg(argv[1]);ogg471=&ogg;IntegerOwner427::Code conversion(argv[1]);OwnerCode472 code(argv[1],ogg,conversion.entry);code482=&code;Ring482::Code ringCode(argv[1]);
 require(IsProcessorFeaturePresent(PF_XMMI64_INSTRUCTIONS_AVAILABLE)==1,"joined host feature1 profile");
 size_t cases=0,actions=0,notifications=0;bool comma=false;printf("{\"rows\":[");
 for(int fixture=2;fixture<6;fixture++)for(int precision:{24,53})for(int flag:{0,1})for(int loop:{0,1}){
  auto encoded=read(argv[fixture],65536);auto packets=packets466(argv[fixture]);vorbis_info vi{};vorbis_comment vc{};vorbis_info_init(&vi);vorbis_comment_init(&vc);for(int i=0;i<3;i++){auto p=packets[i].metadata;p.packet=packets[i].bytes.data();require(vorbis_synthesis_headerin(&vi,&vc,&p)==0,"joined safe fixture headers");}preflight466(vi);sharedModel471=model466((codec_setup_info*)vi.codec_setup,vi.channels);vorbis_comment_clear(&vc);vorbis_info_clear(&vi);
  Profile436 profile(precision);header.root.math.initialize(1,0,1);residue.math.initialize(1,0,1);require(conversion.initialize(flag?2:1)==(unsigned)flag,"joined explicit conversion profile");reset();journal464.clear();allocBytes460.clear();nullFrees460.clear();callocCalls460=mallocCalls460=memsetCalls460=0;floor0Probe460=false;zero462=nullFree462=0;Ogg471::records469.clear();Ogg471::events469.clear();codecEvents471.clear();events470.clear();readCounts471.clear();depth470=0;activeDecode472=nullptr;mirror472=nullptr;pageBytes472=packetBytes472=0;
  auto*allocation=add(0x270C);owner471=(unsigned char*)allocation->pointer();Record469 source(0x434+3*40);Cursor470 cursor;activeCursor470=&cursor;activeSource470=(unsigned char*)source.data();activeIndex470=2;auto*record=record470();put470(record,0x424,(unsigned)(uintptr_t)&cursor);put470(record,0x428,0);put470(record,0x42C,0);put470(record,0x430,(unsigned)encoded.size());auto*cursorGate=(CRITICAL_SECTION*)(record+0x434);InitializeCriticalSection(cursorGate);input471=&encoded;Ogg471::syncRoot469=owner471+0x240C;Ogg471::streamRoot469=owner471+0x2428;require(code.call<void*>(0x46D840,owner471)==owner471,"joined actual codec constructor");initialize482(owner471,nullptr,source.data(),2);
  void*vt[21];for(auto&p:vt)p=(void*)&trap470;vt[11]=(void*)&lock482;vt[12]=(void*)&play482;vt[13]=(void*)&position482;vt[18]=(void*)&stop482;vt[19]=(void*)&unlock482;Buffer482 buffer{vt,std::vector<unsigned char>(65536,0xCC)};
  std::vector<unsigned char>storage(0x2480+64,0xCD);auto*root=storage.data()+32;Worker482 worker(argv[1],ringCode,root);unsigned eventIds[4]={0,1,2,3};require(ringCode.invoke<void*>(0x48B400,root,&buffer,0,eventIds,worker.gate(),worker.counter())==root,"joined actual buffer constructor");put470(root,0x40C,(unsigned)(uintptr_t)&buffer);put470(root,0x247C,(unsigned)(uintptr_t)owner471);put470(root,0x444,65536);put470(root,0x2454,16);for(unsigned i=0;i<4;i++)put470(root,0x424+i*8,i*16384);worker.start();
  for(int action=0;action<10;action++){
   if(action>0&&action<9&&!get470(root,0x2460))break;
   calls482.clear();chunks482.clear();int status=1,op=action==0?1:action==9?0:2,arg=op==1?loop:(action-1)%4;
   phase482=op;if(op==1)status=ringCode.invoke<int>(0x48BD20,root,loop);else if(op==0)status=ringCode.invoke<int>(0x48B500,root);else{worker.dispatch(arg);notifications++;}
   require(!buffer.locked,"joined buffer unlock before publication");for(size_t i=0;i<32;i++)require(storage[i]==0xCD&&storage[storage.size()-1-i]==0xCD,"joined buffer owner guards");
   printf("%s{\"caseId\":%zu,\"action\":%d,\"op\":%d,\"arg\":%d,\"fixture\":%d,\"initial\":%d,\"flag\":%d,\"loop\":%d,\"status\":%d,\"ring\":",comma?",":"",cases,action,op,arg,fixture-2,precision,flag,loop,status);comma=true;hex482(buffer.ring);printf(",\"state\":");std::vector<int>state;for(int offset:{0x244C,0x2450,0x2458,0x245C,0x2460,0x2464,0x2468,0x246C,0x2470})state.push_back((int)get470(root,offset));state.push_back(*worker.counter());integers482(state);printf(",\"calls\":");integers482(calls482);printf(",\"chunks\":[");for(size_t i=0;i<chunks482.size();i++){auto&p=chunks482[i];printf("%s{\"status\":%d,\"cw\":%u,\"data\":",i?",":"",p.status,p.cw);hex482(p.bytes);printf("}");}printf("]}");actions++;
  }
  worker.stop();ringCode.invoke<int>(0x48B500,root);code.call<void>(0x46D970,owner471);finish482();require(!cursor.open&&!allocation->freed,"joined actual codec closes resource; caller root remains caller owned");for(auto&q:allocations){q->page->guards(32,q->size);if(q.get()!=allocation)require(q->freed,"joined populated codec retirement");}for(auto&q:Ogg471::records469){q->guards();require(!q->alive,"joined sync/stream retirement");}source.guards();DeleteCriticalSection(cursorGate);require(cw436()==profile.cw,"joined main precision unchanged");cases++;
 }
 owned_block_destroy471(block471);reset();printf("],\"status\":\"PASS_SCOPED_NATIVE_JOINED_RING_CODEC_WORKER\",\"cases\":%zu,\"actions\":%zu,\"notifications\":%zu,\"epochs\":%zu,\"publications\":%zu,\"integerBytes\":%zu,\"comparedBytes\":%zu}\n",cases,actions,notifications,epochs482,publications482,integerBytes482,compared482);return 0;
 }catch(const std::exception&e){fprintf(stderr,"FAIL:%s\n",e.what());return 1;}}
