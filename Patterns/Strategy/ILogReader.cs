/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 22 декабря 2026 06:51:19
 * Version: 1.0.493
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
