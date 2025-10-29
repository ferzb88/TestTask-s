using Castle.Core.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Test_2
{
    static class Server
    {
        private static readonly ReaderWriterLockSlim _lock;
        static Server()
        {
            _lock = new ReaderWriterLockSlim();
        }
        static  int Count { get; set; }
        static public void GetCount()
        {
            _lock.EnterReadLock();
            try
            {
                Console.WriteLine(Count);
            }
            finally
            {
                _lock?.ExitReadLock();
            }
        }
        static public void AddToCount(int count)
        {
            _lock.EnterWriteLock();
            try
            {
                Count += count;
            }
            finally
            {
                _lock.ExitWriteLock();
            }

        }
    }
}
