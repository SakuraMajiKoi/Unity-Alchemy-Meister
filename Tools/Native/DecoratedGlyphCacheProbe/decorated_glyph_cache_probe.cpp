// Owned460250/423F30/42DD80/2D990 logical positive-bitmap cache; no original process/GDI.
#include <windows.h>
#include <cstdio>
#include <cstring>
#include <string>
#include <vector>
#include <stdexcept>
struct Input{int reset,height,weight,family,character;};
struct Cache{
 std::vector<std::string> keys=std::vector<std::string>(4097);std::vector<int> values=std::vector<int>(4097),packets=std::vector<int>(2048);int next=0,count=0;
 static unsigned hash(const std::string& key){unsigned h=0;for(char value:key)h=h*33+static_cast<signed char>(value);return h;}
 int find(const std::string& key){unsigned at=hash(key)%keys.size();for(size_t n=0;n<keys.size();n++,at=(at+1)%keys.size()){if(keys[at].empty())return -1;if(keys[at]==key)return at;}throw std::runtime_error("full hash");}
 void reset(){keys.assign(4097,{});values.assign(4097,0);packets.assign(2048,0);next=count=0;}
 int miss(){int old=packets[next/2];if(old)for(size_t n=0;n<keys.size();n++)if(!keys[n].empty()&&values[n]==next){keys[n].clear();break;}packets[next/2]=0;return old;}
 void complete(const std::string& key,int packet){packets[next/2]=packet;int at=find(key);bool inserted=at<0;if(inserted){at=hash(key)%keys.size();while(!keys[at].empty())at=(at+1)%keys.size();count++;}keys[at]=key;values[at]=next;
  if(inserted&&count>static_cast<int>(keys.size())*75/100){auto oldKeys=keys;auto oldValues=values;keys.assign(keys.size()+4097,{});values.assign(keys.size(),0);for(size_t n=0;n<oldKeys.size();n++)if(!oldKeys[n].empty()){auto at=hash(oldKeys[n])%keys.size();while(!keys[at].empty())at=(at+1)%keys.size();keys[at]=oldKeys[n];values[at]=oldValues[n];}}
  next+=2;if(next>=4096)next%=4096;
 }
};
static int run(int argc,char** argv){
 if(argc!=3)return 2;FILE *in=nullptr,*out=nullptr;if(fopen_s(&in,argv[1],"rb")||fopen_s(&out,argv[2],"wb"))return 3;unsigned count;if(fread(&count,4,1,in)!=1||count!=8192)return 4;fwrite(&count,4,1,out);Cache cache;
 for(unsigned n=0;n<count;n++){
  Input p;if(fread(&p,sizeof p,1,in)!=1)return 5;char raw[7]={};int hit=-1,slot=-1,packet=0,old=0;
  if(p.reset)cache.reset();else{
   raw[0]=static_cast<char>(-p.height);raw[1]=static_cast<char>(p.weight+1);unsigned short family=static_cast<unsigned short>((((p.family&0xffc0)|0xc040)*2)|(p.family&0x7f));memcpy(raw+2,&family,2);unsigned short character=static_cast<unsigned short>(p.character);memcpy(raw+4,&character,2);
   std::string key(raw);int at=cache.find(key);hit=at>=0;if(hit){slot=cache.values[at];packet=cache.packets[slot/2];}else{old=cache.miss();slot=cache.next;packet=n+1;cache.complete(key,packet);}
  }
  unsigned char length=static_cast<unsigned char>(strlen(raw));unsigned h=Cache::hash(std::string(raw));fwrite(raw,7,1,out);fwrite(&length,1,1,out);fwrite(&h,4,1,out);
  int fields[]={hit,slot,packet,old,cache.next,cache.count,static_cast<int>(cache.keys.size())};fwrite(fields,sizeof fields,1,out);
 }
 for(size_t n=0;n<cache.keys.size();n++){unsigned long long key=0;if(!cache.keys[n].empty())memcpy(&key,cache.keys[n].data(),cache.keys[n].size());int length=static_cast<int>(cache.keys[n].size()),slot=length?cache.values[n]:-1;fwrite(&key,8,1,out);fwrite(&length,4,1,out);fwrite(&slot,4,1,out);}
 fwrite(cache.packets.data(),cache.packets.size()*4,1,out);fclose(in);fclose(out);return 0;
}
int main(int argc,char** argv){SetErrorMode(0x8003);try{return run(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned decorated cache probe: %s\n",e.what());return 90;}}
