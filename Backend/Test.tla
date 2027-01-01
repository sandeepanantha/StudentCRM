-------------------------- MODULE Test --------------------------
EXTENDS Integers
VARIABLES
    x

vars == <<x>>

Init ==
    x = 0
Next ==
    x' = x + 1
Spec == Init /\ [][Next]_vars
Inv == x >= 0
==========================================
