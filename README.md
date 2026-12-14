# Auto-Level Gems

Shift+click a gem's level-up arrow: the gem levels now, and from then on it levels by itself whenever it's ready
(full experience bar, requirements met).

- **Stop one gem:** lock it (right-click its arrow). If its arrow is showing because it can't level yet, you can also
  Shift+click the arrow again.
- **`/autolevel`** lists the marked gems; **`/autolevel clear`** unmarks them all.

Each mark is saved per character as slot + socket + gem type. A gem moved to another socket loses its mark, and a
mark resumes when the same gem type goes back into that socket.

## How it works

Packet 0x31 (the arrow click) carries no modifier keys. The client half (LECE) watches for Shift+left-click and sends
a 0x02ca ruleset action (row 0xf5) right before the game handles the click. The server marks the gem named by the next
0x31 that arrives within 1.5 s.

## Install

1. With LocalExile closed: `core-patch\install-core-patches.ps1` (adds `GameEvents.GemLevelUpClicked`).
2. `.\build.ps1`, then Waypoint → Install from folder → `out\autolevelgems`.
3. Restart the game (client halves load at startup).

## License

Public domain, under the [Unlicense](LICENSE), except `core-patch/*.patch`: they change LocalExile's source, so they
stay under LocalExile's GPL-2.0 license.
