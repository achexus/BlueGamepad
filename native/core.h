#pragma once
#include <cstdint>
struct Report {
    uint32_t packet;
    uint16_t bits;
    uint8_t lt, rt;
    int16_t lx, ly, rx, ry;
};
static_assert(sizeof(Report)==16);
#ifdef BUILD_CORE
#define API extern "C" __declspec(dllexport)
#else
#define API extern "C" __declspec(dllimport)
#endif
API int bg_version();
API float bg_value(int raw,int center,int direction,int stick);
API float bg_median(float* scratch,int count);
API int bg_score(int delta,int axis,int hat,int index);
API int bg_report(const float* values,int count,Report* out);
