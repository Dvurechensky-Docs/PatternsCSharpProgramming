/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 20 декабря 2026 10:14:30
 * Version: 1.0.491
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
