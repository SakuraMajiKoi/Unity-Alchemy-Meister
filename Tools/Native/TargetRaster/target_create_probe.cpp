#include <windows.h>
#include <iostream>
int wmain(int argc,wchar_t** argv){
 SetErrorMode(0x8003);if(argc!=2)return 1;
 HMODULE module=LoadLibraryW(argv[1]);if(!module)return 1;
 auto create=reinterpret_cast<int(*)(void**)>(GetProcAddress(module,"sys4_target_create"));
 auto stage=reinterpret_cast<int(*)()>(GetProcAddress(module,"sys4_target_initialization_stage"));
 auto flags=reinterpret_cast<int(*)(void*)>(GetProcAddress(module,"sys4_target_device_flags"));
 auto destroy=reinterpret_cast<void(*)(void*)>(GetProcAddress(module,"sys4_target_destroy"));
 if(!create||!stage||!flags||!destroy){FreeLibrary(module);return 1;}
 void* context=nullptr;const int result=create(&context);
 std::cout<<"result="<<std::hex<<static_cast<unsigned>(result)<<std::dec<<" stage="<<stage()<<" flags="<<flags(context)<<"\n";
 if(context)destroy(context);FreeLibrary(module);return result<0?2:0;
}
