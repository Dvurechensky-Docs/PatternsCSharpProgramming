/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 15 декабря 2026 10:20:43
 * Version: 1.0.486
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
