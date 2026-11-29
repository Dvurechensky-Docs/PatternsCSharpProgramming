/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 29 ноября 2026 06:51:17
 * Version: 1.0.471
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
