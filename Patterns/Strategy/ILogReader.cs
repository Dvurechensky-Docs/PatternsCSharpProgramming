/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 18 декабря 2026 06:51:18
 * Version: 1.0.489
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
