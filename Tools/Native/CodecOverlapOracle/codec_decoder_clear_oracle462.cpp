// Guarded decoder teardown contracts; constructed graphs remain separate.
#include "large440_root_helpers.h"
#include "decoder_clear_audit462.h"
#define class public_class462
extern "C" {
#include "codec_internal.h"
#include "backends.h"
#include "mdct.h"
#include "smallft.h"
#include "bitrate.h"
}
#undef class
static_assert(sizeof(mdct_lookup)==20&&sizeof(drft_lookup)==12&&sizeof(oggpack_buffer)==20&&sizeof(bitrate_manager_state)==104,"native leaf record sizes");
static_assert(sizeof(vorbis_dsp_state)==112&&sizeof(backend_lookup_state)==184,"native DSP/backend sizes");
static_assert(offsetof(vorbis_dsp_state,backend_state)==104&&offsetof(backend_lookup_state,bms)==80,"native nested clear owners");
static size_t nullFree462=0,zero462=0;
static void __cdecl free462(void*p){if(!p){nullFree462++;return;}owned_free(p);}
static void* __cdecl memset462(void*p,int value,size_t n){
 reject(value==0&&(n==104||n==112),"decoder exact zero extent");bool found=false;uintptr_t at=(uintptr_t)p;
 for(auto&a:allocations){uintptr_t base=(uintptr_t)a->pointer();if(!a->freed&&at>=base&&at+n<=base+a->size)found=true;}
 reject(found,"decoder zero belongs to live arena range");zero462++;return memset(p,value,n);
}
static void __cdecl unsupported462(void*){reject(false,"excluded decoder graph callback/encoding owner reached");}
struct ClearCode462{
 struct Region{unsigned start;size_t length;std::unique_ptr<Page>page;};std::vector<Region>regions;Page registry{256};std::vector<std::string>hashes;
 unsigned char* address(unsigned v){for(auto&r:regions)if(v>=r.start&&v-r.start<r.length)return r.page->data+v-r.start;throw std::runtime_error("unbound clear address");}
 explicit ClearCode462(const wchar_t*path){
  const unsigned starts[]={0x5479D0,0x550470,0x550BA0,0x54F840,0x56E800};const size_t lengths[]={0x23D,62,214,56,38};
  for(unsigned i=0;i<5;i++)regions.push_back({starts[i],lengths[i],std::unique_ptr<Page>(new Page(lengths[i]))});
  std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);auto n=f.tellg();require(n>0&&n<64*1024*1024,"clear image bound");std::vector<unsigned char>b((size_t)n);f.seekg(0);f.read((char*)b.data(),n);require(f.good()&&sha256(b.data(),b.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","clear immutable image identity");
  for(auto s:ClearSpans462){require(s.raw+s.length<=b.size()&&sha256(b.data()+s.raw,s.length)==s.hash,"clear complete span identity");memcpy(address(s.start),b.data()+s.raw,s.length);}
  memset(registry.data,0,256); // Only empty DSP backend is eligible here.
  for(unsigned i=0;i<5;i++){void*desc=registry.data+32+i*32;memcpy(registry.data+i*4,&desc,4);void*trap=(void*)unsupported462;memcpy((unsigned char*)desc+16,&trap,4);}
  for(auto g:ClearGlobals462){auto p=address(g.instruction);unsigned old;memcpy(&old,p+g.displacement,4);require(old==g.address,"clear registry operand identity");void*table=registry.data+(g.address==0x5BFDD0?0:8);require(g.address==0x5BFDD0||g.address==0x5BFDD8,"clear known registries");memcpy(p+g.displacement,&table,4);}
  for(auto c:ClearCalls462){auto p=address(c.instruction);unsigned old;memcpy(&old,p+c.displacement,4);require(c.displacement==1&&p[0]==0xE8&&c.instruction+5+old==c.target,"clear exact call identity");void*t=nullptr;
   if(c.target==0x55B5EB)t=(void*)free462;else if(c.target==0x556A50)t=(void*)memset462;
   else if(c.target==0x550470||c.target==0x550BA0||c.target==0x54F840||c.target==0x56E800)t=address(c.target);
   else{require(c.target==0x550CA0||c.target==0x54AFA0||c.target==0x549930,"only identified encoding dependencies excluded");t=(void*)unsupported462;}
   unsigned delta=(unsigned)((uintptr_t)t-(uintptr_t)(p+5));memcpy(p+1,&delta,4);
  }
  registry.protect(PAGE_READONLY);for(auto&r:regions){hashes.push_back(sha256(r.page->data,r.length));r.page->protect(PAGE_EXECUTE_READ);require(FlushInstructionCache(GetCurrentProcess(),r.page->data,r.length)!=0,"clear code RX publication");}
 }
 void guards(){for(size_t i=0;i<regions.size();i++){auto&r=regions[i];require(sha256(r.page->data,r.length)==hashes[i],"clear code immutable");r.page->guards(0,r.length);}registry.guards(0,256);}
};
static void word462(void*p,size_t offset,uintptr_t value){unsigned v=(unsigned)value;memcpy((unsigned char*)p+offset,&v,4);}
static void zeroModel462(void*p,size_t n){for(size_t i=0;i<n;i++)require(((unsigned char*)p)[i]==0,"full explicit native/public zero model");}
static void record462(void*p,size_t n,std::vector<unsigned char>&t){auto*b=(unsigned char*)p;t.insert(t.end(),b,b+n);for(void*q:freeOrder){size_t id=0;while(id<allocations.size()&&allocations[id]->pointer()!=q)id++;require(id<allocations.size(),"retired allocation index");unsigned v=(unsigned)id;auto*b=(unsigned char*)&v;t.insert(t.end(),b,b+4);}}
static void check462(Allocation*root,const std::vector<void*>&expected){require(freeOrder==expected,"independent exact nested free order");require(!root->freed,"clear preserves caller-owned root allocation");for(auto&a:allocations)if(a.get()!=root)require(a->freed,"all owned child allocations retired once");}
int wmain(int argc,wchar_t**argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
 require(argc==2,"immutable clear image required");ClearCode462 code(argv[1]);using F=void(__cdecl*)(void*);size_t cases=0,bytes=0;std::vector<unsigned char>transcript;
 for(int precision:{24,53}){Profile436 profile(precision);
  for(unsigned kind=0;kind<2;kind++){size_t size=kind?12:20;auto native=(F)code.address(kind?0x54F840:0x550470);
   native(nullptr);if(kind)drft_clear(nullptr);else mdct_clear(nullptr);cases++;
   for(unsigned mask=0;mask<4;mask++){reset();nullFree462=zero462=0;auto root=add(size);memset(root->pointer(),0xA5,size);unsigned char pub[20];memcpy(pub,root->pointer(),size);std::vector<void*>expected;
    for(unsigned i=0;i<2;i++){size_t offset=(kind?4:8)+i*4;void*n=nullptr,*p=nullptr;if(mask&(1u<<i)){n=add(32)->pointer();p=malloc(32);require(p!=nullptr,"public child allocation");expected.push_back(n);}word462(root->pointer(),offset,(uintptr_t)n);word462(pub,offset,(uintptr_t)p);}
    native(root->pointer());if(kind)drft_clear((drft_lookup*)pub);else mdct_clear((mdct_lookup*)pub);
    require(memcmp(root->pointer(),pub,size)==0&&zero462==0&&nullFree462==0,"native/public complete transform/FFT clear bytes");zeroModel462(root->pointer(),size);check462(root,expected);record462(root->pointer(),size,transcript);bytes+=size*2;native(root->pointer());require(freeOrder==expected,"idempotent native lookup clear");cases++;
   }
  }
  for(unsigned present=0;present<2;present++){reset();nullFree462=zero462=0;auto root=add(20);auto*n=(oggpack_buffer*)root->pointer();memset(n,0xA5,20);oggpack_buffer p=*n;std::vector<void*>expected;
   n->buffer=nullptr;p.buffer=nullptr;if(present){n->buffer=(unsigned char*)add(32)->pointer();p.buffer=(unsigned char*)malloc(32);require(p.buffer!=nullptr,"public writer allocation");expected.push_back(n->buffer);}
   ((F)code.address(0x56E800))(n);oggpack_writeclear(&p);require(memcmp(n,&p,20)==0&&nullFree462==1-present,"writer unconditional buffer free including NULL");zeroModel462(n,20);check462(root,expected);record462(n,20,transcript);bytes+=40;cases++;
  }
  const size_t fields[]={0,4,20,48,52,56,100};
  ((F)code.address(0x550BA0))(nullptr);vorbis_bitrate_clear(nullptr);cases++;
  for(unsigned mask=0;mask<128;mask++)for(unsigned writer=0;writer<4;writer++){reset();nullFree462=zero462=0;auto root=add(104);auto*n=(bitrate_manager_state*)root->pointer();memset(n,0xA5,104);bitrate_manager_state p=*n;std::vector<void*>expected;void*late=nullptr;
   for(unsigned i=0;i<7;i++){void*nn=nullptr,*pp=nullptr;if(mask&(1u<<i)){nn=add(32)->pointer();pp=malloc(32);require(pp!=nullptr,"public bitrate child");if(i==6)late=nn;else expected.push_back(nn);}word462(n,fields[i],(uintptr_t)nn);word462(&p,fields[i],(uintptr_t)pp);}
   n->queue_size=p.queue_size=writer==3?3:writer==1?0:1;n->packetbuffers=p.packetbuffers=nullptr;size_t nullBuffers=0;
   if(writer){size_t count=writer==3?3:1;auto vec=add(count*20);vec->zeroBeforeFree=true;n->packetbuffers=(oggpack_buffer*)vec->pointer();memset(n->packetbuffers,0,count*20);p.packetbuffers=(oggpack_buffer*)calloc(count,20);require(p.packetbuffers!=nullptr,"public writer vector");
    for(size_t j=0;j<count;j++){if(j&1){nullBuffers++;continue;}n->packetbuffers[j].buffer=(unsigned char*)add(32)->pointer();p.packetbuffers[j].buffer=(unsigned char*)malloc(32);require(p.packetbuffers[j].buffer!=nullptr,"public packet buffer");expected.push_back(n->packetbuffers[j].buffer);}expected.push_back(vec->pointer());
   }
   if(late)expected.push_back(late);((F)code.address(0x550BA0))(n);vorbis_bitrate_clear(&p);require(memcmp(n,&p,104)==0&&zero462==1&&nullFree462==nullBuffers,"whole bitrate state/public and exact zero/NULL-buffer callbacks");zeroModel462(n,104);check462(root,expected);record462(n,104,transcript);bytes+=208;
   ((F)code.address(0x550BA0))(n);require(freeOrder==expected&&zero462==2,"idempotent native bitrate clear");cases++;
  }
  ((F)code.address(0x5479D0))(nullptr);vorbis_dsp_clear(nullptr);cases++;
  for(unsigned backend=0;backend<2;backend++){reset();nullFree462=zero462=0;auto root=add(112);auto*n=(vorbis_dsp_state*)root->pointer();memset(n,0,112);vorbis_dsp_state p{};std::vector<void*>expected;
   if(backend){auto child=add(184);memset(child->pointer(),0,184);n->backend_state=child->pointer();p.backend_state=calloc(1,184);require(p.backend_state!=nullptr,"public empty backend");expected.push_back(n->backend_state);}
   ((F)code.address(0x5479D0))(n);vorbis_dsp_clear(&p);require(memcmp(n,&p,112)==0&&zero462==1+backend&&nullFree462==0,"empty DSP/public actual nested bitrate/FFT teardown");zeroModel462(n,112);check462(root,expected);record462(n,112,transcript);bytes+=224;cases++;
  }
  require(cw436()==profile.cw&&(_mm_getcsr()&~0x3Fu)==0x1F80,"retirement FPU controls preserved");
 }
 require(cases==1056&&bytes==214560,"independent fixture/profile totals");code.guards();reset();printf("{\"status\":\"PASS_SCOPED_NATIVE_DECODER_CLEAR_ORACLE\",\"cases\":%zu,\"comparedBytes\":%zu,\"outputSha256\":\"%s\",\"scope\":\"Native nullable MDCT/FFT clear, non-NULL bitwriter context clear, bitrate vectors/count0,1,3 and empty DSP/backend cleanup; full public bytes plus independent zero/allocation-index/free order/idempotence/guards/nearest24,53. Prepared owned fixtures only; encoding allocation provenance, genuine shared decoder construction/full DSP graph and floor/residue teardown, live audio, persistence, Unity, production and C3 excluded.\"}\n",cases,bytes,sha256(transcript.data(),transcript.size()).c_str());return 0;
 }catch(const std::exception&e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}}
