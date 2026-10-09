// Isolated floor1 inverse oracle. Public-owned setup is deliberately distinct
// from recovery of native setup constructors or whole-codec equivalence.
#include "floor_inverse415_helpers.h"
#include "floor_inverse_audit415.h"
#include <memory>
extern "C" void* owned_floor_block_allocate(vorbis_block* block,long bytes){
    require(ActiveArena&&bytes>=0&&bytes<=260,"owned floor memo allocation domain");
    return owned_public_arena_allocate(block,bytes);
}
static float* ActiveOutput=nullptr;
static size_t ActiveOutputBytes=0;
extern "C" void* owned_floor_memset(void* destination,int value,size_t bytes){
    require(destination==ActiveOutput&&value==0&&bytes==ActiveOutputBytes,"bounded floor null-memo memset");
    return memset(destination,value,bytes);
}
struct FloorInverseCode{
    void* code=nullptr;static constexpr unsigned Start=0x555ca0;
    static constexpr size_t Length=0x55609c-Start;
    ~FloorInverseCode(){if(code)VirtualFree(code,0,MEM_RELEASE);}
    FloorInverseCode(const wchar_t* path,PacketCode& packet,BookCode& book,ArenaCode& arena,FloorCode& floor){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);
        require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded original size");
        std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read((char*)bytes.data(),size);
        require(file.good()&&sha256(bytes.data(),bytes.size())==OriginalHash,"whole original identity");
        for(auto& s:FloorInverseSpans)require(s.start>=Start&&s.start-Start+s.length<=Length&&s.raw+s.length<=bytes.size()&&sha256(bytes.data()+s.raw,s.length)==s.hash,"complete audited floor inverse span");
        code=VirtualAlloc(nullptr,Length,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);require(code!=nullptr,"owned floor inverse code");
        try{memset(code,0xcc,Length);for(auto& s:FloorInverseSpans)memcpy((char*)code+s.start-Start,bytes.data()+s.raw,s.length);
            for(auto& c:FloorInverseCalls){size_t offset=c.instruction-Start+c.displacement;require(offset+4<=Length,"floor call bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);
                require((uint32_t)(c.instruction+c.displacement+4+prior)==c.target,"original floor dependency operand");void* target=nullptr;
                if(c.target==0x56ea10||c.target==0x552a60)target=(char*)packet.code+c.target-PacketCode::Start;
                else if(c.target==0x551120)target=book.entry(c.target);
                else if(c.target==0x5474f0)target=arena.code;
                else if(c.target==0x554900||c.target==0x554980)target=(char*)floor.code+c.target-FloorCode::Start;
                else if(c.target==0x556a50)target=(void*)&owned_floor_memset;
                require(target!=nullptr,"only audited private floor dependencies");uint32_t replacement=(uint32_t)((uintptr_t)target-((uintptr_t)code+offset+4));memcpy((char*)code+offset,&replacement,4);
            }
            for(auto& r:FloorInverseReads){size_t offset=r.instruction-Start+r.displacement;require(offset+4<=Length,"floor LUT bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require(prior==0x5c5df0,"original floor LUT operand");uint32_t replacement=(uint32_t)(uintptr_t)floor.lookup;memcpy((char*)code+offset,&replacement,4);}
            DWORD prior;require(VirtualProtect(code,Length,PAGE_EXECUTE_READ,&prior)&&FlushInstructionCache(GetCurrentProcess(),code,Length),"audited private floor inverse RX");
        }catch(...){VirtualFree(code,0,MEM_RELEASE);code=nullptr;throw;}
    }
    void* inverse1(vorbis_block* block,vorbis_look_floor* look){using F=void*(__cdecl*)(vorbis_block*,vorbis_look_floor*);return ((F)code)(block,look);}
    int inverse2(vorbis_block* block,vorbis_look_floor* look,void* memo,float* output){using F=int(__cdecl*)(vorbis_block*,vorbis_look_floor*,void*,float*);return ((F)((char*)code+0x555f40-Start))(block,look,memo,output);}
};
struct ImmutableBytes{
    std::vector<unsigned char> bytes,before;size_t count;
    ImmutableBytes(const void* source,size_t size):bytes(size+Guard*2,0xa5),count(size){require(source&&size>0&&size<=65536,"bounded known guarded input");memcpy(pointer(),source,size);}
    void* pointer(){return bytes.data()+Guard;}
    void seal(){before=bytes;}
    void check()const{require(bytes==before,"complete immutable guarded setup/input");}
};
struct OwnedBook{
    codebook value;ImmutableBytes codes,indices,lengths,first;
    static size_t entries(const codebook& b){require(b.used_entries>=1&&b.used_entries<=4096&&b.entries>=b.used_entries&&b.entries<=8192&&b.dec_firsttablen>=5&&b.dec_firsttablen<=8&&b.dec_maxlength>=1&&b.dec_maxlength<=32,"floor expanded guarded book domain");return b.used_entries;}
    OwnedBook(const codebook& b):value(b),codes(b.codelist,entries(b)*4),indices(b.dec_index,entries(b)*4),lengths(b.dec_codelengths,entries(b)),first(b.dec_firsttable,(1u<<b.dec_firsttablen)*4){
        value.codelist=(ogg_uint32_t*)codes.pointer();value.dec_index=(int*)indices.pointer();value.dec_codelengths=(char*)lengths.pointer();value.dec_firsttable=(ogg_uint32_t*)first.pointer();
        for(int i=0;i<value.used_entries;i++){require(value.dec_codelengths[i]>=1&&value.dec_codelengths[i]<=value.dec_maxlength&&value.dec_index[i]>=0&&value.dec_index[i]<value.entries,"guarded code length/index");if(i)require(value.codelist[i-1]<value.codelist[i],"strict sorted book codewords");}
        for(unsigned i=0;i<(1u<<value.dec_firsttablen);i++){auto v=value.dec_firsttable[i];if(v&0x80000000){int lo=(v>>15)&0x7fff,hi=value.used_entries-(v&0x7fff);require(lo>=0&&lo<hi&&hi<=value.used_entries,"bounded Huffman hint interval");}else require(v>=1&&v<=(unsigned)value.used_entries,"bounded direct Huffman hint");}
        codes.seal();indices.seal();lengths.seal();first.seal();
    }
    void check(){codes.check();indices.check();lengths.check();first.check();}
};
struct OwnedSetup{
    std::vector<std::unique_ptr<OwnedBook>> tables;
    ImmutableBytes books,ci,info,dsp;
    OwnedSetup(vorbis_dsp_state& source):books(((codec_setup_info*)source.vi->codec_setup)->fullbooks,book_count(source)*sizeof(codebook)),ci(source.vi->codec_setup,sizeof(codec_setup_info)),info(source.vi,sizeof(vorbis_info)),dsp(&source,sizeof(source)){
        auto* original=(codec_setup_info*)source.vi->codec_setup;
        tables.resize(original->books);auto* copy=(codebook*)books.pointer();
        for(int i=0;i<original->books;i++){if(original->fullbooks[i].used_entries){tables[i]=std::make_unique<OwnedBook>(original->fullbooks[i]);copy[i]=tables[i]->value;}else memset(copy+i,0,sizeof(codebook));}
        setup()->fullbooks=copy;((vorbis_info*)info.pointer())->codec_setup=ci.pointer();state()->vi=(vorbis_info*)info.pointer();
        books.seal();ci.seal();info.seal();dsp.seal();
    }
    static int book_count(vorbis_dsp_state& s){auto* c=(codec_setup_info*)s.vi->codec_setup;require(c&&c->books>=1&&c->books<=256&&c->fullbooks&&c->blocksizes[0]==256&&c->blocksizes[1]==2048,"owned encoded setup bounded books/blocks");return c->books;}
    codec_setup_info* setup(){return (codec_setup_info*)ci.pointer();}
    vorbis_dsp_state* state(){return (vorbis_dsp_state*)dsp.pointer();}
    void require_book(int id){require(id>=0&&id<(int)tables.size()&&tables[id]!=nullptr,"only nonempty guarded selected floor books");}
    void check(){books.check();ci.check();info.check();dsp.check();for(auto& t:tables)if(t)t->check();}
};
struct OwnedLook{
    const vorbis_func_floor* bundle;vorbis_look_floor* original;
    owned_floor_look_view view{};std::unique_ptr<ImmutableBytes> look,config;
    OwnedLook(vorbis_dsp_state& dsp,vorbis_info_floor* param,OwnedSetup& setup):bundle(owned_floor_public_bundle()),original(nullptr){
        auto* in=(vorbis_info_floor1*)param;require(in&&in->partitions>=0&&in->partitions<=31&&in->mult>=1&&in->mult<=4,"bounded public floor config");int posts=2;
        for(int i=0;i<in->partitions;i++){int c=in->partitionclass[i];require(c>=0&&c<16&&in->class_dim[c]>=1&&in->class_dim[c]<=8&&in->class_subs[c]>=0&&in->class_subs[c]<=3,"bounded floor partition class");posts+=in->class_dim[c];require(posts<=65,"bounded floor posts");if(in->class_subs[c])setup.require_book(in->class_book[c]);for(int j=0;j<(1<<in->class_subs[c]);j++){int id=in->class_subbook[c][j];require(id>=-1,"floor subbook absent or selected");if(id>=0)setup.require_book(id);}}
        require(in->postlist[0]==0&&in->postlist[1]>0&&in->postlist[1]<=1024,"bounded floor endpoint positions");for(int i=2;i<posts;i++)require(in->postlist[i]>0&&in->postlist[i]<in->postlist[1],"bounded interior floor position");
        original=bundle->look(&dsp,param);require(original&&owned_floor_get_look_view(original,&view),"public-owned look initialization");
        require(view.size>=1300&&view.size<=4096&&view.sorted_offset==0&&view.forward_offset==260&&view.reverse_offset==520&&view.high_offset==780&&view.low_offset==1032&&view.posts_offset==1284&&view.n_offset==1288&&view.quant_q_offset==1292&&view.vi_offset==1296,"exact native floor look ABI");
        require(view.posts==posts&&view.quant_q>0&&view.quant_q<=256&&(view.quant_q-1)*in->mult<=255,"bounded floor quantization");
        std::vector<bool> seen(posts);for(int j=0;j<posts;j++){int id=view.forward_index[j];require(id>=0&&id<posts&&!seen[id],"floor sort permutation");seen[id]=true;require(view.reverse_index[id]==j&&view.sorted_index[j]==in->postlist[id],"public-owned sorted mappings");if(j)require(view.sorted_index[j-1]<view.sorted_index[j],"strict floor positions");}
        for(int i=2;i<posts;i++){int lo=view.loneighbor[i-2],hi=view.hineighbor[i-2];require(lo>=0&&hi>=0&&lo<i&&hi<i&&in->postlist[lo]<in->postlist[i]&&in->postlist[i]<in->postlist[hi],"previous strict bracketing floor neighbors");}
        look=std::make_unique<ImmutableBytes>(original,view.size);config=std::make_unique<ImmutableBytes>(in,sizeof(*in));auto* copied=(vorbis_info_floor1*)config->pointer();memcpy((char*)look->pointer()+view.vi_offset,&copied,4);look->seal();config->seal();
    }
    ~OwnedLook(){if(original)bundle->free_look(original);}
    vorbis_look_floor* pointer(){return look->pointer();}
    void check(){look->check();config->check();}
    bool eligible(void* memo,int n){if(!memo)return true;auto* values=(int*)memo;auto* in=(vorbis_info_floor1*)config->pointer();if(in->postlist[1]>n)return false;
        for(int i=0;i<view.posts;i++){int v=values[i];if(i<2||(v&0x8000)==0){if(v<0||v>=view.quant_q||v*in->mult>255)return false;}else if(v<0||v>65535)return false;}return true;
    }
};
struct PublicOwner{
    vorbis_info info{};vorbis_comment comment{};vorbis_dsp_state dsp{};bool initialized=false;
    PublicOwner(){vorbis_info_init(&info);vorbis_comment_init(&comment);}
    ~PublicOwner(){if(initialized)vorbis_dsp_clear(&dsp);vorbis_comment_clear(&comment);vorbis_info_clear(&info);}
};
static std::vector<std::vector<unsigned char>> packets(const wchar_t* path){
    std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(f.good(),"owned encoded fixture read");auto length=f.tellg();require(length>0&&length<=65536,"owned Ogg bound");std::vector<unsigned char> bytes((size_t)length);f.seekg(0);f.read((char*)bytes.data(),length);require(f.good(),"complete owned Ogg read");auto hash=sha256(bytes.data(),bytes.size());require(hash=="3CFE38E2EB5E69628E0C2A1F1771E077428EAF56999454E6F63EF474B4F55917"||hash=="28A6523A1800BDB716BB75BA5E064B86F0E684DF90234F46A2A1789A7121412A","pinned owned384 fixture identity");
    ogg_sync_state sync{};ogg_stream_state stream{};ogg_sync_init(&sync);bool ready=false;std::vector<std::vector<unsigned char>> out;
    try{char* buffer=ogg_sync_buffer(&sync,(long)bytes.size());require(buffer!=nullptr,"owned sync allocation");memcpy(buffer,bytes.data(),bytes.size());require(ogg_sync_wrote(&sync,(long)bytes.size())==0,"owned sync bytes");ogg_page page{};int result;
        while((result=ogg_sync_pageout(&sync,&page))==1){if(!ready){require(ogg_stream_init(&stream,ogg_page_serialno(&page))==0,"owned stream init");ready=true;}require(ogg_stream_pagein(&stream,&page)==0,"owned page input");ogg_packet packet{};int p;while((p=ogg_stream_packetout(&stream,&packet))==1){require(packet.bytes>0&&packet.bytes<=16384,"bounded owned packet");out.emplace_back(packet.packet,packet.packet+packet.bytes);}require(p==0,"no owned packet holes");}require(result==0&&out.size()>3,"complete owned Ogg pages");
    }catch(...){if(ready)ogg_stream_clear(&stream);ogg_sync_clear(&sync);throw;}if(ready)ogg_stream_clear(&stream);ogg_sync_clear(&sync);return out;
}
static void validate_memo(ArenaContext& context,void* memo,int posts){if(!memo)return;auto extent=context.address(memo);require(extent.first>0&&extent.second<=context.records[extent.first-1].size&&(size_t)posts*4<=context.records[extent.first-1].size-extent.second,"complete owned memo extent");}
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==6,"immutable original plus four owned384 fixtures required");
    static_assert(sizeof(codebook)==44&&offsetof(codec_setup_info,fullbooks)==2848&&offsetof(vorbis_block,W)==28&&offsetof(vorbis_block,opb)==4&&offsetof(vorbis_info_floor1,mult)==832&&offsetof(vorbis_info_floor1,postlist)==836,"native floor setup ABI");
    PacketCode packetCode(argv[1]);BookCode bookCode(argv[1],packetCode);ArenaCode arenaCode(argv[1]);FloorCode floorCode(argv[1]);FloorInverseCode code(argv[1],packetCode,bookCode,arenaCode,floorCode);
    int cases=0,applications=0,ineligible=0,present=0,absent=0,audioPackets=0,syntheticCases=0;size_t compared=0;unsigned short caller=word();
    for(int fixture=2;fixture<6;fixture++){auto list=packets(argv[fixture]);for(int bits:{24,53}){
        PublicOwner source;trig_context(bits,[&]{for(int h=0;h<3;h++){ogg_packet p{};p.packet=list[h].data();p.bytes=(long)list[h].size();p.b_o_s=h==0;require(vorbis_synthesis_headerin(&source.info,&source.comment,&p)==0,"owned public header initialization");}require(vorbis_synthesis_init(&source.dsp,&source.info)==0,"owned public decode setup initialization");source.initialized=true;});
        OwnedSetup setup(source.dsp);auto* ci=(codec_setup_info*)source.info.codec_setup;require(ci->modes>=1&&ci->modes<=64&&ci->maps>=1&&ci->maps<=64&&ci->floors>=1&&ci->floors<=64&&source.info.channels>=1&&source.info.channels<=2,"bounded mode/map/floor/channel counts");
        std::vector<std::unique_ptr<OwnedLook>> looks(ci->floors);for(int i=0;i<ci->floors;i++){require(ci->floor_type[i]==1,"only floor1 owned fixtures");looks[i]=std::make_unique<OwnedLook>(source.dsp,ci->floor_param[i],setup);}
        // Explicit format fixture, separate from actual packet/setup coverage:
        // two endpoints, no partition books, mult1, 128-bin endpoint. It exposes
        // native nonnull memos after unchecked endpoint EOF, without repair.
        vorbis_info_floor1 synthetic{};synthetic.mult=1;synthetic.postlist[1]=128;
        OwnedLook minimal(source.dsp,(vorbis_info_floor*)&synthetic,setup);
        std::array<unsigned char,512> syntheticInput{};syntheticInput[0]=1;
        ImmutableBytes guardedSynthetic(syntheticInput.data(),syntheticInput.size());guardedSynthetic.seal();
        for(long storage:{0L,1L,2L,3L}){
            ArenaContext ac,bc;ArenaState a(ac,0,0),b(bc,0,0);a.block()->vd=setup.state();a.block()->W=0;oggpack_readinit(&a.block()->opb,(unsigned char*)guardedSynthetic.pointer(),storage);*b.block()=*a.block();void* actual=nullptr;void* expected=nullptr;
            trig_context(bits,[&]{ActiveArena=&ac;actual=code.inverse1(a.block(),minimal.pointer());ActiveArena=&bc;expected=owned_floor_inverse1(b.block(),minimal.pointer());ActiveArena=nullptr;});
            validate_memo(ac,actual,2);validate_memo(bc,expected,2);require(ac.address(actual)==bc.address(expected),"synthetic endpoint EOF memo return");compared+=compare_context(a,ac,b,bc)+8;cases++;syntheticCases++;if(actual)present++;else absent++;
            bool safe=minimal.eligible(actual,128);require(safe==minimal.eligible(expected,128)&&safe==(storage==0||storage==3),"unchecked endpoint EOF retained and blocked from application");
            if(actual){auto* values=(int*)actual;require(values[0]==(storage==1?-1:0)&&values[1]==(storage<3?-1:0),"independent endpoint bit/EOF values");}
            if(safe){std::array<float,1024+Guard*2> x,y;for(size_t i=0;i<x.size();i++){if(i<Guard||i>=Guard+1024)memcpy(&x[i],&Canary,4);else x[i]=1.0f;}y=x;int ar=0,br=0;
                trig_context(bits,[&]{ActiveOutput=x.data()+Guard;ActiveOutputBytes=128*4;ar=code.inverse2(a.block(),minimal.pointer(),actual,ActiveOutput);ActiveOutput=nullptr;ActiveOutputBytes=0;br=owned_floor_inverse2(b.block(),minimal.pointer(),expected,y.data()+Guard);});
                require(ar==br&&ar==(actual?1:0)&&memcmp(x.data(),y.data(),sizeof(x))==0,"synthetic complete guarded floor application");compared+=sizeof(x)+4+compare_context(a,ac,b,bc);applications++;
            }else ineligible++;
            minimal.check();guardedSynthetic.check();setup.check();require(word()==caller&&(__readeflags()&0x400)==0,"synthetic caller context preserved");
        }
        for(size_t p=3;p<list.size();p++){audioPackets++;auto& bytes=list[p];std::vector<unsigned char> padded(bytes.size()+512,0);memcpy(padded.data(),bytes.data(),bytes.size());ImmutableBytes input(padded.data(),padded.size());input.seal();auto* buffer=(unsigned char*)input.pointer();oggpack_buffer cursor{};oggpack_readinit(&cursor,buffer,(long)bytes.size());require(oggpack_read(&cursor,1)==0,"owned audio packet type");int modeBits=0;for(int v=ci->modes-1;v;v>>=1)modeBits++;int mode=(int)oggpack_read(&cursor,modeBits);require(mode>=0&&mode<ci->modes&&ci->mode_param[mode],"bounded packet mode");auto* m=ci->mode_param[mode];require(m->blockflag==0||m->blockflag==1,"bounded packet block flag");if(m->blockflag){require(oggpack_read(&cursor,1)>=0&&oggpack_read(&cursor,1)>=0,"owned window flags");}require(m->mapping>=0&&m->mapping<ci->maps&&ci->map_type[m->mapping]==0&&ci->map_param[m->mapping],"owned mapping0");auto* map=(vorbis_info_mapping0*)ci->map_param[m->mapping];require(map->submaps>=1&&map->submaps<=16,"bounded submaps");
            for(int channel=0;channel<source.info.channels;channel++){int sub=map->chmuxlist[channel];require(sub>=0&&sub<map->submaps,"bounded channel submap");int id=map->floorsubmap[sub];require(id>=0&&id<ci->floors,"bounded selected floor");auto& look=*looks[id];oggpack_buffer start=cursor;
                for(long storage:{(long)bytes.size(),0L,1L,2L,3L,7L}){
                    require(start.endbyte>=0&&start.endbyte<=(long)bytes.size()+16&&start.endbit>=0&&start.endbit<=7&&start.ptr==buffer+start.endbyte,"bounded real packet floor cursor");
                    ArenaContext ac,bc;ArenaState a(ac,0,0),b(bc,0,0);a.block()->vd=setup.state();a.block()->W=m->blockflag;a.block()->opb=start;a.block()->opb.storage=storage;*b.block()=*a.block();void* actual=nullptr;void* expected=nullptr;
                    trig_context(bits,[&]{ActiveArena=&ac;actual=code.inverse1(a.block(),look.pointer());ActiveArena=&bc;expected=owned_floor_inverse1(b.block(),look.pointer());ActiveArena=nullptr;});
                    validate_memo(ac,actual,look.view.posts);validate_memo(bc,expected,look.view.posts);require(ac.address(actual)==bc.address(expected),"normalized memo return");compared+=compare_context(a,ac,b,bc)+8;cases++;if(actual)present++;else absent++;
                    require(a.block()->opb.endbyte>=start.endbyte&&a.block()->opb.endbyte<=(long)bytes.size()+256&&a.block()->opb.ptr==buffer+a.block()->opb.endbyte,"bounded floor consumption including EOF");
                    if(storage==(long)bytes.size())cursor=a.block()->opb;
                    bool safe=look.eligible(actual,(int)ci->blocksizes[m->blockflag]/2);require(safe==look.eligible(expected,(int)ci->blocksizes[m->blockflag]/2),"identical memo application eligibility");
                    if(safe){std::array<float,1024+Guard*2> x,y;for(size_t i=0;i<x.size();i++){if(i<Guard||i>=Guard+1024)memcpy(&x[i],&Canary,4);else x[i]=(float)((int)(i%63)-31)/32.0f;}y=x;int ar=0,br=0;
                        trig_context(bits,[&]{ActiveOutput=x.data()+Guard;ActiveOutputBytes=ci->blocksizes[m->blockflag]/2*4;ar=code.inverse2(a.block(),look.pointer(),actual,ActiveOutput);ActiveOutput=nullptr;ActiveOutputBytes=0;br=owned_floor_inverse2(b.block(),look.pointer(),expected,y.data()+Guard);});
                        require(ar==br&&ar==(actual?1:0)&&memcmp(x.data(),y.data(),sizeof(x))==0,"complete floor application return/output");for(int g=0;g<Guard;g++){uint32_t left,right;memcpy(&left,&x[g],4);memcpy(&right,&x[Guard+1024+g],4);require(left==Canary&&right==Canary,"floor output canaries");}compared+=sizeof(x)+4+compare_context(a,ac,b,bc);applications++;
                    }else ineligible++;
                    setup.check();look.check();input.check();require(word()==caller&&(__readeflags()&0x400)==0,"caller floor numeric controls restored");
                }
            }
        }
    }}
    require(cases>0&&applications>0&&present>0&&absent>0&&syntheticCases==32&&ineligible==16&&cases==applications+ineligible,"complete owned and synthetic endpoint EOF workload");
    printf("{\"status\":\"PASS_SCOPED_FLOOR1_INVERSE_ORACLE\",\"inverse1Cases\":%d,\"inverse2Cases\":%d,\"applicationIneligible\":%d,\"presentMemos\":%d,\"absentMemos\":%d,\"audioPackets\":%d,\"syntheticEndpointCases\":%d,\"comparedBytes\":%zu,\"auditedInstructions\":337,\"scope\":\"Owned384 stereo/silence packets plus separately labelled two-endpoint format fixture; public-owned guarded floor/book/setup, explicit24/53. Native cursor/memo/arena/application compared; invalid truncated memos retained but not applied. No native setup constructors, residue/full PCM, live initialization, physical audio, Unity, production or C3 acceptance.\"}\n",cases,applications,ineligible,present,absent,audioPackets,syntheticCases,compared);return 0;
}catch(const std::exception& error){ActiveArena=nullptr;ActiveOutput=nullptr;fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
