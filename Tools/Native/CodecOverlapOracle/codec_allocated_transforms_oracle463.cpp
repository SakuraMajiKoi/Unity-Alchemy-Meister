// Genuine parsed setup sizes feed allocating native transform/window leaves.
extern "C" {
#include "mdct.h"
}
#include "header460_helpers.h"
#include "decoder_clear_audit462.h"
extern "C" {
#include "mdct.h"
#include "smallft.h"
#include "bitrate.h"
#include "window.h"
}
#include <cmath>
static const char* OriginalHash="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4";
#include "trig_audit393.h"
#include "trig463_helpers.h"
#include "clear462_helpers.h"

struct Allocation463 { bool zero;size_t count,width; };
static std::vector<Allocation463> journal463;
static void* allocate463(bool zero,size_t count,size_t width){
    require(count&&width&&count<=1048576/width,"bounded dynamic constructor allocation");
    auto p=add(count*width)->pointer();journal463.push_back({zero,count,width});
    if(zero)memset(p,0,count*width);return p;
}
namespace Mdct463 {
#include "mdct_audit398.h"
#include "mdct463_helpers.h"
}
namespace Window463 {
#include "window_audit396.h"
#include "window463_helpers.h"
}
static size_t append463(const void*p,size_t n,std::vector<unsigned char>&t){
    auto b=(const unsigned char*)p;t.insert(t.end(),b,b+n);return n*2;
}
static void zero463(const void*p,size_t n){for(size_t i=0;i<n;i++)require(((const unsigned char*)p)[i]==0,"actual native teardown zeroes complete transform record");}
int wmain(int argc,wchar_t**argv){
    SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);
    try{
        require(argc==2,"immutable original argument required");HeaderCode460 header(argv[1]);ClearCode462 clear(argv[1]);
        TrigCode trig(argv[1]);Mdct463::MdctConstructionCode math(argv[1]);Window463::WindowConstructionCode window(argv[1]);
        Mdct463::activeMath=&math;Mdct463::activeTrig=Window463::activeTrig=&trig;
        size_t cases=0,bytes=0;std::vector<unsigned char>transcript;
        for(int precision:{24,53}){Profile436 profile(precision);header.root.math.initialize(0,0,1);
            for(int channels:{1,2,3})for(int residue:{0,1,2})for(int objects:{1,2}){
                reset();allocBytes460.clear();nullFrees460.clear();callocCalls460=mallocCalls460=memsetCalls460=0;
                journal463.clear();zero462=nullFree462=0;floor0Probe460=false;
                Page viPage{32};auto*nvi=(vorbis_info*)(viPage.data+32);setupNative460(header,nvi,channels);
                vorbis_info pvi{};setupPublic460(pvi,channels);auto f=fixture460(residue,objects,objects);
                OwnedBookBuffer input(f.writer.bytes.size()+128);memset(input.data,0,f.writer.bytes.size()+128);
                memcpy(input.data,f.writer.bytes.data(),f.writer.bytes.size());input.protect(PAGE_READONLY);
                auto inputHash=sha256(input.data,f.writer.bytes.size());oggpack_buffer nr{},pr{};
                oggpack_readinit(&nr,input.data,(long)f.writer.bytes.size());oggpack_readinit(&pr,input.data,(long)f.writer.bytes.size());
                activeHeader460=&header;activeVi460=nvi;clearDirection460();
                require(nativeHeader460(header,nvi,&nr)==0&&owned_public_setup460(&pvi,&pr)==0,"genuine native/public parsed setup");
                activeVi460=nullptr;compareReader460(nr,pr);auto*nci=(codec_setup_info*)nvi->codec_setup;auto*pci=(codec_setup_info*)pvi.codec_setup;
                compareSetup460(*nci,*pci,f);require(allocBytes460==allocationModel460(objects,objects),"independent full setup allocation model");
                bytes+=appendComparableState460(*nci,transcript)*2;
                // Explicit identification prerequisites, not inferred original/live defaults.
                nci->blocksizes[0]=pci->blocksizes[0]=256;nci->blocksizes[1]=pci->blocksizes[1]=2048;
                std::vector<void*> expectedRetirement;
                for(int block=0;block<2;block++){
                    int n=(int)nci->blocksizes[block];auto root=add(20);auto*lookup=(mdct_lookup*)root->pointer();mdct_lookup pub{};
                    Mdct463::activeN=n;Mdct463::activeBitrev=nullptr;Mdct463::activeCoefficients=nullptr;
                    Mdct463::allocationCalls=Mdct463::logCalls=Mdct463::floorCalls=Mdct463::truncCalls=Mdct463::cosCalls=Mdct463::sinCalls=0;
                    using Init=void(__cdecl*)(mdct_lookup*,int);((Init)math.entry(0x54FB10))(lookup,n);mdct_init(&pub,(int)pci->blocksizes[block]);
                    require(lookup->n==n&&lookup->log2n==(block?11:8)&&lookup->n==pub.n&&lookup->log2n==pub.log2n&&memcmp(&lookup->scale,&pub.scale,4)==0,"independent and public transform scalars");
                    require(lookup->bitrev==Mdct463::activeBitrev&&lookup->trig==Mdct463::activeCoefficients,"actual allocated transform pointer ownership");
                    require(Mdct463::allocationCalls==2&&Mdct463::logCalls==2&&Mdct463::floorCalls==1&&Mdct463::truncCalls==1&&Mdct463::cosCalls==5*n/8&&Mdct463::sinCalls==5*n/8,"native math dependency count model");
                    require(memcmp(lookup->trig,pub.trig,n*5)==0&&memcmp(lookup->bitrev,pub.bitrev,n)==0,"all dynamically allocated coefficient and permutation bytes/public");
                    bytes+=append463(&lookup->n,8,transcript)+append463(&lookup->scale,4,transcript)+append463(lookup->trig,n*5,transcript)+append463(lookup->bitrev,n,transcript);
                    Window463::activeLeft=n/2;Window463::activeWindow=nullptr;Window463::allocationCalls=Window463::freeCalls=Window463::sineCalls=0;
                    auto*coefficient=window.entry()(0,n/2);auto*pc=_vorbis_window(0,n/2);
                    require(coefficient&&pc&&coefficient==Window463::activeWindow&&Window463::allocationCalls==1&&Window463::freeCalls==0&&Window463::sineCalls==n,"actual native window allocation/dependency ownership");
                    require(memcmp(coefficient,pc,n*2)==0,"entire dynamic window coefficient array/public");bytes+=append463(coefficient,n*2,transcript);
                    expectedRetirement.push_back(lookup->trig);expectedRetirement.push_back(lookup->bitrev);expectedRetirement.push_back(root->pointer());expectedRetirement.push_back(coefficient);
                    ((void(__cdecl*)(void*))clear.address(0x550470))(lookup);mdct_clear(&pub);zero463(lookup,20);
                    require(memcmp(lookup,&pub,20)==0,"actual native/public transform teardown record");bytes+=append463(lookup,20,transcript);
                    free460(root->pointer());free460(coefficient);free(pc);
                }
                const std::vector<Allocation463> expected={{false,256,1},{false,1280,1},{true,128,4},{false,2048,1},{false,10240,1},{true,1024,4}};
                require(journal463.size()==expected.size(),"exact transform/window allocation call count");
                for(size_t i=0;i<expected.size();i++)require(journal463[i].zero==expected[i].zero&&journal463[i].count==expected[i].count&&journal463[i].width==expected[i].width,"independent native allocation kind/count/width/order");
                require(freeOrder==expectedRetirement,"actual transform/window exact nested retirement order");
                for(int i=0;i<nci->modes;i++)expectedRetirement.push_back(nci->mode_param[i]);
                for(int i=0;i<nci->maps;i++)expectedRetirement.push_back(nci->map_param[i]);
                for(int i=0;i<nci->floors;i++)expectedRetirement.push_back(nci->floor_param[i]);
                for(int i=0;i<nci->residues;i++)expectedRetirement.push_back(nci->residue_param[i]);
                for(int i=0;i<nci->books;i++){auto*b=nci->book_param[i];if(b->quantlist)expectedRetirement.push_back(b->quantlist);expectedRetirement.push_back(b->lengthlist);expectedRetirement.push_back(b);}
                expectedRetirement.push_back(nci);nativeClear460(header,nvi);vorbis_info_clear(&pvi);
                require(freeOrder==expectedRetirement&&nullFrees460.empty()&&nullFree462==0&&zero462==0,"complete parsed-setup/transform retirement model without NULL or duplicate frees");
                requireAllNativeFreed460();zero463(nvi,32);require(sha256(input.data,f.writer.bytes.size())==inputHash,"immutable synthetic payload");
                require(cw436()==profile.cw&&(_mm_getcsr()&~0x3Fu)==0x1F80&&(flags460()&0x400)==0,"native FPU/DF controls preserved");
                viPage.guards(32,32);input.guards(0,f.writer.bytes.size()+128);header.root.math.guards();cases++;
            }
        }
        header.guards();clear.guards();reset();
        printf("{\"status\":\"PASS_SCOPED_NATIVE_ALLOCATED_TRANSFORMS_ORACLE\",\"cases\":%zu,\"comparedBytes\":%zu,\"outputSha256\":\"%s\",\"scope\":\"Actual native setup parsing feeds labelled identification sizes256/2048 into native allocating MDCT/window constructors and native MDCT/setup retirement; channels1/2/3, residue0/1/2, object counts1/2, nearest24/53. Entire coefficient/permutation arrays, scalar and zero records, allocation kind/order/count/width, exact free order, guards and immutable input. Shared547630/547C10, decoded-book/floor-residue/PCM/backend construction, original live FPU flags, outer identification/dispatcher, audio/persistence/Unity/production/C3 excluded.\"}\n",cases,bytes,sha256(transcript.data(),transcript.size()).c_str());return 0;
    }catch(const std::exception&e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}
}
