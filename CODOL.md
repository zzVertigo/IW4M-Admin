# IW4MAdmin for Call of Duty Online (CoDOL) community servers

This fork adds a **CoDOL Parser** so IW4MAdmin can manage CoDOL's unofficial
(community) dedicated servers, the ones started with `codol host` and no
`dedicated.key`.

## What the server needs

A CoDOL dedicated server with remote console and game log support (Kernel33
with `headless_rcon.c`). Set an RCon password in the server's
`players\dedicated.cfg`:

```
set rcon_password "choose-a-long-password"
set g_log "games_mp.log"
set g_logSync "1"
```

`g_log` and `g_logSync` are optional: IW4MAdmin sets them itself on start-up,
and the log opens when the next map starts.

## Run IW4MAdmin on the same machine

A CoDOL server only answers plain UDP packets (rcon, getstatus, getinfo) that
come from its own machine; players' traffic is encrypted (DTLS). So IW4MAdmin
must run on the PC (or VM) that runs the server.

During IW4MAdmin's first-run setup:

| Prompt | Answer |
|---|---|
| Server IP | `127.0.0.1` |
| Server port | the server's `net_port` (default `28960`) |
| RCon password | the `rcon_password` above |
| Parser | `CoDOL Parser` |

If IW4MAdmin cannot find the log, set `ManualLogPath` in
`Configuration\IW4MAdminSettings.json` to
`<fs_homepath>\main\games_mp.log` (with a mod: `<fs_homepath>\mods\<mod>\games_mp.log`).
The server's `fs_homepath` is printed by `rcon fs_homepath`.

## What works

- Player list, pings and scores from `status`.
- Kicks (`clientkick`), temporary bans (`tempBanClient`), messages (`say`, `tell`).
  Permanent bans are enforced by IW4MAdmin, which kicks banned players when they join.
- Kills, damage, joins, quits and chat from `games_mp.log` (`K;`, `D;`, `J;`, `Q;`,
  `say;`/`sayteam;`), so in-game `!commands`, stats and the web front work.
- Map and mode names for CoDOL's maps.

## Not supported

- Remote IW4MAdmin (on another machine): see above.
- Mute: CoDOL has no server mute command.
