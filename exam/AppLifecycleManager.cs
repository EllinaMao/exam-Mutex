using System;
using System.Collections.Generic;
using System.Text;

namespace exam
{
    internal class AppLifecycleManager : IDisposable
    {
        private const string AppName = "0DD185A1-1EFC-4FFF-A469-7D772BBA36AB";//for single mutex copy
        private Mutex? _mutex = null;
        private bool _disposed = false;

        public bool IsSingleInstance { get; private set; }

        public AppLifecycleManager()
        {
            _mutex = new Mutex(true, AppName, out bool createdNew);
            IsSingleInstance = createdNew;
        }

        public void Release()
        {
            Dispose();//to clarity, mutex have Release method, so i created this one too
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            if (_mutex != null)
            {
                if (IsSingleInstance)
                {
                    try
                    {
                        _mutex.ReleaseMutex();
                    }
                    catch (Exception)
                    {
                    //ignore
                    }
                }
                // clear mutex
                _mutex.Dispose();
                _mutex = null;
            }

            _disposed = true;

            //no fin

            GC.SuppressFinalize(this);
        }
    }
}
