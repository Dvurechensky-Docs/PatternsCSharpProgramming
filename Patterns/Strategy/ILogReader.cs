/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 21 декабря 2026 06:51:04
 * Version: 1.0.492
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
