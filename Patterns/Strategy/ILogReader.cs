/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 17 декабря 2026 06:51:16
 * Version: 1.0.488
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
