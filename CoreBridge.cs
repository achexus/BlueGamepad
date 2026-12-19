using System;
using System.Runtime.InteropServices;

partial class Studio {
    static class Core {
        const string Dll = "BlueGamepadCore.dll";
        [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]
        internal static extern int bg_version();
        [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]
        internal static extern float bg_value(int raw,int center,int direction,int stick);
        [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]
        internal static extern float bg_median([In] float[] scratch,int count);
        [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]
        internal static extern int bg_score(int delta,int axis,int hat,int index);
        [DllImport(Dll,CallingConvention=CallingConvention.Cdecl)]
        internal static extern int bg_report([In] float[] values,int count,out XState report);
    }
    readonly float[] normalized = new float[21];
    XState BuildReport(){
        for(int i=0;i<normalized.Length;i++) normalized[i]=Output(i);
        XState result;
        if(Core.bg_report(normalized,normalized.Length,out result)!=1)
            throw new InvalidOperationException("Invalid gamepad report");
        return result;
    }
}
