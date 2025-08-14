using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StackExchange.Redis;

namespace ConsoleApp1
{
    public class RedisTest
    {
        private readonly ConnectionMultiplexer _redis;
        private readonly IDatabase _db;
        private const string RedisHost = "localhost";
        private const int RedisPort = 6379;

        public RedisTest(string host = RedisHost, int port = RedisPort)
        {
            try
            {
                // 构建Redis连接字符串
                string connectionString = $"{host}:{port}";
                
                // 创建Redis连接
                _redis = ConnectionMultiplexer.Connect(connectionString);
                _db = _redis.GetDatabase();
                
                Console.WriteLine($"已成功连接到Redis服务器: {connectionString}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"连接Redis服务器失败: {ex.Message}");
                throw;
            }
        }

        #region String操作
        /// <summary>
        /// 设置字符串值（SET命令）
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="expiry">过期时间（可选）</param>
        /// <returns>如果设置成功则返回true</returns>
        public async Task<bool> StringSetAsync(string key, string value, TimeSpan? expiry = null)
        {
            try
            {
                Console.WriteLine($"正在设置字符串 - 键: {key}, 值: {value}{(expiry.HasValue ? $", 过期时间: {expiry}" : "")}");
                
                bool success = await _db.StringSetAsync(key, value, expiry);
                
                Console.WriteLine($"字符串设置{(success ? "成功" : "失败")}");
                return success;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"设置字符串失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 获取字符串值（GET命令）
        /// </summary>
        /// <param name="key">键</param>
        /// <returns>字符串值，如果键不存在则返回null</returns>
        public async Task<string> StringGetAsync(string key)
        {
            try
            {
                Console.WriteLine($"正在获取字符串 - 键: {key}");
                
                RedisValue value = await _db.StringGetAsync(key);
                
                if (value.HasValue)
                {
                    string stringValue = value.ToString();
                    Console.WriteLine($"获取成功 - 键: {key}, 值: {stringValue}");
                    return stringValue;
                }
                
                Console.WriteLine($"键 '{key}' 不存在或没有值");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取字符串失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 递增字符串值（INCR命令）
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="value">增量值（默认为1）</param>
        /// <returns>递增后的值</returns>
        public async Task<long> StringIncrementAsync(string key, long value = 1)
        {
            try
            {
                Console.WriteLine($"正在递增字符串 - 键: {key}, 增量: {value}");
                
                long newValue = await _db.StringIncrementAsync(key, value);
                
                Console.WriteLine($"递增成功 - 键: {key}, 新值: {newValue}");
                return newValue;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"递增字符串失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 递减字符串值（DECR命令）
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="value">减量值（默认为1）</param>
        /// <returns>递减后的值</returns>
        public async Task<long> StringDecrementAsync(string key, long value = 1)
        {
            try
            {
                Console.WriteLine($"正在递减字符串 - 键: {key}, 减量: {value}");
                
                long newValue = await _db.StringDecrementAsync(key, value);
                
                Console.WriteLine($"递减成功 - 键: {key}, 新值: {newValue}");
                return newValue;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"递减字符串失败: {ex.Message}");
                throw;
            }
        }
        #endregion

        #region Set操作
        /// <summary>
        /// 向Redis写入Set数据
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="values">要添加到Set的值</param>
        /// <returns>添加到Set的元素数量</returns>
        public async Task<long> WriteSetAsync(string key, params string[] values)
        {
            try
            {
                Console.WriteLine($"正在写入Set数据 - 键: {key}, 值: {string.Join(", ", values)}");
                
                // 将值转换为RedisValue数组
                RedisValue[] redisValues = Array.ConvertAll(values, val => (RedisValue)val);
                
                // 添加到Set
                long addedCount = await _db.SetAddAsync(key, redisValues);
                
                Console.WriteLine($"Set数据写入成功，添加了{addedCount}个元素");
                return addedCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"写入Set数据失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 从Redis读取Set数据
        /// </summary>
        /// <param name="key">键</param>
        /// <returns>Set中的所有值</returns>
        public async Task<HashSet<string>> ReadSetAsync(string key)
        {
            try
            {
                Console.WriteLine($"正在读取Set - 键: {key}");
                
                // 获取Set中的所有成员
                RedisValue[] values = await _db.SetMembersAsync(key);
                
                // 转换为字符串集合
                var result = new HashSet<string>();
                foreach (var value in values)
                {
                    result.Add(value.ToString());
                }
                
                Console.WriteLine($"读取Set成功 - 键: {key}, 元素数量: {result.Count}");
                Console.WriteLine($"Set内容: {string.Join(", ", result)}");
                
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取Set数据失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 检查值是否在Set中
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="value">要检查的值</param>
        /// <returns>如果值在Set中则返回true</returns>
        public async Task<bool> IsInSetAsync(string key, string value)
        {
            try
            {
                Console.WriteLine($"正在检查值 '{value}' 是否在Set '{key}' 中");
                
                bool isInSet = await _db.SetContainsAsync(key, value);
                
                Console.WriteLine($"检查结果: {(isInSet ? "存在" : "不存在")}");
                return isInSet;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"检查Set成员失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 从Set中移除值
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="values">要移除的值</param>
        /// <returns>从Set中移除的元素数量</returns>
        public async Task<long> RemoveFromSetAsync(string key, params string[] values)
        {
            try
            {
                Console.WriteLine($"正在从Set '{key}' 中移除值: {string.Join(", ", values)}");
                
                // 将值转换为RedisValue数组
                RedisValue[] redisValues = Array.ConvertAll(values, val => (RedisValue)val);
                
                // 从Set中移除
                long removedCount = await _db.SetRemoveAsync(key, redisValues);
                
                Console.WriteLine($"移除成功，共移除了{removedCount}个元素");
                return removedCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"从Set中移除值失败: {ex.Message}");
                throw;
            }
        }
        #endregion

        #region Key操作
        /// <summary>
        /// 设置键的过期时间
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="expiry">过期时间</param>
        /// <returns>如果设置成功则返回true</returns>
        public async Task<bool> SetKeyExpiryAsync(string key, TimeSpan expiry)
        {
            try
            {
                Console.WriteLine($"正在设置键 '{key}' 的过期时间: {expiry}");
                
                bool success = await _db.KeyExpireAsync(key, expiry);
                
                Console.WriteLine($"设置过期时间{(success ? "成功" : "失败")} - 键: {key}");
                return success;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"设置键过期时间失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 检查键是否存在
        /// </summary>
        /// <param name="key">键</param>
        /// <returns>如果键存在则返回true</returns>
        public async Task<bool> KeyExistsAsync(string key)
        {
            try
            {
                Console.WriteLine($"正在检查键 '{key}' 是否存在");
                
                bool exists = await _db.KeyExistsAsync(key);
                
                Console.WriteLine($"检查结果: 键 '{key}' {(exists ? "存在" : "不存在")}");
                return exists;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"检查键是否存在失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 获取键的类型
        /// </summary>
        /// <param name="key">键</param>
        /// <returns>键的类型</returns>
        public async Task<string> GetKeyTypeAsync(string key)
        {
            try
            {
                Console.WriteLine($"正在获取键 '{key}' 的类型");
                
                RedisType type = await _db.KeyTypeAsync(key);
                
                Console.WriteLine($"键 '{key}' 的类型: {type}");
                return type.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取键类型失败: {ex.Message}");
                throw;
            }
        }
        #endregion

        #region Hash操作
        /// <summary>
        /// 向Hash添加字段和值
        /// </summary>
        /// <param name="key">Hash的键</param>
        /// <param name="fieldValuePairs">字段和值的键值对</param>
        /// <returns>添加的字段数量</returns>
        public async Task<long> HashSetAsync(string key, Dictionary<string, string> fieldValuePairs)
        {
            try
            {
                Console.WriteLine($"正在向Hash '{key}' 添加字段和值");
                
                // 转换为HashEntry数组
                var entries = new HashEntry[fieldValuePairs.Count];
                int i = 0;
                foreach (var pair in fieldValuePairs)
                {
                    Console.WriteLine($"  字段: {pair.Key}, 值: {pair.Value}");
                    entries[i++] = new HashEntry(pair.Key, pair.Value);
                }
                
                // 添加到Hash
                await _db.HashSetAsync(key, entries);
                
                Console.WriteLine($"Hash数据写入成功，添加了{entries.Length}个字段");
                return entries.Length;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"向Hash添加字段和值失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 获取Hash中的字段值
        /// </summary>
        /// <param name="key">Hash的键</param>
        /// <param name="field">字段名</param>
        /// <returns>字段的值</returns>
        public async Task<string> HashGetAsync(string key, string field)
        {
            try
            {
                Console.WriteLine($"正在获取Hash '{key}' 中字段 '{field}' 的值");
                
                RedisValue value = await _db.HashGetAsync(key, field);
                
                if (value.HasValue)
                {
                    string stringValue = value.ToString();
                    Console.WriteLine($"获取成功 - 字段: {field}, 值: {stringValue}");
                    return stringValue;
                }
                
                Console.WriteLine($"字段 '{field}' 不存在或没有值");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取Hash字段值失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 获取Hash中的所有字段和值
        /// </summary>
        /// <param name="key">Hash的键</param>
        /// <returns>所有字段和值的字典</returns>
        public async Task<Dictionary<string, string>> HashGetAllAsync(string key)
        {
            try
            {
                Console.WriteLine($"正在获取Hash '{key}' 中的所有字段和值");
                
                HashEntry[] entries = await _db.HashGetAllAsync(key);
                
                var result = new Dictionary<string, string>();
                foreach (var entry in entries)
                {
                    result.Add(entry.Name.ToString(), entry.Value.ToString());
                }
                
                Console.WriteLine($"获取成功 - Hash '{key}' 包含 {result.Count} 个字段");
                foreach (var pair in result)
                {
                    Console.WriteLine($"  字段: {pair.Key}, 值: {pair.Value}");
                }
                
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"获取Hash所有字段和值失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 检查Hash中是否存在某个字段
        /// </summary>
        /// <param name="key">Hash的键</param>
        /// <param name="field">字段名</param>
        /// <returns>如果字段存在则返回true</returns>
        public async Task<bool> HashFieldExistsAsync(string key, string field)
        {
            try
            {
                Console.WriteLine($"正在检查Hash '{key}' 中是否存在字段 '{field}'");
                
                bool exists = await _db.HashExistsAsync(key, field);
                
                Console.WriteLine($"检查结果: 字段 '{field}' {(exists ? "存在" : "不存在")}");
                return exists;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"检查Hash字段是否存在失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 从Hash中删除字段
        /// </summary>
        /// <param name="key">Hash的键</param>
        /// <param name="fields">要删除的字段</param>
        /// <returns>删除的字段数量</returns>
        public async Task<long> HashDeleteAsync(string key, params string[] fields)
        {
            try
            {
                Console.WriteLine($"正在从Hash '{key}' 中删除字段: {string.Join(", ", fields)}");
                
                // 将字段名转换为RedisValue数组
                RedisValue[] redisFields = Array.ConvertAll(fields, field => (RedisValue)field);
                
                // 从Hash中删除字段
                long deletedCount = await _db.HashDeleteAsync(key, redisFields);
                
                Console.WriteLine($"删除成功，共删除了{deletedCount}个字段");
                return deletedCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"从Hash中删除字段失败: {ex.Message}");
                throw;
            }
        }
        #endregion

        /// <summary>
        /// 删除Redis中的键
        /// </summary>
        /// <param name="key">要删除的键</param>
        /// <returns>如果键被删除则返回true</returns>
        public async Task<bool> DeleteKeyAsync(string key)
        {
            try
            {
                Console.WriteLine($"正在删除键: {key}");
                
                bool deleted = await _db.KeyDeleteAsync(key);
                
                Console.WriteLine($"删除{(deleted ? "成功" : "失败")} - 键: {key}");
                return deleted;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"删除键失败: {ex.Message}");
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
                // String测试数据
                string testStringKey = "test_string";
                string testStringValue = "Hello Redis_" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                Console.WriteLine("\n===== 测试1：设置字符串值(SET) =====");
                // 设置字符串值
                await StringSetAsync(testStringKey, testStringValue);

                Console.WriteLine("\n===== 测试2：获取字符串值(GET) =====");
                // 获取字符串值
                string retrievedValue = await StringGetAsync(testStringKey);
                // 验证结果
                Console.WriteLine($"验证结果: {retrievedValue == testStringValue}");

                Console.WriteLine("\n===== 测试3：递增字符串值(INCR) =====");
                // 设置一个数字字符串
                string testCounterKey = "test_counter";
                await StringSetAsync(testCounterKey, "10");
                // 递增值
                long incrementedValue = await StringIncrementAsync(testCounterKey, 5);
                // 验证结果
                Console.WriteLine($"验证结果: {incrementedValue == 15}");

                Console.WriteLine("\n===== 测试4：递减字符串值(DECR) =====");
                // 递减值
                long decrementedValue = await StringDecrementAsync(testCounterKey, 3);
                // 验证结果
                Console.WriteLine($"验证结果: {decrementedValue == 12}");

                Console.WriteLine("\n===== 测试5：设置带过期时间的字符串(SETEX) =====");
                // 设置带过期时间的字符串
                string testExpiryKey = "test_expiry";
                await StringSetAsync(testExpiryKey, "将在5秒后过期", TimeSpan.FromSeconds(5));
                // 验证设置成功
                bool expiryKeyExists = await KeyExistsAsync(testExpiryKey);
                Console.WriteLine($"验证结果: 键已设置 - {expiryKeyExists}");
                
                // 等待键过期
                Console.WriteLine("等待5秒让键过期...");
                await Task.Delay(TimeSpan.FromSeconds(2));
                
                // 验证键已过期
                bool keyExpired = !(await KeyExistsAsync(testExpiryKey));
                Console.WriteLine($"验证结果: 键已过期 - {keyExpired}");

                // 删除测试用的键
                await DeleteKeyAsync(testStringKey);
                await DeleteKeyAsync(testCounterKey);

                // Set测试数据
                string testSetKey = "test_set";
                string[] testSetValues = new[] { "value1", "value2", "value3", "测试值_" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };

                Console.WriteLine("\n===== 测试1：写入Set数据 =====");
                // 写入Set数据
                await WriteSetAsync(testSetKey, testSetValues);

                Console.WriteLine("\n===== 测试2：读取Set数据 =====");
                // 读取Set数据
                HashSet<string> readValues = await ReadSetAsync(testSetKey);
                
                // 验证结果
                bool allValuesExist = true;
                foreach (var value in testSetValues)
                {
                    if (!readValues.Contains(value))
                    {
                        allValuesExist = false;
                        break;
                    }
                }
                Console.WriteLine($"验证结果: {allValuesExist}");

                Console.WriteLine("\n===== 测试3：检查Set成员 =====");
                // 检查值是否在Set中
                bool isInSet = await IsInSetAsync(testSetKey, testSetValues[0]);
                Console.WriteLine($"验证结果: {isInSet}");

                Console.WriteLine("\n===== 测试4：移除Set成员 =====");
                // 从Set中移除值
                await RemoveFromSetAsync(testSetKey, testSetValues[0]);
                
                // 验证值已被移除
                bool isRemoved = !(await IsInSetAsync(testSetKey, testSetValues[0]));
                Console.WriteLine($"验证结果: {isRemoved}");

                // Key测试
                Console.WriteLine("\n===== 测试5：获取键类型 =====");
                // 获取键类型
                string keyType = await GetKeyTypeAsync(testSetKey);
                Console.WriteLine($"验证结果: {keyType == "Set"}");

                Console.WriteLine("\n===== 测试6：检查键是否存在 =====");
                // 检查键是否存在
                bool keyExists = await KeyExistsAsync(testSetKey);
                Console.WriteLine($"验证结果: {keyExists}");

                Console.WriteLine("\n===== 测试7：设置键过期时间 =====");
                // 设置键过期时间
                bool expirySet = await SetKeyExpiryAsync(testSetKey, TimeSpan.FromSeconds(60));
                Console.WriteLine($"验证结果: {expirySet}");

                // Hash测试数据
                string testHashKey = "test_hash";
                var testHashFields = new Dictionary<string, string>
                {
                    { "field1", "value1" },
                    { "field2", "value2" },
                    { "field3", "value3" },
                    { "timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                };

                Console.WriteLine("\n===== 测试8：写入Hash数据 =====");
                // 写入Hash数据
                await HashSetAsync(testHashKey, testHashFields);

                Console.WriteLine("\n===== 测试9：获取Hash字段值 =====");
                // 获取Hash字段值
                string fieldValue = await HashGetAsync(testHashKey, "field1");
                Console.WriteLine($"验证结果: {fieldValue == "value1"}");

                Console.WriteLine("\n===== 测试10：获取Hash所有字段和值 =====");
                // 获取Hash所有字段和值
                Dictionary<string, string> allFields = await HashGetAllAsync(testHashKey);
                // 验证结果
                bool allFieldsExist = true;
                foreach (var pair in testHashFields)
                {
                    if (!allFields.TryGetValue(pair.Key, out string value) || value != pair.Value)
                    {
                        allFieldsExist = false;
                        break;
                    }
                }
                Console.WriteLine($"验证结果: {allFieldsExist}");

                Console.WriteLine("\n===== 测试11：检查Hash字段是否存在 =====");
                // 检查Hash字段是否存在
                bool fieldExists = await HashFieldExistsAsync(testHashKey, "field1");
                Console.WriteLine($"验证结果: {fieldExists}");

                Console.WriteLine("\n===== 测试12：从Hash中删除字段 =====");
                // 从Hash中删除字段
                await HashDeleteAsync(testHashKey, "field1");
                // 验证字段已被删除
                bool fieldDeleted = !(await HashFieldExistsAsync(testHashKey, "field1"));
                Console.WriteLine($"验证结果: {fieldDeleted}");

                Console.WriteLine("\n===== 测试13：删除键 =====");
                // 删除键
                await DeleteKeyAsync(testSetKey);
                await DeleteKeyAsync(testHashKey);
                // 验证键已被删除
                bool setKeyDeleted = !(await KeyExistsAsync(testSetKey));
                bool hashKeyDeleted = !(await KeyExistsAsync(testHashKey));
                Console.WriteLine($"验证结果: Set键删除 - {setKeyDeleted}, Hash键删除 - {hashKeyDeleted}");

                Console.WriteLine("\n===== Redis测试完成 =====");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"测试过程中发生错误: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
            finally
            {
                // 关闭连接
                _redis?.Dispose();
            }
        }
    }
}