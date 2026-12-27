/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 27 декабря 2026 06:51:15
 * Version: 1.0.498
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
