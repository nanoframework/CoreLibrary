// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace System.Threading
{
    using Runtime.CompilerServices;
    // After much discussion, we decided the Interlocked class doesn't need
    // any HPA's for synchronization or external threading.  They hurt C#'s
    // codegen for the yield keyword, and arguably they didn't protect much.
    // Instead, they penalized people (and compilers) for writing threadsafe
    // code.
    /// <summary>
    /// Provides atomic operations for variables that are shared by multiple threads.
    /// </summary>
    public static class Interlocked
    {
        /// <summary>
        /// Increments a specified variable and stores the result, as an atomic operation.
        /// </summary>
        /// <param name="location">The variable whose value is to be incremented.</param>
        /// <returns>The incremented value.</returns>
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern int Increment(ref int location);

        /// <summary>
        /// Decrements a specified variable and stores the result, as an atomic operation.
        /// </summary>
        /// <param name="location">The variable whose value is to be decremented.</param>
        /// <returns>The decremented value.</returns>
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern int Decrement(ref int location);

        /// <summary>
        /// Sets a 32-bit signed integer to a specified value and returns the original value, as an atomic operation.
        /// </summary>
        /// <param name="location1">The variable to set to the specified value.</param>
        /// <param name="value">The value to which the location1 parameter is set.</param>
        /// <returns>The original value of location1.</returns>
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern int Exchange(ref int location1, int value);

        /// <summary>
        /// Compares two 32-bit signed integers for equality and, if they are equal, replaces the first value.
        /// </summary>
        /// <param name="location1">The destination, whose value is compared with comparand and possibly replaced.</param>
        /// <param name="value">The value that replaces the destination value if the comparison results in equality.</param>
        /// <param name="comparand">The value that is compared to the value at location1.</param>
        /// <returns>The original value in location1.</returns>
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern int CompareExchange(ref int location1, int value, int comparand);

        /// <summary>
        /// Sets an object to a specified value and returns a reference to the original object, as an atomic operation.
        /// </summary>
        /// <param name="location1">The variable to set to the specified value.</param>
        /// <param name="value">The value to which the location1 parameter is set.</param>
        /// <returns>The original value of location1.</returns>
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern object Exchange(ref object location1, object value);

        /// <summary>
        /// Compares two objects for reference equality and, if they are equal, replaces the first object.
        /// </summary>
        /// <param name="location1">The destination, whose value is compared with comparand and possibly replaced.</param>
        /// <param name="value">The value that replaces the destination value if the comparison results in equality.</param>
        /// <param name="comparand">The object that is compared to the object at location1.</param>
        /// <returns>The original value in location1.</returns>
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern object CompareExchange(ref object location1, object value, object comparand);

        /// <summary>
        /// Sets a variable of the specified type to a value and returns the original value, as an atomic operation.
        /// </summary>
        /// <typeparam name="T">The type of the variable.</typeparam>
        /// <param name="location1">The variable to set to the specified value.</param>
        /// <param name="value">The value to which the location1 parameter is set.</param>
        /// <returns>The original value of location1.</returns>
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern T Exchange<T>(ref T location1, T value) where T : class;

        /// <summary>
        /// Compares two instances of the specified reference type for reference equality and, if they are equal, replaces the first one.
        /// </summary>
        /// <typeparam name="T">The type of the variables.</typeparam>
        /// <param name="location1">The destination, whose value is compared with comparand and possibly replaced.</param>
        /// <param name="value">The value that replaces the destination value if the comparison results in equality.</param>
        /// <param name="comparand">The value that is compared to the value at location1.</param>
        /// <returns>The original value in location1.</returns>
        [MethodImpl(MethodImplOptions.InternalCall)]
        public static extern T CompareExchange<T>(ref T location1, T value, T comparand) where T : class;
    }
}
