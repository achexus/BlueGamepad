#define BUILD_CORE
#include "core.h"
#include <algorithm>
#include <cmath>
API int bg_version(){return 1;}
API float bg_value(int raw,int center,int direction,int stick){
    if(direction!=1 && direction!=-1) return 0;
    const float d=(float(raw)-center)*direction;
    const float span=(direction*(d<0?-1:1)>0)?32767.f-center:32768.f+center;
    return std::clamp(d/std::max(1.f,span),stick?-1.f:0.f,1.f);
}
API float bg_median(float* data,int n){
    if(!data||n<=0)return 0;
    std::sort(data,data+n);
    return n%2?data[n/2]:(data[n/2-1]+data[n/2])/2;
}
API int bg_score(int delta,int axis,int hat,int index){
    const bool stick=index>=16&&index<20, arrow=index>=4&&index<=7;
    if(index<0||index>=28||(stick&&!axis)||(axis&&!stick&&!arrow&&index!=10&&index!=11))return 0;
    if(delta < -65535||delta>65535||std::abs(delta)<11500||(!axis&&delta<0))return 0;
    return std::abs(delta)+(arrow&&hat?90000:axis?0:50000);
}
API int bg_report(const float* v,int n,Report* out){
    if(!out)return 0;
    *out={};
    if(!v||n!=21)return 0;
    for(int i=0;i<n;i++)if(!std::isfinite(v[i])||v[i]>1||v[i]<(i>=16&&i<20?-1:0))return 0;
    constexpr uint16_t mask[]={4096,8192,16384,32768,1,8,2,4,256,512,0,0,32,16,64,128};
    for(int i=0;i<16;i++)if(v[i]>.5f)out->bits|=mask[i];
    if(v[20]>.5f)out->bits|=1024;
    out->lt=uint8_t(v[10]*255);out->rt=uint8_t(v[11]*255);
    out->lx=int16_t(v[16]*32767);out->ly=int16_t(-v[17]*32767);
    out->rx=int16_t(v[18]*32767);out->ry=int16_t(-v[19]*32767);
    return 1;
}
