//Owned numeric45CFF0 behavior probe. No original process/code loaded.
#include <windows.h>
#include <cstdint>
#include <cstdio>
struct Input{std::int32_t h[16];std::uint8_t bitmap[96];std::uint32_t pixels[192];};
static_assert(sizeof(Input)==928,"Captured bitmap/metric/logical RGBA packet");
static void draw(Input& in){
 const auto* h=in.h;const auto format=h[0],stride=h[1];const auto color=std::uint32_t(h[12]);
 for(int row=0;row<h[3];row++)for(int column=0;column<h[2];column++){
  unsigned coverage;
  if(format==1)coverage=((in.bitmap[row*stride+column/8]>>(7-column%8))&1)*255;
  else coverage=unsigned(in.bitmap[row*stride+column])*255/(format==6?65:17);
  if(!coverage)continue;
  const int x=h[4]+column+h[6],y=row-h[5]+h[7];
  if(x<h[8]||x>=h[10]||y<h[9]||y>=h[11])continue;
  auto& destination=in.pixels[y*16+x];const unsigned oldAlpha=destination>>24;
  std::uint32_t output=(coverage>oldAlpha?coverage:oldAlpha)<<24;
  for(int shift=0;shift<24;shift+=8){
   unsigned channel=(color>>shift)&255;
   if(coverage!=255&&oldAlpha)channel=(((destination>>shift)&255)*(255-coverage)+channel*coverage)/255;
   output|=channel<<shift;
  }
  destination=output;
 }
}
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 std::uint32_t count;if(fread(&count,4,1,input)!=1||count!=512)return 4;fwrite(&count,4,1,output);
 for(unsigned n=0;n<count;n++){Input row;if(fread(&row,sizeof(row),1,input)!=1)return 5;draw(row);if(fwrite(row.pixels,sizeof(row.pixels),1,output)!=1)return 6;}
 fclose(input);fclose(output);return 0;
}
