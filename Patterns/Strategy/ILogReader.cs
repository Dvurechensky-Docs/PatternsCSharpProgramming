/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 01 декабря 2026 13:17:46
 * Version: 1.0.473
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
