using System.Collections.Concurrent;

namespace ProducerConsumer
{
    public class Scenario
    {
        private readonly int _itemsToProduce;
        private readonly int _producerCount;
        private readonly int _consumerCount;
        private readonly ReportMode _reportMode;
        private readonly BlockingCollection<int> _queue;
        private readonly object _consoleLock = new();
        private int _produced, _consumed;

        public Scenario(int itemsToProduce, int producerCount, int consumerCount, ReportMode reportMode)
        {
            _itemsToProduce = itemsToProduce;
            _producerCount = producerCount;
            _consumerCount = consumerCount;
            _reportMode = reportMode;
            _queue = new BlockingCollection<int>(boundedCapacity: 100);
        }

        public void Run()
        {
            var producers = new Task[_producerCount];
            var consumers = new Task[_consumerCount];

            int itemsPerProducer = _itemsToProduce / _producerCount;
            int remaining = _itemsToProduce % _producerCount;

            // Start producers
            for (int i = 0; i < _producerCount; i++)
            {
                int count = itemsPerProducer + (i == 0 ? remaining : 0);
                producers[i] = Task.Run(() => new Producer(_queue, _consoleLock, _reportMode, ref _produced).Produce(count, i + 1));
            }

            // Start consumers
            for (int i = 0; i < _consumerCount; i++)
            {
                consumers[i] = Task.Run(() => new Consumer(_queue, _consoleLock, _reportMode, ref _consumed).Consume(i + 1));
            }

            Task.WaitAll(producers);
            _queue.CompleteAdding();
            Task.WaitAll(consumers);

            lock (_consoleLock)
            {
                Console.WriteLine($"Produced: {_produced}, Consumed: {_consumed}");
                Console.WriteLine(_produced == _consumed ? "All balances are good." : "Bad balances detected!");
            }
        }
    }
}