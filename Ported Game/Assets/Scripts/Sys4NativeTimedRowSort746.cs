using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
//425450and its eight reviewed helpers: signed two-word keys,whole16byte rows.
//Valid owned rows only;this is not native malformed-pointer/allocation parity.
internal static class Sys4NativeTimedRowSort746
{
    private const int InsertionLimit=0x20; //425466
    private const int MedianDistanceLimit=0x28; //4244D1,inclusive endpoint distance
    private const int SampleDivisor=8; //4244DF
    private static bool Less(Sys4TimedBranchRecord a,Sys4TimedBranchRecord b)=>
        a.Timestamp<b.Timestamp||a.Timestamp==b.Timestamp&&a.Second<b.Second;
    private static void Swap(List<Sys4TimedBranchRecord> rows,int a,int b)
    {var value=rows[a];rows[a]=rows[b];rows[b]=value;}
    internal static void Sort(List<Sys4TimedBranchRecord> rows)
    {if(rows==null)throw new ArgumentNullException(nameof(rows));Range(rows,0,rows.Count,rows.Count);}
    private static void Range(List<Sys4TimedBranchRecord> rows,int first,int last,int budget)
    {
        while(last-first>InsertionLimit&&budget>0)
        {
            Partition(rows,first,last,out int lower,out int upper);
            budget=budget/2+(budget/2)/2; //42547F..425492
            if(lower-first<last-upper){Range(rows,first,lower,budget);first=upper;}
            else{Range(rows,upper,last,budget);last=lower;}
        }
        if(last-first>InsertionLimit)Heap(rows,first,last);
        else Insertion(rows,first,last);
    }
    private static void Insertion(List<Sys4TimedBranchRecord> rows,int first,int last)
    {
        for(int next=first+1;next<last;next++)
        {
            var value=rows[next];int hole=next;
            while(hole>first&&Less(value,rows[hole-1])){rows[hole]=rows[hole-1];hole--;}
            rows[hole]=value;
        }
    }
    private static void Three(List<Sys4TimedBranchRecord> rows,int first,int middle,int last)
    {
        //423940strict swaps:first/middle,middle/last,first/middle.
        if(Less(rows[middle],rows[first]))Swap(rows,first,middle);
        if(Less(rows[last],rows[middle]))Swap(rows,middle,last);
        if(Less(rows[middle],rows[first]))Swap(rows,first,middle);
    }
    private static void Median(List<Sys4TimedBranchRecord> rows,int first,int middle,int last)
    {
        if(last-first>MedianDistanceLimit)
        {
            int step=(last-first+1)/SampleDivisor;
            Three(rows,first,first+step,first+2*step);
            Three(rows,middle-step,middle,middle+step);
            Three(rows,last-2*step,last-step,last);
            Three(rows,first+step,middle,last-step);
        }
        else Three(rows,first,middle,last);
    }
    private static void Partition(List<Sys4TimedBranchRecord> rows,int first,int last,out int lower,out int upper)
    {
        lower=first+(last-first)/2;Median(rows,first,lower,last-1);upper=lower+1;
        while(first<lower&&!Less(rows[lower-1],rows[lower])&&!Less(rows[lower],rows[lower-1]))lower--;
        while(upper<last&&!Less(rows[upper],rows[lower])&&!Less(rows[lower],rows[upper]))upper++;
        int scanRight=upper,scanLeft=lower;
        while(true)
        {
            for(;scanRight<last;scanRight++)
            {
                if(Less(rows[lower],rows[scanRight]))continue;
                if(Less(rows[scanRight],rows[lower]))break;
                if(upper!=scanRight)Swap(rows,upper,scanRight);upper++;
            }
            for(;first<scanLeft;scanLeft--)
            {
                if(Less(rows[scanLeft-1],rows[lower]))continue;
                if(Less(rows[lower],rows[scanLeft-1]))break;
                lower--;if(lower!=scanLeft-1)Swap(rows,lower,scanLeft-1);
            }
            if(scanLeft==first)
            {
                if(scanRight==last)return;
                if(upper!=scanRight)Swap(rows,lower,upper);
                Swap(rows,lower,scanRight);upper++;lower++;scanRight++;
            }
            else if(scanRight==last)
            {
                scanLeft--;lower--;if(scanLeft!=lower)Swap(rows,scanLeft,lower);
                upper--;Swap(rows,lower,upper);
            }
            else{scanLeft--;Swap(rows,scanRight,scanLeft);scanRight++;}
        }
    }
    private static void Push(List<Sys4TimedBranchRecord> rows,int first,int hole,int top,Sys4TimedBranchRecord value)
    {
        while(hole>top)
        {
            int parent=(hole-1)/2;
            if(!Less(rows[first+parent],value))break;
            rows[first+hole]=rows[first+parent];hole=parent;
        }
        rows[first+hole]=value;
    }
    private static void Adjust(List<Sys4TimedBranchRecord> rows,int first,int hole,int count,Sys4TimedBranchRecord value)
    {
        int top=hole,child=2*hole+2;
        while(child<count)
        {
            //418F6A..418F79:equal children select right,not left.
            if(Less(rows[first+child],rows[first+child-1]))child--;
            rows[first+hole]=rows[first+child];hole=child;child=2*hole+2;
        }
        if(child==count){rows[first+hole]=rows[first+count-1];hole=count-1;}
        Push(rows,first,hole,top,value);
    }
    private static void Heap(List<Sys4TimedBranchRecord> rows,int first,int last)
    {
        int count=last-first;
        for(int parent=count/2-1;parent>=0;parent--)Adjust(rows,first,parent,count,rows[first+parent]);
        while(count>1)
        {var value=rows[first+count-1];rows[first+count-1]=rows[first];count--;Adjust(rows,first,0,count,value);}
    }
    //Pure helper-contract entry points,not gameplay/save/adoption capabilities.
    internal static void HeapForContract746(List<Sys4TimedBranchRecord> rows)=>Heap(rows,0,rows.Count);
    internal static void SortBudgetForContract746(List<Sys4TimedBranchRecord> rows,int budget)=>Range(rows,0,rows.Count,budget);
}
}
