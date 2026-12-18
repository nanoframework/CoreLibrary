// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace System.Runtime.ExceptionServices
{
    using CompilerServices;

    /// <summary>
    /// Represents an exception whose state is captured at a certain point in code.
    /// </summary>
    public sealed class ExceptionDispatchInfo
    {
        // these fields are required in the native end
        private readonly Exception _exception;
        private readonly object _stackTrace;

        private ExceptionDispatchInfo(Exception source)
        {
            _exception = source;
            _stackTrace = source._stackTrace;
        }

        /// <summary>
        /// Gets the exception that is represented by the current instance.
        /// </summary>
        public Exception SourceException
        {
            get { return _exception; }
        }

        /// <summary>
        /// Creates an <see cref="ExceptionDispatchInfo"/> object that represents the specified exception at the current point in code.
        /// </summary>
        /// <param name="source">The exception whose state is captured.</param>
        /// <returns>An object that represents the specified exception at the current point in code.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> is null.</exception>
        public static ExceptionDispatchInfo Capture(Exception source)
        {
            if (source == null)
            {
                throw new ArgumentNullException();
            }

            return new ExceptionDispatchInfo(source);
        }

        /// <summary>
        /// Throws the exception that is represented by the current object, after restoring the state that was captured.
        /// </summary>
        [MethodImpl(MethodImplOptions.InternalCall)]
        public extern void Throw();
    }
}
