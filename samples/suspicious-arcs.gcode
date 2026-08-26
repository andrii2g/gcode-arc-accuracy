; Each line is independently auditable and produces stable diagnostics
G90
G0 X10 Y0
G3 X0 Y10.1 I-10 J0 ; radius mismatch
G2 X30 Y10 R5 ; impossible radius/chord
G2 X30 Y10 I0 J0 ; zero radius
G3 X40 Y10 I5 J0 R5 ; mixed I/J and R
G0 X10000 Y0
G3 X9999.999848 Y1.745329 I-10000 J0 ; huge-radius tiny arc
