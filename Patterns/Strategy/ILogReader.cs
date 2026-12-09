/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 09 декабря 2026 12:08:45
 * Version: 1.0.481
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
