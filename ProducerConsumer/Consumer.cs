using System.Collections.Concurrent;

namespace ProducerConsumer
{
    public class Consumer
    {
        private readonly BlockingCollection<int> _queue;
        private readonly object _consoleLock;
        private readonly ReportMode _reportMode;
        private int _consumed;

        public Consumer(BlockingCollection<int> queue, object consoleLock, ReportMode reportMode, ref int consumed)
        {
            _queue = queue;
            _consoleLock = consoleLock;
            _reportMode = reportMode;
            _consumed = consumed;
        }

        public void Consume(int consumerId)
        {
            foreach (var item in _queue.GetConsumingEnumerable())
            {
                Interlocked.Increment(ref _consumed);
                if (_reportMode == ReportMode.Verbose)
                {
                    lock (_consoleLock)
                    {
                        Console.WriteLine($"Consumer {consumerId} consumed item {item}");
                    }
                }
            }
            if (_reportMode == ReportMode.Verbose)
            {
                lock (_consoleLock)
                {
                    Console.WriteLine($"Consumer {consumerId} finished.");
                }
            }
        }
    }
}