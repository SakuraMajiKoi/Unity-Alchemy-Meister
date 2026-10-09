// Data-only guarded storage; frozen code Page remains unchanged.
struct OwnedBookBuffer{
 unsigned char*base=nullptr;unsigned char*data=nullptr;size_t pageSize=0,size=0;
 explicit OwnedBookBuffer(size_t bytes){SYSTEM_INFO si;GetSystemInfo(&si);pageSize=si.dwPageSize;require(bytes>0&&bytes<=1048576,"owned data extent");size=((bytes+64+pageSize-1)/pageSize)*pageSize;
  base=static_cast<unsigned char*>(VirtualAlloc(nullptr,size+2*pageSize,MEM_RESERVE,PAGE_NOACCESS));require(base!=nullptr,"data guard reservation");data=static_cast<unsigned char*>(VirtualAlloc(base+pageSize,size,MEM_COMMIT,PAGE_READWRITE));require(data==base+pageSize,"data guarded commit");memset(data,0xCC,size);}
 OwnedBookBuffer(const OwnedBookBuffer&)=delete;OwnedBookBuffer&operator=(const OwnedBookBuffer&)=delete;
 ~OwnedBookBuffer(){if(base)VirtualFree(base,0,MEM_RELEASE);}
 void protect(DWORD protection){DWORD old;require(VirtualProtect(data,size,protection,&old)!=0,"data protection");}
 void guards(size_t first,size_t bytes)const{require(first+bytes<=size,"data canary extent");for(size_t i=0;i<size;i++)if(i<first||i>=first+bytes)require(data[i]==0xCC,"data canary");}
};
