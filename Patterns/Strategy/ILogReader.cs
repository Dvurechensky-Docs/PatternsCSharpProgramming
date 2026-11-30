/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 30 ноября 2026 09:15:37
 * Version: 1.0.472
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
