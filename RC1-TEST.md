# KaiAutoFade PC 1.0 RC1 acceptance checks

Use a spare mixer or offline rehearsal, not a live show. Keep Auto Shutdown and EQ WRITE disabled initially.

- [ ] Launch portable EXE on Windows 10/11 x64; check HOME, MUSIC, SETTINGS and RTA layout.
- [ ] Import local music and GIF; verify playback, pause, seek, playlist and restart persistence.
- [ ] Verify show countdown across midnight and manual start; no overtime extension.
- [ ] Run DIAG / CHECK SYSTEM and TEST M32; verify OSC response.
- [ ] Disconnect network during RTA; verify LOCK, reconnect and read-only sync.
- [ ] On spare mixer, enable WRITE explicitly; verify GEQ/PEQ readback and undo.
- [ ] Test scheduled fade with mixer automation disabled first.
- [ ] Test fader automation and shutdown separately on spare mixer only; verify active-show guard.
- [ ] Restart with damaged primary settings and valid backup; verify automatic actions disabled.
- [ ] Run overnight and record CPU, memory and errors.

CI checks packaging integrity only; they do not certify hardware or live-show operation.
