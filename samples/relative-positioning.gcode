; I/J remain offsets from the arc start in both positioning modes
G90
G0 X10 Y0
G91
G3 X-10 Y10 I-10 J0
G2 X10 Y-10 I0 J-10
G90
G1 X20 Y0
G3 X10 Y10 I-10 J0
