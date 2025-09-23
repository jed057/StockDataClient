

namespace StockDataClient
{
    public static class Utils
    {
        public static string GetTsCode(this string code)
        {
            if (string.IsNullOrEmpty(code) || code.Length != 6 || !IsAllDigits(code))
            {
                return "unknown";
            }

            char first = code[0];
            return first switch
            {
                '0' or '3' => $"{code}.SZ",// 深圳证券交易所
                '6' => $"{code}.SH",// 上海证券交易所
                '4' or '8' or '9' => "unsupported",// 北交所，但tradingview暂不支持
                _ => "unknown",
            };
        }
        /// <summary>
        /// 检测A股股票代码并返回TradingView交易所代码
        /// </summary>
        /// <param name="code">股票代码（6位数字）</param>
        /// <returns>交易所代码（SZSE、SSE）或unknown</returns>
        public static string GetTradingViewCode(this string code)
        {
            if (string.IsNullOrEmpty(code) || code.Length != 6 || !IsAllDigits(code))
            {
                return "unknown";
            }

            char first = code[0];
            return first switch
            {
                '0' or '3' => $"SZSE%3A{code}",// 深圳证券交易所
                '6' => $"SSE%3A{code}",// 上海证券交易所
                '4' or '8' or '9' => "unsupported",// 北交所，但tradingview暂不支持
                _ => "unknown",
            };
        }
        public static string GetEmMarket(this string code)
        {
            if (string.IsNullOrEmpty(code) || code.Length != 6 || !IsAllDigits(code))
            {
                return "unknown";
            }

            char first = code[0];
            return first switch
            {
                '0' or '3' => $"0",// 深圳证券交易所
                '6' => $"1",// 上海证券交易所
                '4' or '8' or '9' => "2",// 北交所，但tradingview暂不支持
                _ => "unknown",
            };
        }
        private static bool IsAllDigits(string code)
        {
            foreach (char c in code)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }
    }
}
