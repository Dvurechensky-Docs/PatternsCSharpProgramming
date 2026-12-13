/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 13 декабря 2026 06:51:17
 * Version: 1.0.484
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
