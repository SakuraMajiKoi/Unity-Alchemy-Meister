// Clean-room execution of owned decoded integer words. No game data, host,
// timers, audio, RNG, strings, managers, allocations or retained pointers.
#include <cstdint>
#include <climits>

struct Operand { uint32_t type,value; };
struct Instruction {uint32_t opcode;int32_t next,count;Operand operands[5];};
struct Pointer {uint32_t present,global,index;};
struct Result {int32_t executed,offset,jumps,conditional,pointer2d,calls,returns,stackCount,maxDepth,insertions;};
static_assert(sizeof(Instruction)==52&&sizeof(Pointer)==12&&sizeof(Result)==40,"Owned ABI layout");
extern "C" __declspec(dllexport) int __cdecl sys4_integer_abi(){return 3;}
static constexpr uint32_t Sys4HeaderBytes=60; // Sys4Header.Size, decoded word-address contract
static constexpr int NativeReturnCapacity=256; // Existing native/managed local call limit

struct Store
{
    int32_t* globals;uint32_t globalCount;uint8_t* globalPresence;
    int32_t* locals;uint32_t localCount;uint8_t* localPresence;
    Pointer* globalPointers;uint32_t globalPointerCount;
    Pointer* localPointers;uint32_t localPointerCount;
    uint32_t* insertionWords;int insertionCapacity;Result* result;
    bool address(Operand arg,Pointer& result)
    {
        if(arg.type==3||arg.type==9){result={1,arg.type==3?1u:0u,arg.value};return true;}
        Pointer* entries=arg.type==6?globalPointers:arg.type==12?localPointers:nullptr;
        const auto count=arg.type==6?globalPointerCount:localPointerCount;
        if(!entries||arg.value>=count||!entries[arg.value].present)return false;
        result=entries[arg.value];return true;
    }
    bool read(Operand arg,int32_t& value)
    {
        if(arg.type==0){value=static_cast<int32_t>(arg.value);return true;}
        Pointer target;
        if(!address(arg,target)||target.index>=(1u<<24))return false;
        const auto count=target.global?globalCount:localCount;
        value=target.index<count?(target.global?globals:locals)[target.index]:0;
        return true;
    }
    bool write(Operand arg,int32_t value)
    {
        Pointer target;if(!address(arg,target))return false;
        const auto count=target.global?globalCount:localCount;
        const auto present=target.global?globalPresence:localPresence;
        if(target.index>=count)return false;
        if(!present[target.index])
        {
            if(result->insertions>=insertionCapacity)return false;
            const auto slot=result->insertions++;
            insertionWords[slot*2]=target.global;insertionWords[slot*2+1]=target.index;
            present[target.index]=1;
        }
        (target.global?globals:locals)[target.index]=value;return true;
    }
    bool assign(Operand arg,Pointer target)
    {
        auto entries=arg.type==6?globalPointers:arg.type==12?localPointers:nullptr;
        const auto count=arg.type==6?globalPointerCount:localPointerCount;
        if(!entries||arg.value>=count)return false;
        entries[arg.value]=target;return true;
    }
};

