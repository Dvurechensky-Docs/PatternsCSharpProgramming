/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 24 декабря 2026 06:51:16
 * Version: 1.0.495
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
