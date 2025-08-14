using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NATS.Client;

namespace ConsoleApp1
{
    public class NatsTest
    {
        private readonly IConnection _connection;
        private const string NatsHost = "localhost";
        private const int NatsPort = 4222;
        private readonly string _url;

        public NatsTest(string host = NatsHost, int port = NatsPort)
        {
            // 构建NATS服务器URL
            _url = $"nats://{host}:{port}";
            
            try
            {
                // 创建连接选项
                var opts = ConnectionFactory.GetDefaultOptions();
                opts.Url = _url;
                
                // 创建NATS连接
                _connection = new ConnectionFactory().CreateConnection(opts);
                Console.WriteLine($"已成功连接到NATS服务器: {_url}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"连接NATS服务器失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 发布消息到指定主题
        /// </summary>
        /// <param name="subject">主题</param>
        /// <param name="message">消息内容</param>
        public void PublishMessage(string subject, string message)
        {
            try
            {
                Console.WriteLine($"正在发布消息 - 主题: {subject}, 内容: {message}");
                _connection.Publish(subject, Encoding.UTF8.GetBytes(message));
                Console.WriteLine($"消息发布成功");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发布消息失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 订阅主题并接收消息
        /// </summary>
        /// <param name="subject">主题</param>
        /// <param name="timeout">超时时间(毫秒)</param>
        /// <returns>接收到的消息</returns>
        public string SubscribeAndReceive(string subject, int timeout = 5000)
        {
            string receivedMessage = null;
            var waitHandle = new AutoResetEvent(false);

            try
            {
                Console.WriteLine($"正在订阅主题: {subject}");
                
                // 创建订阅
                IAsyncSubscription subscription = _connection.SubscribeAsync(subject);
                
                // 设置消息处理程序
                subscription.MessageHandler += (sender, args) =>
                {
                    receivedMessage = Encoding.UTF8.GetString(args.Message.Data);
                    Console.WriteLine($"收到消息 - 主题: {args.Message.Subject}, 内容: {receivedMessage}");
                    waitHandle.Set(); // 收到消息后释放等待句柄
                };
                
                // 开始接收消息
                subscription.Start();
                
                // 等待接收消息或超时
                Console.WriteLine($"等待接收消息，超时时间: {timeout}毫秒");
                bool received = waitHandle.WaitOne(timeout);
                
                if (!received)
                {
                    Console.WriteLine("等待消息超时");
                    return null;
                }
                
                return receivedMessage;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"订阅或接收消息失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 异步发布和接收消息
        /// </summary>
        /// <param name="subject">主题</param>
        /// <param name="message">要发送的消息</param>
        /// <param name="timeout">超时时间(毫秒)</param>
        /// <returns>接收到的消息</returns>
        public async Task<string> PublishAndReceiveAsync(string subject, string message, int timeout = 5000)
        {
            // 使用任务完成源来等待响应
            var tcs = new TaskCompletionSource<string>();
            
            try
            {
                // 创建订阅
                IAsyncSubscription subscription = _connection.SubscribeAsync(subject);
                
                // 设置消息处理程序
                subscription.MessageHandler += (sender, args) =>
                {
                    string receivedMsg = Encoding.UTF8.GetString(args.Message.Data);
                    Console.WriteLine($"收到消息 - 主题: {args.Message.Subject}, 内容: {receivedMsg}");
                    tcs.TrySetResult(receivedMsg);
                };
                
                // 开始接收消息
                subscription.Start();
                
                // 发布消息
                Console.WriteLine($"正在发布消息 - 主题: {subject}, 内容: {message}");
                _connection.Publish(subject, Encoding.UTF8.GetBytes(message));
                
                // 等待接收消息或超时
                var timeoutTask = Task.Delay(timeout);
                var completedTask = await Task.WhenAny(tcs.Task, timeoutTask);
                
                if (completedTask == timeoutTask)
                {
                    Console.WriteLine("等待消息超时");
                    return null;
                }
                
                return await tcs.Task;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发布和接收消息失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 运行测试用例
        /// </summary>
        public async Task RunTestAsync()
        {
            try
            {
                // 测试数据
                string testSubject = "test.subject";
                string testMessage = "测试消息_" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                Console.WriteLine("\n===== 测试1：发布和订阅消息 =====");
                // 创建订阅并发布消息
                Task<string> receiveTask = Task.Run(() => SubscribeAndReceive(testSubject));
                // 稍微延迟确保订阅已经建立
                await Task.Delay(500);
                // 发布消息
                PublishMessage(testSubject, testMessage);
                // 等待接收消息
                string receivedMessage = await receiveTask;
                // 验证结果
                Console.WriteLine($"验证结果: {receivedMessage == testMessage}");

                Console.WriteLine("\n===== 测试2：异步发布和接收 =====");
                // 使用异步方法同时发布和接收
                string testMessage2 = "异步测试消息_" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string receivedMessage2 = await PublishAndReceiveAsync("test.async", testMessage2);
                // 验证结果
                Console.WriteLine($"验证结果: {receivedMessage2 == testMessage2}");

                Console.WriteLine("\n===== NATS测试完成 =====");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"测试过程中发生错误: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
            finally
            {
                // 关闭连接
                _connection?.Drain();
                _connection?.Close();
            }
        }

        public Task ReTask()
        {
            return RunTestAsync();
        }
        public async void TTask(Task ts)
        {
            await ts.WaitAsync(TimeSpan.FromSeconds(1));
        }

        public void RRR()
        {
            var ts =  ReTask();
            TTask(ts);
        }
    }
}