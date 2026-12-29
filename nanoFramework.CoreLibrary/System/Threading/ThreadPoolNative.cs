//
// Copyright (c) .NET Foundation and Contributors
// See LICENSE file in the project root for full license information.
//

using System.Runtime.CompilerServices;

namespace System.Threading
{
    internal static class ThreadPoolNative
    {
        internal const int InfoMaxThreads = 0;
        internal const int InfoThreadCount = 1;
        internal const int InfoBusyThreads = 2;
        internal const int InfoPending = 3;
        internal const int InfoCompleted = 4;

        [MethodImpl(MethodImplOptions.InternalCall)]
        internal static extern void Enqueue(object callback, object state);

        [MethodImpl(MethodImplOptions.InternalCall)]
        internal static extern int GetInfo(int what);

        [MethodImpl(MethodImplOptions.InternalCall)]
        internal static extern bool SetMaxThreads(int maxThreads);
    }
}
