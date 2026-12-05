/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 05 декабря 2026 11:27:08
 * Version: 1.0.477
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
