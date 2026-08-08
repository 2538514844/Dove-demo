using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace AduMusic.API
{
    /// <summary>
    /// 一言（Hitokoto）接口 —— https://developer.hitokoto.cn/sentence/
    /// 取 emo 风格名句（文学/诗词/哲学），随机返回一条
    /// 内置句库：网络未加载出来/加载失败时的兜底内容
    /// </summary>
    public static class HitokotoApi
    {
        // c=d 文学、c=i 诗词、c=k 哲学 —— 偏 emo 文艺风
        private const string ApiUrl = "https://v1.hitokoto.cn/?c=d&c=i&c=k";

        /// <summary>内置句库（来自一言接口的真实句子，离线可用）</summary>
        private static readonly (string Text, string From)[] BuiltinSentences =
        {
            ("身无彩凤双飞翼，心有灵犀一点通。", "李商隐《无题·昨夜星辰昨夜风》"),
            ("老来情味减，对别酒、怯流年。", "辛弃疾《木兰花慢·滁州送范倅》"),
            ("当我忘了你的时候，我就忘了我自己。", "《呼啸山庄》"),
            ("伤心桥下春波绿，曾是惊鸿照影来。", "陆游《沈园二首》"),
            ("“你最可爱”，我说时来不及思索，而思索之后，还是这样说。", "普希金《你多么可爱》"),
            ("凤凰台上凤凰游，凤去台空江自流。", "李白《登金陵凤凰台》"),
            ("我心伤悲，莫知我哀！", "佚名《采薇》"),
            ("春风十里扬州路，卷上珠帘总不如。", "杜牧《赠别》"),
            ("不如意事常八九，可与语人无二三。", "方岳《别子才司令》"),
            ("只有当不幸真的到来时，我们才会怀念和渴望那些逝去的美好时光。", "叔本华《人生的智慧》"),
            ("学会生活，这应该意味着学会死亡。", "德里达《雅克·德里达最后的谈话：我向我自己开战》"),
            ("哲学家们只是用不同的方式解释世界，而问题在于改变世界。", "马克思《关于费尔巴哈的提纲》"),
            ("前事不忘，后事之师。", "《战国策》"),
            ("独乐乐不如众乐乐。", "孟子《孟子·梁惠王下》"),
            ("生活中最重要的不是凯旋，而是奋斗。", "《人民日报》"),
            ("真理只有一个，它不是在宗教之中，而是在科学之中。", "达·芬奇《达·芬奇语录》"),
        };

        /// <summary>从内置句库随机取一条（保证与 excludeText 不重复；库只有一条时除外）</summary>
        public static (string Text, string From) GetBuiltinSentence(string excludeText)
        {
            var pool = new List<(string, string)>();
            foreach (var s in BuiltinSentences)
            {
                if (s.Text != excludeText) pool.Add(s);
            }
            if (pool.Count == 0)
            {
                foreach (var s in BuiltinSentences) pool.Add(s);
            }
            var rnd = new Random(Guid.NewGuid().GetHashCode());
            var item = pool[rnd.Next(pool.Count)];
            return (item.Item1, item.Item2);
        }

        /// <summary>随机获取一条 emo 名句；失败时返回 null（网络异常不抛出，避免影响界面）</summary>
        public static async Task<Hitokoto> GetSentenceAsync()
        {
            try
            {
                // 兼容老系统的 TLS 版本
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

                using (var wb = new WebClient())
                {
                    wb.Encoding = Encoding.UTF8;
                    string json = await wb.DownloadStringTaskAsync(ApiUrl);
                    var obj = JObject.Parse(json);
                    string text = (string)obj["hitokoto"];
                    if (string.IsNullOrWhiteSpace(text)) return null;

                    string from = (string)obj["from"];
                    string fromWho = (string)obj["from_who"];
                    // 出处拼装：太宰治《人间失格》
                    string source = "";
                    if (!string.IsNullOrWhiteSpace(fromWho)) source += fromWho.Trim();
                    if (!string.IsNullOrWhiteSpace(from))
                        source += (source.Length > 0 ? "《" : "") + from.Trim() + (source.Length > 0 ? "》" : "");

                    return new Hitokoto { Text = text.Trim(), From = source.Trim() };
                }
            }
            catch
            {
                return null;
            }
        }

        /* ================= 预取缓存 =================
           自动拉取一批句子缓存起来，点击"换一句"时直接从缓存取 → 秒换 */

        private static readonly object CacheLock = new object();
        private static readonly List<Hitokoto> Cache = new List<Hitokoto>();

        /// <summary>当前缓存中剩余句数</summary>
        public static int CacheCount
        {
            get { lock (CacheLock) return Cache.Count; }
        }

        /// <summary>并发预取 count 条句子存入缓存（自动按正文去重）</summary>
        public static async Task PrefetchAsync(int count)
        {
            var tasks = new List<Task<Hitokoto>>();
            for (int i = 0; i < count; i++) tasks.Add(GetSentenceAsync());
            var results = await Task.WhenAll(tasks);

            lock (CacheLock)
            {
                foreach (var h in results)
                {
                    if (h == null) continue;
                    bool dup = false;
                    foreach (var c in Cache)
                    {
                        if (c.Text == h.Text) { dup = true; break; }
                    }
                    if (!dup) Cache.Add(h);
                }
            }
        }

        /// <summary>从缓存取出一条（取出即移除，保证不重复使用）</summary>
        public static Hitokoto PopFromCache()
        {
            lock (CacheLock)
            {
                if (Cache.Count == 0) return null;
                var h = Cache[Cache.Count - 1];
                Cache.RemoveAt(Cache.Count - 1);
                return h;
            }
        }
    }

    public class Hitokoto
    {
        public string Text { get; set; }
        public string From { get; set; }
    }
}
