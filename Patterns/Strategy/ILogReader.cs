/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 06 декабря 2026 09:06:22
 * Version: 1.0.478
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
