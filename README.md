# Mnemonic-Machine

Mnemonic-Machine is an interactive laboratory for exploring Grover's search algorithm and the effects of simulated quantum noise. Mnemonic Studio pairs a Unity interface with a Python and Qiskit Aer backend, allowing learners to explore circuit operations, adjust parameters, compare measurement outcomes, and complete guided investigations.

## Features

- **Quantum search** — Explore two- to four-qubit searches with selectable marked states.
- **Circuit walkthrough** — Examine preparation, oracle, diffusion, and measurement.
- **Simulation controls** — Adjust Grover iterations, gate noise, readout errors, and measurement shots.
- **Simulation outcomes** — Compare results with and without simulated noise.
- **Interactive tutorials** — Learn fundamental concepts through an introduction and an accessible reference guide.
- **Investigations** — Complete ten scenarios with hints, undo, answer reveal, and saved progress.

## Technologies

- Unity 6
- C#
- Python
- Qiskit
- Qiskit Aer

## Documentation

- [Studio Guide](Studio_Scenarios.md)
- [System Architecture](docs/architecture.md)
- [Simulation Methodology](docs/methodology.md) (Mathematical foundations, noise modeling, experimental procedures, and evaluation metrics)
- [Experimental Study](docs/experiments.md) (Research questions, hypotheses, controlled experiments, data collection, and analysis procedures)
- [AI Collaboration Log](docs/AI_log.md)

## Getting Started

The Unity-to-Python integration currently runs in the **macOS Unity Editor**.

### 1. Set up Python

From the repository root, run

```bash
cd Backend
python3 -m venv .venv
source .venv/bin/activate
python -m pip install -r requirements.txt
```

### 2. Test the simulator

```bash
python -m Core_Mechanics --target 111 --iterations 2 --shots 1024 --readout-error 0.02
```

The command returns JSON containing the circuit, measurement counts, and estimated probabilities.

### 3. Open Mnemonic Studio

1. Open Unity Hub.
2. Add the `Mnemonic-Studio` folder as a project.
3. Open the project using Unity `6000.6.10f1`.
4. Open `Assets/QuantumLab.unity`.
5. Press **Play**.
6. Select **Run simulation**.

Unity expects the Python interpreter at `Backend/.venv/bin/python`.

## Project Structure

```text
Mnemonic-Machine/
├── Backend/
│   ├── Core_Mechanics/
│   │   ├── __init__.py
│   │   ├── __main__.py
│   │   └── grover_simulation.py
│   ├── tests/
│   │   └── test_grover.py
│   └── requirements.txt
├── Mnemonic-Studio/
│   ├── Assets/
│   │   ├── QuantumLab.unity
│   │   └── QuantumLabController.cs
│   ├── Packages/
│   └── ProjectSettings/
├── Studio_Scenarios.md
├── LICENSE
└── README.md
```

## Testing

From the `Backend` directory with the virtual environment activated, run

```bash
python -m unittest discover -s tests -v
```

The tests cover marked-state selection, iteration behavior, noise effects, output distributions, and input validation.

## Simulation Model

The backend supports one marked state, two to four qubits, and adjustable Grover iterations.

Each Grover iteration applies the oracle followed by the diffuser. Measurement occurs after the selected number of iterations.

The simulator supports depolarizing gate noise and independent symmetric readout errors. Both outcome columns use finite-shot measurements, so estimated probabilities can fluctuate between runs.

## Limitations

- The Studio currently supports Grover's search algorithm.
- The circuit visualization represents conceptual stages rather than every decomposed gate.
- Noise settings represent simulated error parameters rather than calibrated hardware measurements.
- The standalone Unity application does not launch the Python backend.
- The current Python integration requires the macOS Unity Editor.

## Mnemonic Studio Gallery

### Studio Overview

![Mnemonic Studio circuit overview](docs/images/Studio_Overview.png)

The Studio displays a step-by-step visualization of Grover's algorithm.
This example shows a four-qubit search for the marked state `1010`,
with three Grover iterations and the diffuser stage highlighted.
The outcomes panel compares the sampled measurement distributions.

### Quantum Noise Comparison

![Quantum noise comparison](docs/images/Noise_Comparison.png)

This simulation explores how gate noise and readout errors affect
Grover's search. With three qubits and 4,096 shots, the marked state
`010` appears in approximately 93.5% of noiseless measurements and
16.3% of measurements with the selected noise settings.

### Guided Investigations

![Scenario 06 investigation](docs/images/Guided_Investigation.png)

The investigation mode presents learners with a problem that requires
adjusting simulation parameters and identifying the cause. Scenario 06
asks learners to configure a search across 16 possible records.
Progressive hints, undo, and answer reveal support experimentation.

### Interactive Lab Tutorial

![Reading simulation outcomes tutorial](docs/images/Interactive_Tutorial.png)

The Lab Tutorial explains the concepts behind the simulation controls
and measurement results. This example helps learners interpret the
difference between outcomes collected with and without simulated noise.

## License

The project's original code is available under the [MIT License](LICENSE).

Third-party packages retain their respective licenses.