extern "C" __declspec(dllexport) void __cdecl sys4_integer_run(
    const Instruction* records,int recordCount,const int32_t* words,int wordCount,
    int32_t* global,int globalCount,uint8_t* globalPresence,
    int32_t* local,int localCount,uint8_t* localPresence,
    Pointer* globalPointers,int globalPointerCount,Pointer* localPointers,int localPointerCount,
    int32_t* stack,int stackCount,uint32_t* insertionWords,int insertionCapacity,int offset,int limit,Result* result)
{
    Store store{global,static_cast<uint32_t>(globalCount),globalPresence,local,static_cast<uint32_t>(localCount),
        localPresence,globalPointers,static_cast<uint32_t>(globalPointerCount),localPointers,static_cast<uint32_t>(localPointerCount),
        insertionWords,insertionCapacity,result};
    *result={0,offset,0,0,0,0,0,stackCount,stackCount,0};
    while(result->executed<limit)
    {
        const auto word=static_cast<uint32_t>(result->offset)>>2;
        if((result->offset&3)||word>=static_cast<uint32_t>(wordCount))return;
        const auto index=words[word]-1;if(index<0||index>=recordCount)return;
        const auto& instruction=records[index];const auto op=instruction.opcode;
        const auto* args=instruction.operands;auto next=instruction.next;
        if(op>=0x50&&op<=0x5f)
        {
            if(instruction.count!=(op==0x55?2:3))return;
            int32_t left,right=0,value;if(!store.read(args[1],left))return;
            if(op!=0x55&&!store.read(args[2],right))return;
            const auto uleft=static_cast<uint32_t>(left),uright=static_cast<uint32_t>(right);
            switch(op)
            {
            case 0x50:value=static_cast<int32_t>(uleft+uright);break;
            case 0x51:value=static_cast<int32_t>(uleft-uright);break;
            case 0x52:value=static_cast<int32_t>(uleft*uright);break;
            case 0x53:case 0x54:
                if(right==0||(left==INT_MIN&&right==-1))return;
                value=op==0x53?left/right:left%right;break;
            case 0x55:value=left;break;
            case 0x56:value=left&right;break;
            case 0x57:value=left|right;break;
            case 0x58:value=left>>(uright&31);break;
            case 0x59:value=static_cast<int32_t>(uleft<<(uright&31));break;
            case 0x5a:value=left==right;break;case 0x5b:value=left!=right;break;
            case 0x5c:value=left<right;break;case 0x5d:value=left<=right;break;
            case 0x5e:value=left>right;break;case 0x5f:value=left>=right;break;
            default:return;
            }
            if(!store.write(args[0],value))return;
        }
        else if(op==0x61||op==0x62||op==0x12c)
        {
            if(instruction.count!=(op==0x12c?5:3))return;
            int32_t index=0;
            if(op==0x12c)
            {
                int32_t row,width,column;
                if(!store.read(args[3],row)||!store.read(args[2],width)||!store.read(args[4],column))return;
                index=static_cast<int32_t>(static_cast<uint32_t>(row)*static_cast<uint32_t>(width)+static_cast<uint32_t>(column));
            }
            else {if(!store.read(args[2],index))return;if(op==0x62)index=static_cast<int32_t>(0u-static_cast<uint32_t>(index));}
            Pointer address;if(!store.address(args[1],address))return;
            address.index+=static_cast<uint32_t>(index);
            if(!store.assign(args[0],address))return;
            if(op==0x12c)result->pointer2d++;
        }
        else if(op==0x8c||op==0xa0)
        {
            if(instruction.count!=(op==0xa0?3:1))return;
            int32_t target;
            if(op==0xa0)
            {int32_t condition;if(!store.read(args[0],condition)||!store.read(args[condition!=0?1:2],target))return;}
            else if(!store.read(args[0],target))return;
            if(target!=-1){next=static_cast<int32_t>(Sys4HeaderBytes+static_cast<uint32_t>(target)*4u);result->jumps++;}
            if(op==0xa0)result->conditional++;
        }
        else if(op==0x8f)
        {
            if(instruction.count!=1)return;
            int32_t target;if(!store.read(args[0],target))return;
            if(target!=-1)
            {
                if(result->stackCount>=NativeReturnCapacity)return;
                stack[result->stackCount++]=next;result->calls++;
                if(result->stackCount>result->maxDepth)result->maxDepth=result->stackCount;
                next=static_cast<int32_t>(Sys4HeaderBytes+static_cast<uint32_t>(target)*4u);
            }
        }
        else if(op==0x5)
        {
            if(instruction.count!=0||result->stackCount==0)return;
            next=stack[--result->stackCount];result->returns++;
        }
        else return;
        result->executed++;result->offset=next;
    }
}
