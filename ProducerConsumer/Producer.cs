using System.Collections.Concurrent;

namespace ProducerConsumer
{
    public class Producer
    {
        private readonly BlockingCollection<int> _queue;
        private readonly object _consoleLock;
        private readonly ReportMode _reportMode;
        private int _produced;

        public Producer(BlockingCollection<int> queue, object consoleLock, ReportMode reportMode, ref int produced)
        {
            _queue = queue;
            _consoleLock = consoleLock;
            _reportMode = reportMode;
            _produced = produced;
        }

        public void Produce(int count, int producerId)
        {
            for (int i = 0; i < count; i++)
            {
                _queue.Add(i);
                Interlocked.Increment(ref _produced);
                if (_reportMode == ReportMode.Verbose)
                {
                    lock (_consoleLock)
                    {
                        Console.WriteLine($"Producer {producerId} produced item {i}");
                    }
                }
            }
            if (_reportMode == ReportMode.Verbose)
            {
                lock (_consoleLock)
                {
                    Console.WriteLine($"Producer {producerId} finished.");
                }
            }
        }
    }
}