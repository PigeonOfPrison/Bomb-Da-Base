using Unity.Collections;

namespace Dolkara.Utilities
{
    public struct NativePriorityQueue<T> where T : unmanaged, System.IComparable<T>
    {
        private NativeList<T> heap;

        public void Offer(T item)
        {

        }

        // public T Poll()
        // {
            
        // }

        // public T Peek()
        // {

        // }
    }
}
