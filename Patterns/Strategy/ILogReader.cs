/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 30 декабря 2026 06:51:15
 * Version: 1.0.501
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
