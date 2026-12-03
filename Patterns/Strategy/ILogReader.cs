/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 03 декабря 2026 11:19:46
 * Version: 1.0.475
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
