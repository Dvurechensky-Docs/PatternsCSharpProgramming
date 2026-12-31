/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 31 декабря 2026 13:28:56
 * Version: 1.0.502
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
