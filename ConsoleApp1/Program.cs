// See https://aka.ms/new-console-template for more information
using ClassLibrary1;
using ConsoleApp1;

Console.WriteLine("Hello, World!" + Class1.GetStr());
//await PluginTest();



//测试插件
async Task PluginTest() {
    // 运行etcd测试用例
    Console.WriteLine("\n开始etcd测试...");
    Console.WriteLine("注意：请确保etcd服务已在localhost:2379运行");

    var etcdTest = new EtcdTest("http://localhost:2379");
    await etcdTest.RunTestAsync();

    Console.WriteLine("etcd测试完成");


    Console.WriteLine("\n开始NATS测试...");
    Console.WriteLine("注意：请确保NATS服务已在localhost:4222运行");  
    var natsTest = new NatsTest();
    await natsTest.RunTestAsync();

    Console.WriteLine("NATS测试完成");

    // 运行Redis测试用例
    Console.WriteLine("\n开始Redis测试...");
    Console.WriteLine("注意：请确保Redis服务已在localhost:6379运行");
    var redisTest = new RedisTest();
    await redisTest.RunTestAsync();
    Console.WriteLine("Redis测试完成");


    Console.WriteLine("按任意键退出...");
    Console.ReadKey();



}
