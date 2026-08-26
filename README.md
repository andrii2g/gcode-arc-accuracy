# G-code Arc Accuracy Auditor

CLI tool that reconstructs XY-plane `G2`/`G3` arcs, validates their circle geometry, approximates them with straight chords, and reports where segmentation or malformed input can reduce accuracy.

Chordal deviation matters because firmware and downstream tools often turn a mathematically smooth arc into line segments. The sagitta between each chord and the true circle is the maximum radial shape error introduced by that approximation.

## How it works

```mermaid
flowchart LR
    G["G-code"] --> P["Stateful parser"]
    P --> A["G2/G3 arc commands"]
    A --> C["Circle/arc reconstruction"]
    C --> V["Geometry validation"]
    C --> S["Line segmentation"]
    V --> M["Metrics + diagnostics"]
    S --> M
    M --> R["Console report"]
    M --> SVG["SVG visualizations"]
```

The geometry and analysis layers are deterministic and independent of the console, file system, and SVG writers. Reporters consume already-computed results.

## Build and test

```bash
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
```

## Run

The default approximation target is a maximum segment length of 0.5 mm.

```bash
dotnet run --project src/GCodeArcAccuracyAuditor -- samples/valid-arcs.gcode
```

Choose exactly one approximation mode:

```bash
dotnet run --project src/GCodeArcAccuracyAuditor -- samples/valid-arcs.gcode --segments 32
dotnet run --project src/GCodeArcAccuracyAuditor -- samples/valid-arcs.gcode --segment-length 0.5
dotnet run --project src/GCodeArcAccuracyAuditor -- samples/valid-arcs.gcode --max-chord-error 0.02
```

Generate both SVG reports:

```bash
dotnet run --project src/GCodeArcAccuracyAuditor -- \
  samples/valid-arcs.gcode \
  --segment-length 0.5 \
  --radius-tolerance 0.01 \
  --svg artifacts/audit.svg \
  --worst-arc-svg artifacts/worst-arc.svg
```

On PowerShell, place the command on one line or replace each trailing `\` with a backtick.

Additional options: `--radius-tolerance`, `--tiny-sweep-deg`, `--huge-radius`, `--fail-on-warning`, and `--help`.

## Supported G-code

Motion semantics are deliberately restricted to:

- `G90` — absolute XYZ positioning
- `G91` — relative XYZ positioning
- `G0` — rapid linear move
- `G1` — linear move
- `G2` — clockwise arc
- `G3` — counter-clockwise arc

The supported arc plane is XY (`G17`). `G18` and `G19` are tracked so affected arcs receive `ARC009` and are not silently treated as XY. A later `G17` restores analysis.

Both arc forms are supported:

```gcode
G2 X20 Y10 I5 J0
G3 X20 Y10 R8
```

`I` and `J` are always center offsets from the arc start and are not changed by `G90` or `G91`. Positive `R` selects the minor arc; negative `R` selects the major arc. Same-start/end full circles are supported only with non-zero `I/J` offsets.

Unspecified axes retain their current coordinate in absolute mode and contribute zero movement in relative mode. Source line numbers and raw lines are retained in diagnostics. Other commands are ignored unless they cause a lexical error.

## Geometry and metrics

For center-offset arcs:

```text
center = start + (I, J)
startRadius = |start - center|
endRadius = |end - center|
radius = (startRadius + endRadius) / 2
radiusMismatch = |startRadius - endRadius|
```

Angles are stored in radians. Clockwise or counter-clockwise sweep is normalized to `(0, 2π]`; presentation converts it to degrees.

For one equal-angle chord:

```text
chordalDeviation = radius * (1 - cos(segmentAngle / 2))
```

The report includes radius, sweep, true arc length, start/end chord, segment count, maximum segment length, polyline length, length loss, radius mismatch, and maximum chordal deviation.

## Diagnostics

| Code | Name | Meaning |
|---|---|---|
| ARC001 | RadiusMismatch | I/J endpoints do not lie on exactly the same radius |
| ARC002 | ImpossibleRadiusArc | The chord is longer than the diameter specified by R |
| ARC003 | ZeroRadius | The reconstructed radius is zero |
| ARC004 | TinySweep | Sweep is below the configured threshold |
| ARC005 | HugeRadiusTinyArc | A very large radius is combined with a tiny sweep |
| ARC006 | RadiusToleranceExceeded | Radius mismatch exceeds policy tolerance |
| ARC007 | ChordErrorExceeded | Approximation exceeds the chord-error policy |
| ARC008 | InvalidFullCircle | Full-circle syntax does not define a unique non-zero circle |
| ARC009 | UnsupportedPlane | An arc is active in G18 or G19 |
| ARC010 | MixedArcDefinition | A command mixes I/J and R definitions |

Parser syntax failures are separate fatal errors and include the source line number and raw line.

## Example output

```text
G-code Arc Accuracy Auditor
------------------------------------------------------------

File: samples/valid-arcs.gcode
Position mode handling: G90/G91
Arc plane: XY / G17
Approximation: max segment length 0.500 mm

Commands
------------------------------------------------------------
Motion commands:                              6
G2 clockwise arcs:                            2
G3 counter-clockwise arcs:                    2
Valid arcs:                                   4
Invalid/unanalysed arcs:                      0

Geometry
------------------------------------------------------------
Total true arc length:                   94.248 mm
Minimum radius:                          10.000 mm
Mean radius:                             10.000 mm
Maximum radius:                          10.000 mm
```

Exact approximation values depend on the selected mode.

## SVG examples

The overview contains radius and chord-error histograms plus a source-line timeline. The worst-arc view shows the supporting circle, intended arc, approximation chords, endpoints, center, and maximum-deviation marker.

![Overview SVG report](examples/audit.svg)

![Worst-arc SVG report](examples/worst-arc.svg)

## Exit codes

| Code | Meaning |
|---:|---|
| 0 | Successful audit with no failing policy condition |
| 1 | Audit violation; `--fail-on-warning` also promotes warnings |
| 2 | Invalid command-line arguments |
| 3 | Input/read failure or fatal parse error |

## Limitations

Input coordinates are treated as millimetres as represented by the file. Only the XY arc plane and the documented motion subset are interpreted. This utility does not connect to printers, invoke slicers, or modify G-code.
