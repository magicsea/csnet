using System;
using System.Threading.Tasks;
using dotnet_etcd;
using Etcdserverpb;
using Grpc.Core;

namespace ConsoleApp1
{
    public class EtcdTest
    {
        private readonly EtcdClient _client;
        private const string EtcdHost = "localhost";
        private const int EtcdPort = 2379;

        public EtcdTest(string host = EtcdHost)
        {
            // 创建etcd客户端连接
            _client = new EtcdClient(host, configureChannelOptions: (options =>
            {
                options.Credentials = ChannelCredentials.Insecure;
            }));
        }

        /// <summary>
        /// 向etcd写入数据
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <returns>写入结果</returns>
        public async Task<PutResponse> WriteDataAsync(string key, string value)
        {
            Console.WriteLine($"正在写入数据 - 键: {key}, 值: {value}");
            var response = await _client.PutAsync(key, value);
            Console.WriteLine($"数据写入成功");
            return response;
        }

        /// <summary>
        /// 从etcd读取数据
        /// </summary>
        /// <param name="key">键</param>
        /// <returns>读取的值</returns>
        public async Task<string> ReadDataAsync(string key)
        {
            Console.WriteLine($"正在读取键: {key} 的数据");
            var response = await _client.GetAsync(key);
            
            if (response.Kvs.Count > 0)
            {
                var value = response.Kvs[0].Value.ToStringUtf8();
                Console.WriteLine($"读取成功 - 键: {key}, 值: {value}");
                return value;
            }
            
            Console.WriteLine($"未找到键: {key} 的数据");
            return null;
        }

        /// <summary>
        /// 删除etcd中的数据
        /// </summary>
        /// <param name="key">键</param>
        /// <returns>删除结果</returns>
        public async Task<DeleteRangeResponse> DeleteDataAsync(string key)
        {
            Console.WriteLine($"正在删除键: {key} 的数据");
            var response = await _client.DeleteAsync(key);
            Console.WriteLine($"删除成功 - 键: {key}");
            return response;
        }

        /// <summary>
        /// 运行测试用例
        /// </summary>
        public async Task RunTestAsync()
        {
            try
            {
                // 测试数据
                string testKey = "test_key";
                string testValue = "测试数据_" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                
                // 写入数据
                await WriteDataAsync(testKey, testValue);

                // 读取数据
                string readValue = await ReadDataAsync(testKey);
                Console.WriteLine($"验证结果: {readValue == testValue}");

                // 删除数据
                await DeleteDataAsync(testKey);

                // 确认数据已删除
                string deletedValue = await ReadDataAsync(testKey);
                Console.WriteLine($"删除验证: {deletedValue == null}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"测试过程中发生错误: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }
    }
}