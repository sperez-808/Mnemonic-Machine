# Mnemonic Studio Guide

## Getting Started

Follow the installation instructions in the [README](README.md).

Open `Mnemonic-Studio` in Unity 6000.6.10f1, select `Assets/QuantumLab.unity`, and press Play.

The interface is generated at runtime. The Python integration currently runs in the macOS Unity Editor.

## Tutorials

The Studio provides two learning experiences.

### Getting Started

The introduction appears on the first launch and introduces the controls before the circuit walkthrough.

### Lab Tutorial

The tutorial can be reopened at any time. It covers

1. Qubits
2. Marked states
3. Grover iterations
4. Gate noise
5. Readout errors
6. Measurement shots
7. Simulation outcomes
8. Circuit symbols

## Circuit Walkthrough

The circuit view presents four conceptual stages.

- **Prepare** — Hadamard gates create a superposition of the search states.
- **Oracle** — The selected marked state receives a phase change.
- **Diffuse** — Interference redistributes amplitudes to increase the target's chance of being measured.
- **Measure** — The circuit produces a recorded bit string.

The oracle and diffuser form one Grover iteration. The pair repeats before measurement.

Use **Next** and **Previous** to navigate the stages.

## Simulation Controls

| Control | Purpose |
|---|---|
| Qubits | Determines the size of the search space. |
| Marked state | Selects the bit string the oracle identifies. |
| Iterations | Controls how many times the oracle and diffuser repeat. |
| One-qubit noise | Models depolarizing noise on single-qubit gates. |
| Two-qubit noise | Models depolarizing noise on two-qubit gates. |
| Readout error | Models the probability of incorrectly recording each bit. |
| Shots | Sets the number of circuit executions used to estimate outcomes. |

## Simulation Outcomes

Select **Run simulation** to compare the results.

- **No noise** — The circuit runs with gate and readout errors disabled.
- **With noise** — The circuit runs with the selected noise settings.

Percentages represent the fraction of shots that produced each bit string.

Increasing the number of shots generally improves the precision of the estimates. It does not remove gate or readout errors.

## Investigations

Mnemonic Studio includes ten numbered scenarios.

To complete an investigation

1. Open **Scenarios**.
2. Select a scenario and start the investigation.
3. Adjust the simulation settings.
4. Run the simulation.
5. Select the likely cause.
6. Submit the conclusion.

A successful conclusion requires a current simulation result and settings that satisfy the scenario's objective.

### Hints

Each scenario includes four progressive hints.

After viewing all four hints, select **Reveal answer** to apply a suitable configuration and select the correct cause.

Run the simulation and submit the conclusion to verify the answer.

### Undo

Undo restores the previous case action or settings. Run the simulation again to refresh the outcomes.

### Reset

Reset case restores the scenario's starting conditions.

### Completion Tracking

Completed scenarios are saved using Unity's PlayerPrefs system and remain recorded across Play sessions on the same machine.

## Limitations

The Studio models quantum behavior through simulation. It does not execute circuits on physical quantum hardware or implement hardware error mitigation.
