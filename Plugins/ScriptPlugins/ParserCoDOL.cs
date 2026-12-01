#:package RaidMax.IW4MAdmin.SharedLibraryCore@2026.1.6.1

using System.Globalization;
using SharedLibraryCore;
using SharedLibraryCore.Interfaces;

/// <summary>
/// Call of Duty Online (CoDOL community servers) parser.
/// <para>
/// For the unofficial dedicated servers started with <c>codol host</c> (no <c>dedicated.key</c>).
/// The server is the CoDOL client running headless (Kernel33). Its remote console and game log
/// follow IW4's dedicated server:
/// </para>
/// <list type="bullet">
/// <item>RCon: <c>ÿÿÿÿrcon &lt;rcon_password&gt; &lt;command&gt;</c>, answered with <c>ÿÿÿÿprint</c>.
/// Set <c>rcon_password</c> in <c>players\dedicated.cfg</c>.</item>
/// <item>A CoDOL server only receives plain UDP from its own machine (remote traffic is DTLS),
/// so IW4MAdmin must run on the same machine and use <c>127.0.0.1</c> as the server address.</item>
/// <item>Game log: <c>g_log</c> (default <c>games_mp.log</c>) under
/// <c>fs_homepath\main</c>, or <c>fs_homepath\mods\&lt;mod&gt;</c> with <c>fs_game</c>.</item>
/// <item>Player ids are the hexadecimal account ids (<c>getGuid</c>), the same in <c>status</c>
/// and in the log.</item>
/// </list>
/// </summary>
public class ParserCoDOL : IParserDefinition
{
    public string Name => "CoDOL Parser";

    public void Configure(IRConParser rconParser, IEventParser eventParser)
    {
        const string version = "CoDOL";

        var rcon = rconParser.Configuration;

        // Stock IW4 operator commands (sv_ccmds): clientkick <num> <reason>, tempBanClient <num>,
        // say <text>, tell <num> <text>. CoDOL has no sayraw/tellraw or mute commands.
        rcon.CommandPrefixes.Kick = "clientkick {0} \"{1}\"";
        rcon.CommandPrefixes.Ban = "clientkick {0} \"{1}\"";
        rcon.CommandPrefixes.TempBan = "tempBanClient {0}";
        rcon.CommandPrefixes.Say = "say {0}";
        rcon.CommandPrefixes.Tell = "tell {0} {1}";

        // num score ping guid name lastmsg address qport [rate]; bots show the address "bot"
        rcon.Status.Pattern =
            @"^ *([0-9]+) +-?([0-9]+) +((?:[A-Z]+|[0-9]+)) +((?:[a-z]|[0-9]){1,32}|bot[0-9]+|(?:[0-9]+)) *(.{0,32}) +([0-9]+) +(\d+\.\d+\.\d+.\d+\:-*\d{1,5}|0+.0+:-*\d{1,5}|loopback|unknown|bot) +(-*[0-9]+)(?: +[0-9]+)? *$";
        rcon.StatusHeader.Pattern = "num +score +ping +guid +name +lastmsg +address +qport( +rate)? *";
        rcon.GuidNumberStyle = NumberStyles.HexNumber;
        rcon.DefaultRConPort = 28960;
        rcon.FloodProtectInterval = 150;

        // C1 has no net_ip dvar (the server binds what codol host passes on its command line);
        // "localhost" makes IW4MAdmin use the address it was configured with
        rcon.DefaultDvarValues["net_ip"] = "localhost";

        eventParser.Configuration.GameDirectory = "main";
        eventParser.Configuration.GuidNumberStyle = NumberStyles.HexNumber;

        rconParser.Version = version;
        rconParser.GameName = Server.Game.CODOL;
        eventParser.Version = version;
        eventParser.GameName = Server.Game.CODOL;
    }
}
