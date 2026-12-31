[![GitHub release](https://flat.badgen.net/github/release/adasjusk/IOPRestart)](https://github.com/adasjusk/IOPRestart)
[![LabAPI Version](https://flat.badgen.net/static/LabAPI%20Version/v2.0.0)](https://github.com/northwood-studios/LabAPI)
[![License](https://flat.badgen.net/github/license/adasjusk/IOPRestart)](https://github.com/adasjusk/IOPRestart/blob/main/LICENSE)
# IOPRestart
IOPRestart is InternalOpenPluginRestart in longer term but this forces the server to fucking restart. (LabApi)<br>
Dummies and Tutorials do not count as living players, and a locked round is never ended.<br>

# Config
| Key                        | Default | Meaning                                                              |
|----------------------------|---------|----------------------------------------------------------------------|
| `check_interval_seconds`   | `1`     | seconds between checks                                               |
| `grace_period_seconds`     | `15`    | seconds after round start before the first check                     |
| `min_players`              | `2`     | do not end the round with fewer living players                       |
| `end_when_escape_possible` | `true`  | `false` = wait while living Class-D or Scientists could still escape |