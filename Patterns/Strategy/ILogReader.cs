/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 08 декабря 2026 11:22:56
 * Version: 1.0.480
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
