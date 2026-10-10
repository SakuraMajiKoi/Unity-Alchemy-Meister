// Opaque synthetic comment bytes; no original text/media or live processes.
#include "shared464_helpers.h"
#include <climits>
#include "outer_header_audit465.h"
static_assert(sizeof(ogg_packet)==32&&offsetof(ogg_packet,b_o_s)==8&&sizeof(vorbis_comment)==16,"native packet/comment ABI");
struct OuterCode465{
    HeaderCode460&header;struct Region{unsigned start;size_t length;std::unique_ptr<Page>page;std::string hash;};std::vector<Region>regions;
    unsigned char*address(unsigned v){for(auto&r:regions)if(v>=r.start&&v-r.start<r.length)return r.page->data+v-r.start;throw std::runtime_error("outer address outside audited fragment");}
    explicit OuterCode465(const wchar_t*path,HeaderCode460&h):header(h){
        std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);auto n=f.tellg();require(n>0&&n<64*1024*1024,"outer bounded immutable image");std::vector<unsigned char>b((size_t)n);f.seekg(0);f.read((char*)b.data(),n);require(f.good()&&sha256(b.data(),b.size())==OriginalHash,"outer original image identity");
        for(auto s:OuterSpans465){require(s.raw+s.length<=b.size()&&sha256(b.data()+s.raw,s.length)==s.hash,"outer complete native span identity");regions.push_back({s.start,s.length,std::unique_ptr<Page>(new Page(s.length)),{}});memcpy(regions.back().page->data,b.data()+s.raw,s.length);}
        for(auto g:OuterGlobals465){auto p=address(g.instruction);unsigned old;memcpy(&old,p+g.displacement,4);require(old==g.address&&old==0x5C6750,"outer cookie source operand");void*t=header.root.integers.cookie.data+32;memcpy(p+g.displacement,&t,4);}
        for(auto c:OuterCalls465){auto p=address(c.instruction);unsigned old;memcpy(&old,p+c.displacement,4);require(c.displacement==1&&p[0]==0xE8&&c.instruction+5+old==c.target,"outer exact direct call");void*t=nullptr;
            if(c.target==0x56EA10)t=(unsigned char*)header.packet.code+c.target-PacketCode::Start;
            else if(c.target==0x55CA45)t=(void*)calloc460;
            else if(c.target==0x55B5EB)t=(void*)free460;
            else if(c.target==0x556EAE)t=header.root.integers.address(c.target);
            else if(c.target==0x548410||c.target==0x548740)t=header.address(c.target);
            else t=address(c.target);
            unsigned rel=(unsigned)((uintptr_t)t-(uintptr_t)(p+5));memcpy(p+1,&rel,4);
        }
        for(auto&r:regions){r.hash=sha256(r.page->data,r.length);r.page->protect(PAGE_EXECUTE_READ);require(FlushInstructionCache(GetCurrentProcess(),r.page->data,r.length),"outer RX publication");}
    }
    int dispatch(vorbis_info*vi,vorbis_comment*vc,ogg_packet*op){return ((int(__cdecl*)(vorbis_info*,vorbis_comment*,ogg_packet*))address(0x5489F0))(vi,vc,op);}
    void commentInit(vorbis_comment*vc){((void(__cdecl*)(vorbis_comment*))address(0x548340))(vc);}
    void commentClear(vorbis_comment*vc){require(vc,"native comment clear requires non-NULL context");((void(__cdecl*)(vorbis_comment*))address(0x548360))(vc);}
    void guards(){for(auto&r:regions){require(sha256(r.page->data,r.length)==r.hash,"outer immutable private code");r.page->guards(0,r.length);}}
};
static Bits460 envelope465(unsigned type){Bits460 b;b.put(type,8);for(unsigned c:{118u,111u,114u,98u,105u,115u})b.put(c,8);return b;}
static Bits460 identification465(int channels,unsigned version=0,unsigned rate=48000,unsigned shortExp=8,unsigned longExp=11,unsigned framing=1){
    auto b=envelope465(1);b.put(version,32);b.put(channels,8);b.put(rate,32);b.put(0xFFFFFFFFu,32);b.put(128000,32);b.put(0,32);b.put(shortExp,4);b.put(longExp,4);b.put(framing,1);return b;
}
static Bits460 comment465(int vendor,int comments,bool framing=true){
    auto b=envelope465(3);b.put(vendor,32);for(int i=0;i<vendor;i++)b.put((i*37u+129u)&255,8);b.put(comments,32);
    for(int i=0;i<comments;i++){b.put(i*3,32);for(int j=0;j<i*3;j++)b.put((j*17u+i*53u)&255,8);}b.put(framing?1:0,1);return b;
}
static Bits460 setup465(int type,int objects){auto b=envelope465(5);auto f=fixture460(type,objects,objects);for(size_t i=0;i<f.writer.bits;i++)b.put((f.writer.bytes[i/8]>>(i%8))&1,1);return b;}
static size_t compareInfo465(vorbis_info*n,vorbis_info*p,std::vector<unsigned char>&t){
    auto nn=*n,pp=*p;nn.codec_setup=pp.codec_setup=nullptr;size_t bytes=compare464(&nn,&pp,32,t);require((n->codec_setup!=nullptr)==(p->codec_setup!=nullptr),"outer info setup ownership presence");
    if(n->codec_setup){auto nc=*(codec_setup_info*)n->codec_setup,pc=*(codec_setup_info*)p->codec_setup;normalizeSetup460(nc);normalizeSetup460(pc);bytes+=compare464(&nc,&pc,3704,t);}return bytes;
}
static size_t compareComment465(vorbis_comment*n,vorbis_comment*p,std::vector<unsigned char>&t){
    auto nn=*n,pp=*p;nn.vendor=pp.vendor=nullptr;nn.user_comments=pp.user_comments=nullptr;nn.comment_lengths=pp.comment_lengths=nullptr;size_t bytes=compare464(&nn,&pp,16,t);
    require((n->vendor!=nullptr)==(p->vendor!=nullptr)&&(n->user_comments!=nullptr)==(p->user_comments!=nullptr)&&(n->comment_lengths!=nullptr)==(p->comment_lengths!=nullptr),"comment complete owner presence");
    if(n->vendor){auto find=[](void*q){for(auto&a:allocations)if(a->pointer()==q&&!a->freed)return a->size;throw std::runtime_error("comment vendor belongs to actual arena");};bytes+=compare464(n->vendor,p->vendor,find(n->vendor),t);}
    if(n->comment_lengths)bytes+=compare464(n->comment_lengths,p->comment_lengths,(n->comments+1)*4,t);
    if(n->user_comments){for(int i=0;i<n->comments;i++)bytes+=compare464(n->user_comments[i],p->user_comments[i],n->comment_lengths[i]+1,t);require(!n->user_comments[n->comments]&&!p->user_comments[p->comments],"comment trailing pointer sentinel");}return bytes;
}
static std::vector<void*>commentRetirement465(vorbis_comment*vc){std::vector<void*>e;if(vc->user_comments){for(int i=0;i<vc->comments;i++)if(vc->user_comments[i])e.push_back(vc->user_comments[i]);e.push_back(vc->user_comments);}if(vc->comment_lengths)e.push_back(vc->comment_lengths);if(vc->vendor)e.push_back(vc->vendor);return e;}
static int dispatch465(OuterCode465&code,vorbis_info*ni,vorbis_comment*nc,vorbis_info*pi,vorbis_comment*pc,const Bits460&b,bool bos,int expected,std::vector<unsigned char>&t,size_t&compared,size_t prefix=SIZE_MAX){
    size_t bytes=prefix==SIZE_MAX?b.bytes.size():prefix;require(bytes<=b.bytes.size(),"owned packet prefix bound");OwnedBookBuffer input(bytes+128);memset(input.data,0,bytes+128);if(bytes)memcpy(input.data,b.bytes.data(),bytes);auto hash=sha256(input.data,bytes);input.protect(PAGE_READONLY);
    ogg_packet op{};op.packet=input.data;op.bytes=(long)bytes;op.b_o_s=bos?1:0;auto before=op;
    activeHeader460=&code.header;activeVi460=ni;clearDirection460();int n=code.dispatch(ni,nc,&op);int p=vorbis_synthesis_headerin(pi,pc,&op);activeVi460=nullptr;
    require(n==p&&(expected==INT_MAX||n==expected),"native/public/independent header error contract");compared+=compare464(&n,&p,4,t)+compareInfo465(ni,pi,t)+compareComment465(nc,pc,t);
    require(memcmp(&before,&op,sizeof(op))==0&&sha256(input.data,bytes)==hash,"header packet metadata and opaque numeric bytes unchanged");input.guards(0,bytes+128);return n;
}
int wmain(int argc,wchar_t**argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable outer header image required");HeaderCode460 header(argv[1]);OuterCode465 outer(argv[1],header);TrigCode trig(argv[1]);Mdct464::MdctConstructionCode math(argv[1]);Window464::WindowConstructionCode window(argv[1]);FloorCode446 floor(argv[1]);ResidueCode448 residue(argv[1]);math464=&math;window464=&window;floor464=&floor;residue464=&residue;Mdct464::activeMath=&math;Mdct464::activeTrig=Window464::activeTrig=&trig;SharedCode464 shared(argv[1],header);ClearCode462 clear(argv[1],floor,residue);
    size_t cases=0,valid=0,invalid=0,prefixes=0,bytes=0;std::vector<unsigned char>transcript;
    auto start=[&](vorbis_info*ni,vorbis_comment*nc,vorbis_info*pi,vorbis_comment*pc){reset();journal464.clear();allocBytes460.clear();nullFrees460.clear();callocCalls460=mallocCalls460=memsetCalls460=0;floor0Probe460=false;zero462=nullFree462=0;mdctCalls464=windowCalls464=floorCalls464=residueCalls464=0;nativeInit460(header,ni);vorbis_info_init(pi);outer.commentInit(nc);vorbis_comment_init(pc);};
    auto finish=[&](vorbis_info*ni,vorbis_comment*nc,vorbis_info*pi,vorbis_comment*pc){auto e=freeOrder;auto comments=commentRetirement465(nc);e.insert(e.end(),comments.begin(),comments.end());outer.commentClear(nc);vorbis_comment_clear(pc);require(freeOrder==e,"native comment exact entry-pointer-length-vendor free order");bytes+=compare464(nc,pc,16,transcript);outer.commentClear(nc);vorbis_comment_clear(pc);require(freeOrder==e,"native comment retirement idempotent on non-NULL zero record");nativeClear460(header,ni);vorbis_info_clear(pi);bytes+=compareInfo465(ni,pi,transcript);requireAllNativeFreed460();};
    for(int precision:{24,53}){Profile436 profile(precision);header.root.math.initialize(0,0,1);residue.math.initialize(0,0,1);
        for(int channels:{1,2,3})for(int type:{0,1,2})for(int objects:{1,2}){
            vorbis_info ni{},pi{};vorbis_comment nc{},pc{};start(&ni,&nc,&pi,&pc);
            dispatch465(outer,&ni,&nc,&pi,&pc,identification465(channels),true,0,transcript,bytes);
            require(ni.version==0&&ni.channels==channels&&ni.rate==48000&&ni.bitrate_upper==-1&&ni.bitrate_nominal==128000&&ni.bitrate_lower==0&&((codec_setup_info*)ni.codec_setup)->blocksizes[0]==256&&((codec_setup_info*)ni.codec_setup)->blocksizes[1]==2048,"independent actual identification fields and block sizes");
            int vendor=channels==1?0:channels==2?1:15;int comments=objects==1?0:3;dispatch465(outer,&ni,&nc,&pi,&pc,comment465(vendor,comments),false,0,transcript,bytes);
            require(nc.comments==comments&&nc.vendor[vendor]==0,"independent comment count/vendor terminator");
            for(int i=0;i<vendor;i++)require((unsigned char)nc.vendor[i]==((i*37u+129u)&255),"independent opaque vendor byte model");
            for(int i=0;i<comments;i++){require(nc.comment_lengths[i]==i*3&&nc.user_comments[i][i*3]==0,"independent comment length/terminator model");for(int j=0;j<i*3;j++)require((unsigned char)nc.user_comments[i][j]==((j*17u+i*53u)&255),"independent opaque comment byte model");}
            std::vector<size_t>commentAlloc={(size_t)vendor+1,(size_t)(comments+1)*4,(size_t)(comments+1)*4};for(int i=0;i<comments;i++)commentAlloc.push_back(i*3+1);
            std::vector<size_t>expectedAlloc={3704};expectedAlloc.insert(expectedAlloc.end(),commentAlloc.begin(),commentAlloc.end());require(allocBytes460==expectedAlloc,"independent comment allocation sizes/order");
            dispatch465(outer,&ni,&nc,&pi,&pc,setup465(type,objects),false,0,transcript,bytes);auto*nci=(codec_setup_info*)ni.codec_setup;auto f=fixture460(type,objects,objects);compareSetup460(*nci,*(codec_setup_info*)pi.codec_setup,f);
            std::vector<std::vector<void*>>statics;for(int i=0;i<3;i++){auto*b=nci->book_param[i];std::vector<void*>e;if(b->quantlist)e.push_back(b->quantlist);e.push_back(b->lengthlist);e.push_back(b);statics.push_back(e);}
            auto root=add(112);auto*n=(vorbis_dsp_state*)root->pointer();vorbis_dsp_state p{};require(shared.initialize(n,&ni)==0&&vorbis_synthesis_init(&p,&pi)==0,"genuine outer headers feed actual shared initialization");allocationsModel464(channels,objects);bytes+=graph464(n,&p,transcript);
            std::vector<void*>expected;size_t at=12;for(int i=0;i<3;i++){expected.push_back(journal464[at].p);at+=i?6:5;expected.insert(expected.end(),statics[i].begin(),statics[i].end());}require(freeOrder==expected,"header-to-shared static/canonical retirement");auto tail=retirement464(n);expected.insert(expected.end(),tail.begin(),tail.end());
            // Full DSP/setup native free model, then comment lifecycle separately.
            ((void(__cdecl*)(void*))clear.address(0x5479D0))(n);vorbis_dsp_clear(&p);bytes+=compare464(n,&p,112,transcript);nativeClear460(header,&ni);vorbis_info_clear(&pi);require(freeOrder==expected,"outer-header constructed DSP/setup exact free order");
            auto ce=commentRetirement465(&nc);expected.insert(expected.end(),ce.begin(),ce.end());outer.commentClear(&nc);vorbis_comment_clear(&pc);require(freeOrder==expected,"outer-header constructed comment exact free order");bytes+=compare464(&nc,&pc,16,transcript);require(!root->freed,"shared caller root retained");for(auto&a:allocations)if(a.get()!=root)require(a->freed,"every header/shared graph allocation retired once");cases++;valid++;
        }
        // Each negative/EOF case owns fresh roots; no repeated-comment leaks or
        // malformed setup tag cleanup outside the proven registry domain.
        for(int kind=0;kind<14;kind++){
            vorbis_info ni{},pi{};vorbis_comment nc{},pc{};start(&ni,&nc,&pi,&pc);Bits460 packet;bool bos=true;int result=-133;
            switch(kind){
                case 0:packet=identification465(2,1);result=-134;break;
                case 1:packet=identification465(0);break;
                case 2:packet=identification465(2,0,0);break;
                case 3:packet=identification465(2,0,48000,2,11);break;
                case 4:packet=identification465(2,0,48000,11,8);break;
                case 5:packet=identification465(2,0,48000,8,11,0);break;
                case 6:packet=identification465(2);bos=false;break;
                case 7:packet=identification465(2);packet.bytes[2]^=1;result=-132;break;
                case 8:packet=envelope465(7);break;
                case 9:packet=comment465(1,0);bos=false;break;
                case 10:packet=setup465(0,1);bos=false;break;
                case 11:dispatch465(outer,&ni,&nc,&pi,&pc,identification465(2),true,0,transcript,bytes);packet=identification465(2);break;
                case 12:dispatch465(outer,&ni,&nc,&pi,&pc,identification465(2),true,0,transcript,bytes);packet=setup465(0,1);bos=false;break;
                case 13:dispatch465(outer,&ni,&nc,&pi,&pc,identification465(2),true,0,transcript,bytes);packet=comment465(15,3,false);bos=false;break;
            }
            dispatch465(outer,&ni,&nc,&pi,&pc,packet,bos,result,transcript,bytes);finish(&ni,&nc,&pi,&pc);cases++;invalid++;
        }
        for(int kind=0;kind<2;kind++){
            vorbis_info ni{},pi{};vorbis_comment nc{},pc{};start(&ni,&nc,&pi,&pc);
            if(kind){nativeClear460(header,&ni);vorbis_info_clear(&pi);dispatch465(outer,&ni,&nc,&pi,&pc,identification465(2),true,-129,transcript,bytes);}
            else{require(outer.dispatch(&ni,&nc,nullptr)==-133&&vorbis_synthesis_headerin(&pi,&pc,nullptr)==-133,"native/public NULL packet error without mutation");bytes+=compareInfo465(&ni,&pi,transcript)+compareComment465(&nc,&pc,transcript);}
            finish(&ni,&nc,&pi,&pc);cases++;invalid++;
        }
        for(int family:{0,1}){auto packet=family?comment465(15,3):identification465(2);for(size_t count=0;count<packet.bytes.size();count++){
            vorbis_info ni{},pi{};vorbis_comment nc{},pc{};start(&ni,&nc,&pi,&pc);if(family)dispatch465(outer,&ni,&nc,&pi,&pc,identification465(2),true,0,transcript,bytes);
            int rc=dispatch465(outer,&ni,&nc,&pi,&pc,packet,!family,INT_MAX,transcript,bytes,count);require(rc<0,"every incomplete bounded identification/comment prefix fails");finish(&ni,&nc,&pi,&pc);cases++;prefixes++;
        }}
        require(cw436()==profile.cw&&(_mm_getcsr()&~0x3Fu)==0x1F80&&(flags460()&0x400)==0,"outer headers/shared teardown preserve explicit FPU/DF controls");
    }
    outer.guards();shared.guards();clear.guards();header.guards();reset();printf("{\"status\":\"PASS_SCOPED_NATIVE_OUTER_HEADER_ORACLE\",\"cases\":%zu,\"validSharedGraphs\":%zu,\"controlledInvalid\":%zu,\"incompletePrefixes\":%zu,\"comparedBytes\":%zu,\"outputSha256\":\"%s\",\"scope\":\"Native info/comment initialization, real1/3/5 outer dispatcher/identification/comment/setup headers feed actual shared decode/MDCT/window/books/floor1/residue/PCM/backend and populated retirement; synthetic numeric comments, bounded valid/controlled invalid/identification-comment EOF, channels1-3/counts1-2/sizes256-2048/nearest24-53 explicit profile. Full native/public owner bytes and independent fields/allocation/free model; pcmret remains uninitialized. Malformed setup EOF/tags, huge comment lengths/allocator failures/negative readstring/NULL comment clear/repeated successful comments/already-decoded books/floor0/encoding/real streams/live context/audio/persistence/Unity/production/C3 excluded.\"}\n",cases,valid,invalid,prefixes,bytes,sha256(transcript.data(),transcript.size()).c_str());return 0;
}catch(const std::exception&e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}}
