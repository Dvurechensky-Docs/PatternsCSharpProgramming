/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 26 декабря 2026 11:25:57
 * Version: 1.0.497
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
