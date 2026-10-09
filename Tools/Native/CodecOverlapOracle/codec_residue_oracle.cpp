// Isolated residue inverse on owned encoded bytes and public-owned setup.
// Explicit type/flag variants are fixtures, not recovered mapping/coupling.
#include "residue417_helpers.h"
#include "residue_audit417.h"
extern "C" void* owned_residue_block_allocate(vorbis_block* block,long bytes){
    require(ActiveArena&&bytes>=0&&bytes<=4096,"bounded owned residue word arena");return owned_public_arena_allocate(block,bytes);
}
struct ResidueCode{
    void* code=nullptr;static constexpr unsigned Start=0x553990;
    static constexpr size_t Length=0x55425b-Start;
    ~ResidueCode(){if(code)VirtualFree(code,0,MEM_RELEASE);}
    ResidueCode(const wchar_t* path,BookCode& book,ArenaCode& arena,VectorCode& vectors,StridedCode& strided){
        std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(f.good(),"immutable original read");auto size=f.tellg();require(size>0&&size<64*1024*1024,"bounded original size");std::vector<unsigned char> bytes((size_t)size);f.seekg(0);f.read((char*)bytes.data(),size);require(f.good()&&sha256(bytes.data(),bytes.size())==OriginalHash,"whole original identity");
        for(auto& s:ResidueSpans)require(s.start>=Start&&s.start-Start+s.length<=Length&&s.raw+s.length<=bytes.size()&&sha256(bytes.data()+s.raw,s.length)==s.hash,"complete audited residue spans");
        code=VirtualAlloc(nullptr,Length,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);require(code!=nullptr,"owned residue code");
        try{memset(code,0xcc,Length);for(auto& s:ResidueSpans)memcpy((char*)code+s.start-Start,bytes.data()+s.raw,s.length);
            for(auto& c:ResidueCalls){size_t offset=c.instruction-Start+c.displacement;require(offset+4<=Length,"residue call operand bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require((uint32_t)(c.instruction+c.displacement+4+prior)==c.target,"original residue call operand");void* target=nullptr;
                if(c.target==0x553990)target=code;else if(c.target==0x5474f0)target=arena.code;else if(c.target==0x551120)target=book.entry(c.target);else if(c.target==0x551690)target=(char*)vectors.code+c.target-VectorCode::Start;else if(c.target==0x55ca90||c.target==0x556eae)target=strided.entry(c.target);
                require(target!=nullptr,"only audited residue dependencies");uint32_t replacement=(uint32_t)((uintptr_t)target-((uintptr_t)code+offset+4));memcpy((char*)code+offset,&replacement,4);
            }
            for(auto& c:ResidueCallbacks){size_t offset=c.instruction-Start+c.displacement;require(offset+4<=Length,"residue embedded callback bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require(prior==c.target,"original residue callback");void* target=c.target==0x551150?strided.code:c.target==0x5513e0?vectors.code:nullptr;require(target!=nullptr,"only audited residue vector callbacks");uint32_t replacement=(uint32_t)(uintptr_t)target;memcpy((char*)code+offset,&replacement,4);}
            for(auto& r:ResidueReads){size_t offset=r.instruction-Start+r.displacement;require(offset+4<=Length,"residue cookie bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require(prior==0x5c6750,"original residue cookie operand");uint32_t replacement=(uint32_t)(uintptr_t)strided.cookie;memcpy((char*)code+offset,&replacement,4);}
            DWORD previous;require(VirtualProtect(code,Length,PAGE_EXECUTE_READ,&previous)&&FlushInstructionCache(GetCurrentProcess(),code,Length),"private audited residue RX");
        }catch(...){VirtualFree(code,0,MEM_RELEASE);code=nullptr;throw;}
    }
    int inverse(int type,vorbis_block* block,vorbis_look_residue* look,float** output,int* nonzero,int channels){
        require(type>=0&&type<=2&&channels>=0&&channels<=2,"bounded residue type/channel entry");verify_owned_stack();unsigned address=type==0?0x553b70:type==1?0x553e20:0x5540f0;using F=int(__cdecl*)(vorbis_block*,vorbis_look_residue*,float**,int*,int);return ((F)((char*)code+address-Start))(block,look,output,nonzero,channels);
    }
};
struct ResidueSetup{
    OwnedSetup scalar;ImmutableBytes books,ci,info,dsp;
    std::vector<std::unique_ptr<ImmutableBytes>> values;
    ResidueSetup(vorbis_dsp_state& source):scalar(source),books(scalar.books.pointer(),scalar.books.count),ci(scalar.ci.pointer(),scalar.ci.count),info(scalar.info.pointer(),scalar.info.count),dsp(scalar.dsp.pointer(),scalar.dsp.count){
        auto* c=(codec_setup_info*)source.vi->codec_setup;values.resize(c->books);auto* copy=(codebook*)books.pointer();
        for(int i=0;i<c->books;i++){auto& b=c->fullbooks[i];if(b.used_entries&&b.valuelist){require(b.dim>=1&&b.dim<=64&&b.used_entries<=16384/b.dim,"bounded owned value-table product");size_t count=b.used_entries*b.dim;for(size_t j=0;j<count;j++)require(std::isfinite(b.valuelist[j]),"finite owned residue vectors");values[i]=std::make_unique<ImmutableBytes>(b.valuelist,count*4);values[i]->seal();copy[i].valuelist=(float*)values[i]->pointer();}}
        setup()->fullbooks=copy;((vorbis_info*)info.pointer())->codec_setup=ci.pointer();state()->vi=(vorbis_info*)info.pointer();books.seal();ci.seal();info.seal();dsp.seal();
    }
    codec_setup_info* setup(){return (codec_setup_info*)ci.pointer();}
    vorbis_dsp_state* state(){return (vorbis_dsp_state*)dsp.pointer();}
    codebook* book(int id){scalar.require_book(id);return setup()->fullbooks+id;}
    void stage(int id){auto* b=book(id);require(b->dim>=1&&b->dim<=16&&values[id]!=nullptr,"bounded supported guarded stage vector");}
    void check(){scalar.check();books.check();ci.check();info.check();dsp.check();for(auto& v:values)if(v)v->check();}
};
struct ResidueLook{
    const vorbis_func_residue* bundle;vorbis_look_residue* original=nullptr;owned_residue_look_view view{};
    std::unique_ptr<ImmutableBytes> look,info,mapPointers,stagePointers;
    std::vector<std::unique_ptr<ImmutableBytes>> maps,stages;
    int grouping=0,span=0,wordCount=0;
    static int index(codebook* pointer,codec_setup_info* ci){uintptr_t address=(uintptr_t)pointer,base=(uintptr_t)ci->fullbooks;require(address>=base&&address-base<(size_t)ci->books*sizeof(codebook)&&(address-base)%sizeof(codebook)==0,"only owned public book pointer");return (int)((address-base)/sizeof(codebook));}
    ResidueLook(vorbis_dsp_state& source,vorbis_info_residue* param,int type,ResidueSetup& setup):bundle(owned_residue_public_bundle(type)){
        auto* in=(vorbis_info_residue0*)param;require(in&&bundle&&in->begin>=0&&in->end>=in->begin&&in->end<=2048&&in->grouping>=1&&in->grouping<=64&&in->partitions>=1&&in->partitions<=64,"bounded residue config arithmetic");grouping=in->grouping;span=in->end-in->begin;auto* phrase=setup.book(in->groupbook);require(phrase->dim>=1&&phrase->dim<=16,"bounded residue phrase dimension");int rows=1;for(int i=0;i<phrase->dim;i++){require(rows<=4096/in->partitions,"bounded residue decodemap power");rows*=in->partitions;}wordCount=(span/grouping+phrase->dim-1)/phrase->dim;require(wordCount*4<=4096,"bounded residue word allocation");
        original=bundle->look(&source,param);require(original&&owned_residue_get_look_view(original,&view),"public-owned residue look initialization");
        require(view.size>=32&&view.size<=4096&&view.info_offset==0&&view.parts_offset==4&&view.stages_offset==8&&view.fullbooks_offset==12&&view.phrasebook_offset==16&&view.partbooks_offset==20&&view.partvals_offset==24&&view.decodemap_offset==28,"native residue look ABI");
        require(view.parts==in->partitions&&view.partvals==rows&&view.stages>=0&&view.stages<=8&&view.phrasebook->dim==phrase->dim,"known residue map/stage dimensions");
        for(int i=0;i<phrase->used_entries;i++)require(phrase->dec_index[i]>=0&&phrase->dec_index[i]<rows,"every reachable original phrase entry fits decodemap");
        maps.resize(rows);std::vector<int*> mapRows(rows);for(int i=0;i<rows;i++){require(view.decodemap[i]!=nullptr,"owned nonnull public map row");maps[i]=std::make_unique<ImmutableBytes>(view.decodemap[i],phrase->dim*4);auto* row=(int*)maps[i]->pointer();for(int j=0;j<phrase->dim;j++)require(row[j]>=0&&row[j]<view.parts,"guarded residue class index");maps[i]->seal();mapRows[i]=row;}mapPointers=std::make_unique<ImmutableBytes>(mapRows.data(),mapRows.size()*4);mapPointers->seal();
        stages.resize(view.parts);std::vector<codebook**> stageRows(view.parts,nullptr);auto* ci=(codec_setup_info*)source.vi->codec_setup;
        for(int c=0;c<view.parts;c++){int mask=in->secondstages[c];require(mask>=0&&mask<=255,"bounded authored stage mask");int count=0;for(int bits=mask;bits;bits>>=1)count++;require(count<=view.stages,"stage mask fits global stage count");if(count){require(view.partbooks[c]!=nullptr,"owned public stage row");std::vector<codebook*> row(count,nullptr);for(int s=0;s<count;s++){auto* b=view.partbooks[c][s];if(b){int id=index(b,ci);setup.stage(id);row[s]=setup.book(id);}else require((mask&(1<<s))==0,"set stage has owned book");}stages[c]=std::make_unique<ImmutableBytes>(row.data(),row.size()*4);stages[c]->seal();stageRows[c]=(codebook**)stages[c]->pointer();}}
        stagePointers=std::make_unique<ImmutableBytes>(stageRows.data(),stageRows.size()*4);stagePointers->seal();info=std::make_unique<ImmutableBytes>(in,sizeof(*in));info->seal();look=std::make_unique<ImmutableBytes>(original,view.size);
        auto replace=[&](size_t offset,void* p){memcpy((char*)look->pointer()+offset,&p,4);};replace(0,info->pointer());replace(12,setup.setup()->fullbooks);replace(16,phrase);replace(20,stagePointers->pointer());replace(28,mapPointers->pointer());look->seal();
    }
    ~ResidueLook(){if(original)bundle->free_look(original);}
    vorbis_look_residue* pointer(){return look->pointer();}
    void check(){look->check();info->check();mapPointers->check();stagePointers->check();for(auto& p:maps)p->check();for(auto& p:stages)if(p)p->check();}
};
static constexpr int ResidueSamples=2080;
using ResidueOutputs=std::array<std::array<float,ResidueSamples+Guard*2>,2>;
static int output_id(float* pointer,ResidueOutputs& outputs){for(int i=0;i<2;i++)if(pointer==outputs[i].data()+Guard)return i;throw std::runtime_error("only owned normalized output channel");}
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==6,"immutable original plus four owned384 fixtures required");PacketCode packet(argv[1]);BookCode books(argv[1],packet);ArenaCode arena(argv[1]);FloorCode floor(argv[1]);FloorInverseCode floorInverse(argv[1],packet,books,arena,floor);VectorCode vectors(argv[1],books,packet);StridedCode strided(argv[1],books,packet);ResidueCode code(argv[1],books,arena,vectors,strided);grow_owned_stack();
    int cases[3]={},silent[3]={},floorCases=0,audioPackets=0;size_t compared=0;unsigned short caller=word();
    for(int fixture=2;fixture<6;fixture++){auto list=packets(argv[fixture]);for(int bits:{24,53}){PublicOwner source;trig_context(bits,[&]{for(int h=0;h<3;h++){ogg_packet p{};p.packet=list[h].data();p.bytes=(long)list[h].size();p.b_o_s=h==0;require(vorbis_synthesis_headerin(&source.info,&source.comment,&p)==0,"owned header initialization");}require(vorbis_synthesis_init(&source.dsp,&source.info)==0,"owned decode setup");source.initialized=true;});
        ResidueSetup setup(source.dsp);auto* ci=(codec_setup_info*)source.info.codec_setup;require(ci->modes>=1&&ci->modes<=64&&ci->maps>=1&&ci->maps<=64&&ci->floors>=1&&ci->floors<=64&&ci->residues>=1&&ci->residues<=64&&source.info.channels>=1&&source.info.channels<=2,"bounded owned setup owners");
        std::vector<std::unique_ptr<OwnedLook>> floors(ci->floors);std::vector<std::unique_ptr<ResidueLook>> looks(ci->residues);
        trig_context(bits,[&]{for(int i=0;i<ci->floors;i++){require(ci->floor_type[i]==1,"only verified floor1 prefix");floors[i]=std::make_unique<OwnedLook>(source.dsp,ci->floor_param[i],setup.scalar);}for(int i=0;i<ci->residues;i++){require(ci->residue_type[i]>=0&&ci->residue_type[i]<=2,"owned residue type");looks[i]=std::make_unique<ResidueLook>(source.dsp,ci->residue_param[i],ci->residue_type[i],setup);}});
        for(size_t p=3;p<list.size();p++){audioPackets++;auto& bytes=list[p];std::vector<unsigned char> padded(bytes.size()+512,0);memcpy(padded.data(),bytes.data(),bytes.size());ImmutableBytes input(padded.data(),padded.size());input.seal();auto* buffer=(unsigned char*)input.pointer();oggpack_buffer cursor{};oggpack_readinit(&cursor,buffer,(long)bytes.size());require(oggpack_read(&cursor,1)==0,"owned audio type");int modeBits=0;for(int v=ci->modes-1;v;v>>=1)modeBits++;int mode=(int)oggpack_read(&cursor,modeBits);require(mode>=0&&mode<ci->modes&&ci->mode_param[mode],"bounded mode");auto* m=ci->mode_param[mode];require(m->blockflag==0||m->blockflag==1,"bounded blockflag");if(m->blockflag)require(oggpack_read(&cursor,1)>=0&&oggpack_read(&cursor,1)>=0,"owned window flags");require(m->mapping>=0&&m->mapping<ci->maps&&ci->map_type[m->mapping]==0,"owned mapping0 prefix");auto* map=(vorbis_info_mapping0*)ci->map_param[m->mapping];require(map&&map->submaps==1,"owned single-submap fixture scope");
            for(int channel=0;channel<source.info.channels;channel++){require(map->chmuxlist[channel]==0,"owned channel submap");int id=map->floorsubmap[0];require(id>=0&&id<ci->floors,"bounded prefix floor");ArenaContext ac,bc;ArenaState a(ac,0,0),b(bc,0,0);a.block()->vd=setup.scalar.state();a.block()->W=m->blockflag;a.block()->opb=cursor;*b.block()=*a.block();void* ar=nullptr;void* br=nullptr;
                trig_context(bits,[&]{ActiveArena=&ac;ar=floorInverse.inverse1(a.block(),floors[id]->pointer());ActiveArena=&bc;br=owned_floor_inverse1(b.block(),floors[id]->pointer());ActiveArena=nullptr;});validate_memo(ac,ar,floors[id]->view.posts);validate_memo(bc,br,floors[id]->view.posts);require(ac.address(ar)==bc.address(br),"owned floor prefix memo");compared+=compare_context(a,ac,b,bc)+8;cursor=a.block()->opb;floorCases++;floors[id]->check();
            }
            require(cursor.endbyte>=0&&cursor.endbyte<=(long)bytes.size()+16&&cursor.ptr==buffer+cursor.endbyte&&cursor.endbit>=0&&cursor.endbit<=7,"bounded residue starting cursor");int id=map->residuesubmap[0];require(id>=0&&id<ci->residues,"bounded residue submap");auto& look=*looks[id];
            // Apply each backend/flag profile to this owned residue graph. The
            // nonauthored types/flags are labelled fixtures, not mapping parity.
            for(int type=0;type<3;type++)for(int channels:{0,1,2})for(int mask=0;mask<(1<<channels);mask++)for(long storage:{(long)bytes.size(),0L,1L,2L,3L,7L}){
                ArenaContext ac,bc;ArenaState a(ac,0,0),b(bc,0,0);a.block()->vd=setup.state();a.block()->W=m->blockflag;a.block()->opb=cursor;a.block()->opb.storage=storage;*b.block()=*a.block();ResidueOutputs x,y;
                for(int c=0;c<2;c++)for(size_t i=0;i<x[c].size();i++){if(i<Guard||i>=Guard+ResidueSamples)memcpy(&x[c][i],&Canary,4);else x[c][i]=0.0f;}y=x;
                std::array<float*,2+Guard*2> xp,yp;xp.fill((float*)(uintptr_t)Canary);yp=xp;for(int c=0;c<2;c++){xp[Guard+c]=x[c].data()+Guard;yp[Guard+c]=y[c].data()+Guard;}
                std::array<int,2+Guard*2> flags;flags.fill((int)Canary);for(int c=0;c<2;c++)flags[Guard+c]=(mask>>c)&1;auto flagsBefore=flags;int ar=-1,br=-1;
                trig_context(bits,[&]{ActiveArena=&ac;ar=code.inverse(type,a.block(),look.pointer(),xp.data()+Guard,flags.data()+Guard,channels);ActiveArena=&bc;br=owned_residue_inverse(type,b.block(),look.pointer(),yp.data()+Guard,flags.data()+Guard,channels);ActiveArena=nullptr;});
                require(ar==0&&br==0,"native/public residue return including EOF");compared+=compare_context(a,ac,b,bc)+4;
                require(memcmp(&x,&y,sizeof(x))==0&&flags==flagsBefore,"complete residue output and unchanged flags");for(int c=0;c<2;c++)require(output_id(xp[Guard+c],x)==output_id(yp[Guard+c],y),"normalized compacted channel identity");
                int expectedChannels[2]={0,1},active=0;if(type<2)for(int c=0;c<channels;c++)if(mask&(1<<c))expectedChannels[active++]=c;for(int c=0;c<2;c++)require(output_id(xp[Guard+c],x)==expectedChannels[c],"independent active-channel compaction order and retained tail");
                for(int i=0;i<(int)xp.size();i++)if(i<Guard||i>=Guard+2)require(xp[i]==(float*)(uintptr_t)Canary&&yp[i]==(float*)(uintptr_t)Canary,"channel pointer canary");
                for(int c=0;c<2;c++)for(int i=0;i<Guard;i++){uint32_t l,r;memcpy(&l,&x[c][i],4);memcpy(&r,&x[c][Guard+ResidueSamples+i],4);require(l==Canary&&r==Canary,"residue output extent canaries");}
                if(type==2&&look.wordCount>0){require(ac.records.size()>=1&&ac.events.size()>=1&&ac.events[0].kind==1&&ac.events[0].size==(unsigned)((look.wordCount*4+7)&~7),"type2 word allocation precedes silent flag test");}else if(mask==0)require(ac.events.empty(),"silent zero-word or type0/1 calls allocate nothing");
                if(mask==0){require(a.block()->opb.endbyte==cursor.endbyte&&a.block()->opb.endbit==cursor.endbit,"independent silent cursor remains unchanged");for(int c=0;c<2;c++)for(int i=0;i<ResidueSamples;i++)require(x[c][Guard+i]==0.0f,"independent silent output remains unchanged");}
                require(a.block()->opb.endbyte>=cursor.endbyte&&a.block()->opb.endbyte<=(long)bytes.size()+16&&a.block()->opb.ptr==buffer+a.block()->opb.endbyte,"bounded residue EOF cursor");
                setup.check();look.check();input.check();require(word()==caller&&(__readeflags()&0x400)==0,"residue caller controls restored");compared+=sizeof(x)+sizeof(flags)+sizeof(xp)*2;cases[type]++;if(mask==0)silent[type]++;
            }
        }
    }}
    require(cases[0]>0&&cases[0]==cases[1]&&cases[1]==cases[2]&&floorCases>0,"complete owned residue workload");printf("{\"status\":\"PASS_SCOPED_RESIDUE_INVERSE_ORACLE\",\"type0Cases\":%d,\"type1Cases\":%d,\"type2Cases\":%d,\"silentCasesPerType\":%d,\"floorPrefixCases\":%d,\"audioPackets\":%d,\"comparedBytes\":%zu,\"auditedInstructions\":383,\"scope\":\"Owned384 packet prefixes and public-owned guarded residue setup. Explicit backend/channel/flag/storage variants, not mapping/coupling parity. Complete output/state/arena/cursor/compaction with private audited vector/stack/cookie helpers, explicit24/53. No native setup/full PCM/live audio/Unity/production/C3.\"}\n",cases[0],cases[1],cases[2],silent[0],floorCases,audioPackets,compared);return 0;
}catch(const std::exception& error){ActiveArena=nullptr;fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
