/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 07 декабря 2026 11:49:29
 * Version: 1.0.479
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
