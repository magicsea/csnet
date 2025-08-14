# ConsoleApp1 项目API文档
## 项目概述
ConsoleApp1是一个.NET 6.0控制台应用程序，用于测试与多种数据存储和消息系统的交互。项目包含以下主要组件：

- Etcd测试 ：与Etcd键值存储系统的交互
- NATS测试 ：与NATS消息系统的发布/订阅交互
- Redis测试 ：与Redis数据库的多种数据类型操作
## 项目依赖
项目使用以下NuGet包：

- dotnet-etcd (7.2.0) - Etcd客户端库
- EtcdNetCore (1.0.0) - Etcd辅助库
- NATS.Client (1.1.8) - NATS客户端库
- StackExchange.Redis (2.8.58) - Redis客户端库
同时引用了本地项目 ClassLibrary1 。

## 类库参考
### ClassLibrary1.Class1
提供基础功能的静态类。
 方法
- static string GetStr() - 返回字符串"abc"。
## 主要组件
### 1. EtcdTest 类
提供与Etcd键值存储系统交互的功能。
 构造函数
- EtcdTest(string host = "localhost") - 创建EtcdTest实例并连接到指定主机的Etcd服务器（默认端口2379）。 方法
- Task<PutResponse> WriteDataAsync(string key, string value) - 向Etcd写入键值对数据。
- Task<string> ReadDataAsync(string key) - 从Etcd读取指定键的数据。
- Task<DeleteRangeResponse> DeleteDataAsync(string key) - 删除Etcd中指定键的数据。
- Task RunTestAsync() - 运行Etcd测试用例，包括写入、读取和删除操作。
### 2. NatsTest 类
提供与NATS消息系统交互的功能，支持发布/订阅模式。
 构造函数
- NatsTest(string host = "localhost", int port = 4222) - 创建NatsTest实例并连接到指定主机和端口的NATS服务器。 方法
- void PublishMessage(string subject, string message) - 向指定主题发布消息。
- string SubscribeAndReceive(string subject, int timeout = 5000) - 订阅指定主题并等待接收消息，超时时间默认为5000毫秒。
- Task<string> PublishAndReceiveAsync(string subject, string message, int timeout = 5000) - 异步发布消息到指定主题并等待接收，超时时间默认为5000毫秒。
- Task RunTestAsync() - 运行NATS测试用例，包括发布/订阅和异步发布/接收测试。
- Task ReTask() - 返回RunTestAsync任务。
- async void TTask(Task ts) - 等待任务完成，超时时间为1秒。
- void RRR() - 运行ReTask并使用TTask等待其完成。
### 3. RedisTest 类
提供与Redis数据库交互的功能，支持多种Redis数据类型操作。
 构造函数
- RedisTest(string host = "localhost", int port = 6379) - 创建RedisTest实例并连接到指定主机和端口的Redis服务器。 String操作方法
- Task<bool> StringSetAsync(string key, string value, TimeSpan? expiry = null) - 设置字符串值，可选过期时间。
- Task<string> StringGetAsync(string key) - 获取字符串值。
- Task<long> StringIncrementAsync(string key, long value = 1) - 递增字符串值，默认增量为1。
- Task<long> StringDecrementAsync(string key, long value = 1) - 递减字符串值，默认减量为1。 Set操作方法
- Task<long> WriteSetAsync(string key, params string[] values) - 向Set添加多个值。
- Task<HashSet<string>> ReadSetAsync(string key) - 读取Set中的所有值。
- Task<bool> IsInSetAsync(string key, string value) - 检查值是否在Set中。
- Task<long> RemoveFromSetAsync(string key, params string[] values) - 从Set中移除多个值。 Key操作方法
- Task<bool> SetKeyExpiryAsync(string key, TimeSpan expiry) - 设置键的过期时间。
- Task<bool> KeyExistsAsync(string key) - 检查键是否存在。
- Task<string> GetKeyTypeAsync(string key) - 获取键的类型。
- Task<bool> DeleteKeyAsync(string key) - 删除键。 Hash操作方法
- Task<long> HashSetAsync(string key, Dictionary<string, string> fieldValuePairs) - 向Hash添加多个字段和值。
- Task<string> HashGetAsync(string key, string field) - 获取Hash中指定字段的值。
- Task<Dictionary<string, string>> HashGetAllAsync(string key) - 获取Hash中的所有字段和值。
- Task<bool> HashFieldExistsAsync(string key, string field) - 检查Hash中是否存在指定字段。
- Task<long> HashDeleteAsync(string key, params string[] fields) - 从Hash中删除多个字段。 测试方法
- Task RunTestAsync() - 运行Redis测试用例，包括String、Set、Key和Hash操作的测试。
## 使用示例
### 运行Etcd测试
```
var etcdTest = new EtcdTest("http://localhost:2379");
await etcdTest.RunTestAsync();
```
### 运行NATS测试
```
var natsTest = new NatsTest();
await natsTest.RunTestAsync();
```
### 运行Redis测试
```
var redisTest = new RedisTest();
await redisTest.RunTestAsync();
```
## 环境要求
- .NET 6.0 或更高版本
- 运行测试前需确保相应的服务已启动：
  - Etcd服务在localhost:2379
  - NATS服务在localhost:4222
  - Redis服务在localhost:6379
## Docker服务启动命令
### 启动Etcd服务
```
docker run -d --name etcd-server -p 2379:2379 -p 2380:2380 quay.io/coreos/
etcd:v3.5.0 /usr/local/bin/etcd --advertise-client-urls http://0.0.0.0:2379 
--listen-client-urls http://0.0.0.0:2379
```
### 启动NATS服务
```
docker run -d --name nats-server -p 4222:4222 -p 8222:8222 nats:latest
```
### 启动Redis服务
```
docker run -d --name redis-server -p 6379:6379 redis:latest
```