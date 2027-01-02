/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 02 января 2027 12:25:22
 * Version: 1.0.503
 */

namespace Strategy;

internal interface ILogReader
{
    List<LogEntry> Read();
}
