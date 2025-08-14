using ConsoleApp1;

namespace TestApp1
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public async Task TestEtcd()
        {
            Console.WriteLine("\nstart etcd...");
            Console.WriteLine("etcd listen localhost:2379");

            var etcdTest = new EtcdTest("http://localhost:2379");
            await etcdTest.RunTestAsync();
     
            Console.WriteLine("etcd end");

        }

        [TestMethod]
        public async Task TestNats()
        {
            Console.WriteLine("\n开始NATS测试...");
            Console.WriteLine("注意：请确保NATS服务已在localhost:4222运行");
            var natsTest = new NatsTest();
            await natsTest.RunTestAsync();

            Console.WriteLine("NATS测试完成");
        }

        [TestMethod]
        public async Task TestRedis()
        {

            // 运行Redis测试用例
            Console.WriteLine("\n开始Redis测试...");
            Console.WriteLine("注意：请确保Redis服务已在localhost:6379运行");
            var redisTest = new RedisTest();
            await redisTest.RunTestAsync();
            Console.WriteLine("Redis测试完成");
        }
    }
}