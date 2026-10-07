// Owned58C10/2C080 vector semantics; no original code or game process.
#include <windows.h>
#include <cstdio>
#include <cstring>
#include <string>
#include <vector>
#include <stdexcept>
struct Input {char initial[32],query[8][32];};
static_assert(sizeof(Input)==288,"Explicit history inputs");
static int find(const std::vector<std::string>& names,const std::string& name){for(size_t i=1;i<names.size();i++)if(names[i]==name)return static_cast<int>(i);return -1;}
static void append(std::vector<std::string>& names,const std::string& name){if(find(names,name)>=0)return;names.resize(names.size()+1);names.push_back(name);}
static void snapshot(FILE* out,const std::vector<std::string>& p,const std::vector<std::string>& r,const std::string& selected){
 int fields[]={static_cast<int>(p.size()),static_cast<int>(r.size()),find(p,selected),find(r,"@"+selected)};fwrite(fields,sizeof fields,1,out);
 for(auto names:{&p,&r})for(const auto& name:*names){char canonical[32]={};if(name.size()>31)throw std::runtime_error("face domain");memcpy(canonical,name.data(),name.size());fwrite(canonical,32,1,out);}
}
static int run(int argc,char** argv){
 if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,input)!=1||count!=32)return 4;fwrite(&count,4,1,output);
 for(unsigned n=0;n<count;n++){Input p;if(fread(&p,sizeof p,1,input)!=1)return 5;std::vector<std::string> primary,rotated;primary.resize(2);rotated.resize(2);primary.push_back(p.initial);rotated.push_back(std::string("@")+p.initial);snapshot(output,primary,rotated,p.initial);
  for(auto query:p.query){append(primary,query);append(rotated,std::string("@")+query);snapshot(output,primary,rotated,query);}
 }
 fclose(input);fclose(output);return 0;
}
int main(int argc,char** argv){SetErrorMode(0x8003);try{return run(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned font history probe: %s\n",e.what());return 90;}}
