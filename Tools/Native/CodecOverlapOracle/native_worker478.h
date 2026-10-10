#pragma once
#include <functional>
#include <exception>
#include "worker_audit478.h"

// Actual native48A570 dispatch; its refill target is an explicit decoder task
// boundary, not native48B5D0, DirectSound cadence or full Sound bootstrap.
struct NativeWorker478 {
    alignas(8) unsigned char root[0x744]{};
    unsigned char* code=nullptr;
    void** imports=nullptr;
    HANDLE events[53]{},done=nullptr,thread=nullptr;
    DWORD id=0;
    std::function<void()> task;
    std::exception_ptr failure;
    unsigned callbacks=0;
    static void __fastcall run(void* owner,void*,int quarter){
        auto self=(NativeWorker478*)owner;
        require(quarter>=0&&quarter<4&&self->task&&GetCurrentThreadId()==self->id,"actual native worker decoder-task ABI/thread");
        require(*(LONG*)(self->root+0x710)==1,"actual native worker counter before genuine decode");
        unsigned short word=cw436();unsigned mx=_mm_getcsr();
        require((word&0x300)==0x200&&(mx&~0x3Fu)==0x1F80,"observed worker53/nearest masked context,not forced");
        try {self->task();}catch(...){self->failure=std::current_exception();}
        require(cw436()==word&&(_mm_getcsr()&~0x3Fu)==(mx&~0x3Fu),"genuine decoder/rewind retains actual worker control context");
        self->callbacks++;SetEvent(self->done);
    }
    explicit NativeWorker478(const wchar_t* path){
        auto image=read(path,32*1024*1024);require(sha(image.data(),image.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","immutable worker image");
        const auto&s=Spans476[1];require(s.entry==0x48A570&&s.raw+s.length<=image.size()&&sha(image.data()+s.raw,s.length)==s.sha,"actual worker audited span");
        imports=(void**)VirtualAlloc(nullptr,4096,MEM_COMMIT|MEM_RESERVE,PAGE_READWRITE);code=(unsigned char*)VirtualAlloc(nullptr,4096,MEM_COMMIT|MEM_RESERVE,PAGE_READWRITE);require(imports&&code,"private worker/import allocations");
        auto kernel=GetModuleHandleW(L"kernel32.dll");for(size_t i=0;i<5;i++){imports[i]=(void*)GetProcAddress(kernel,ImportNames476[i]);require(imports[i]!=nullptr,"actual typed Windows worker import");}memcpy(code,image.data()+s.raw,s.length);
        for(auto&i:Iats476){uintptr_t value=(uintptr_t)&imports[i.index];memcpy(code+i.instruction-s.entry+i.offset,&value,4);}intptr_t displacement=(unsigned char*)&run-(code+RefillCall476-s.entry+RefillOffset476+4);memcpy(code+RefillCall476-s.entry+RefillOffset476,&displacement,4);
        DWORD previous;require(VirtualProtect(code,4096,PAGE_EXECUTE_READ,&previous)&&FlushInstructionCache(GetCurrentProcess(),code,s.length),"RX actual worker");
        done=CreateEventW(nullptr,FALSE,FALSE,nullptr);require(done!=nullptr,"owned task completion event");for(int i=0;i<53;i++){events[i]=CreateEventW(nullptr,FALSE,FALSE,nullptr);require(events[i]!=nullptr,"native53 event topology");memcpy(root+0x424+i*4,&events[i],4);}NativeWorker478* self=this;memcpy(root+0x5A4,&self,4);for(int i=0;i<13;i++)InitializeCriticalSection((CRITICAL_SECTION*)(root+0x5D8+i*24));
        thread=CreateThread(nullptr,0,(LPTHREAD_START_ROUTINE)code,root,CREATE_SUSPENDED,&id);require(thread&&ResumeThread(thread)!=DWORD(-1),"actual native worker creation/resume");
    }
    void dispatch(int quarter,std::function<void()> call){
        require(quarter>=0&&quarter<4,"owned decoder task quarter");task=std::move(call);failure=nullptr;
        require(SetEvent(events[quarter])&&WaitForSingleObject(done,30000)==WAIT_OBJECT_0,"bounded actual native worker genuine decode");
        task=nullptr;if(failure)std::rethrow_exception(failure);
    }
    ~NativeWorker478(){
        require(SetEvent(events[52])&&WaitForSingleObject(thread,30000)==WAIT_OBJECT_0,"native stop before genuine owner retirement");DWORD result=1;require(GetExitCodeThread(thread,&result)&&result==0&&callbacks==2,"actual native worker two decode/rewind tasks and return");
        for(int i=0;i<13;i++){require(*(LONG*)(root+0x710+i*4)==0,"worker counters retired");DeleteCriticalSection((CRITICAL_SECTION*)(root+0x5D8+i*24));}CloseHandle(thread);CloseHandle(done);for(auto event:events)CloseHandle(event);VirtualFree(code,0,MEM_RELEASE);VirtualFree(imports,0,MEM_RELEASE);
    }
};
