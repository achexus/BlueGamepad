#include "core.h"
#include <cmath>
#include <initializer_list>
#include <cstdio>
int main(){
    int n=0;
    for(int c:{-32768,-3400,0,360,32767})for(int d:{-1,1})for(int s:{0,1})
    for(int x=-32768;x<=32767;x++){
        float val=bg_value(x,c,d,s);
        if(!std::isfinite(val)||val>1||val<(s?-1:0)||(x==c&&val!=0))return 1;
        if(x<32767&&(bg_value(x+1,c,d,s)-val)*d<0)return 2;
        ++n;
    }
    float v[21]={};Report out{};
    if(bg_report(v,20,&out)||bg_report(nullptr,21,&out))return 3;
    v[0]=1;v[16]=-1;v[17]=1;v[11]=1;
    if(!bg_report(v,21,&out)||out.bits!=4096||out.lx!=-32767||out.ly!=-32767||out.rt!=255)return 4;
    v[1]=NAN;if(bg_report(v,21,&out)||out.bits)return 5;
    float a[]={4,2,3,1};if(bg_median(a,4)!=2.5f)return 6;
    std::printf("%d range and monotonicity cases passed\n",n);
}

