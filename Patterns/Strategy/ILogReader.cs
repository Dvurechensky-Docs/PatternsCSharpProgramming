/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 29 декабря 2026 14:38:34
 * Version: 1.0.500
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
