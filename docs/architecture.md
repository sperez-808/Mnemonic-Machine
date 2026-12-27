# System Architecture

## Overview

Mnemonic-Machine combines a Unity-based learning interface with a Python
quantum simulation backend. The architecture separates interactive
visualization from quantum circuit construction and simulation.

## System Components

| Component | Technology | Responsibility |
|---|---|---|
| Mnemonic Studio | Unity, C# | Interactive controls, circuit visualization, tutorials, and investigations |
| Simulation Controller | C# | Passes simulation parameters to Python and processes returned results |
| Quantum Backend | Python, Qiskit | Constructs Grover circuits and validates inputs |
| Simulation Engine | Qiskit Aer | Executes ideal and noisy quantum simulations |
| Progress Tracking | Unity PlayerPrefs | Stores completed investigations and introduction status |

## Simulation Workflow

1. The user selects a marked state, qubit count, iteration count, noise settings, and measurement shots.
2. Unity passes these parameters to the Python command-line entry point.
3. Python constructs the Grover circuit using Qiskit.
4. Qiskit Aer simulates the circuit with noise disabled and with the selected noise settings.
5. Python returns measurement counts and estimated probabilities as JSON.
6. Unity updates the outcome charts and displays the simulation status.

## Component Responsibilities

### Unity Interface

The Unity interface provides the interactive learning environment.

Its responsibilities include

- Managing simulation settings.
- Displaying the conceptual stages of Grover's algorithm.
- Comparing measured outcome distributions.
- Presenting tutorials and guided investigations.
- Validating scenario completion.
- Saving completed scenarios through PlayerPrefs.

### Python Backend

The backend provides the computational model independently of the Unity interface.

The `Core_Mechanics` package contains

- `grover_simulation.py` — Circuit construction, noise configuration, and simulation.
- `__main__.py` — Command-line input and JSON output.
- `__init__.py` — Package initialization.

The backend can also be run directly from Terminal.

### Qiskit Aer

Qiskit Aer executes the quantum circuits under ideal and noisy conditions.

The simulator supports

- Two to four qubits.
- One marked state.
- Adjustable Grover iterations.
- One-qubit and two-qubit depolarizing noise.
- Independent symmetric readout errors.
- Configurable measurement shots.

## Design Decisions

### Separation of Interface and Simulation

Keeping quantum simulation in Python allows the computational backend to
be tested independently of Unity. It also makes the simulation accessible
through both the command line and the graphical interface.

### JSON Communication

The backend returns structured JSON containing simulation parameters,
circuit information, measurement counts, and estimated probabilities.

Unity parses this output to update the visualization.

### Guided Learning

Tutorials and investigations connect theoretical concepts with observable
simulation outcomes.

Users can change parameters, compare results, request hints, and submit
conclusions.

## Testing

Python unit tests cover

- Marked-state selection.
- Grover iteration behavior.
- Gate and readout noise.
- Probability distributions.
- Input validation.

Run the tests from the `Backend` directory

```bash
python -m unittest discover -s tests -v
```

## Current Limitations

The Unity-to-Python connection currently runs in the macOS Unity Editor.

The circuit visualization represents conceptual stages. It does not display
every decomposed gate or the full quantum state.

Standalone application integration and physical quantum hardware execution
remain outside the current implementation.
