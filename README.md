# Mnemonic-Machine

Mnemonic-Machine is an interactive learning environment for studying quantum algorithms and noise. It connects circuit operations to measurement outcomes through visual simulation, adjustable parameters, guided explanations, and structured investigations, helping learners relate formal concepts to experimental results.

## Project direction

- **Unity (C#):** interactive circuit view, step-by-step animation, controls, and guided investigations.
- **Python and Qiskit:** quantum circuit construction and ideal/noisy simulation.
- **First learning slice:** run Grover's search with a selectable marked state, adjustable gate-noise rates, and shot count; compare ideal and noisy measurement results.

The Unity interface is planned; the first implementation is the reusable Python simulation core in `backend/`.

## Run the current simulator

```bash
cd backend
python3 -m venv .venv
source .venv/bin/activate
python -m pip install -r requirements.txt
python -m mnemonic_machine --target 11 --shots 1024 --one-qubit-error 0.01 --two-qubit-error 0.05
```

The command prints a JSON result containing the circuit, ideal and noisy counts, and measured probabilities.

# Studio investigations

Open `Mnemonic-Studio` in Unity 6000.6.10f1 and open
`Assets/QuantumLab.unity`. Press Play. The interface is created at runtime.

The circuit advances manually through four stages. Exit circuit after viewing
all four stages to browse investigations. The results remain visible below the
scenario. Expand results from the circuit view to use the full right panel.

Start a case, adjust the simulation settings, run the simulation, and select a
cause before submitting a conclusion. The fourth hint reveals the solution.
A case requires a current simulation result and the relevant settings to meet
its objective. Reset case restores its starting conditions. Tutorial pages
explain the controls and circuit concepts.

## Local simulator

The current integration runs Python from the macOS Unity Editor. From the
repository root, create the environment if it does not already exist.

```sh
cd Backend
python3 -m venv .venv
source .venv/bin/activate
python -m pip install -r requirements.txt
python -m unittest discover -s tests -v
python -m Core_Mechanics --target 111 --iterations 2 --shots 1024 --readout-error 0.02
```

The simulator supports two to four qubits, one marked state, one to eight
iterations, depolarizing gate noise, and symmetric independent readout errors.
For three and four qubits, Qiskit decomposes multi-qubit gates into the
simulation basis before applying noise. Noise values are depolarizing strengths,
not calibrated hardware gate infidelities. Outcomes are finite-shot estimates.

The circuit panel is a schematic of the four conceptual stages. The oracle and
diffuser act on the register, and the selected iteration count repeats both.
The animation highlights the selected stage. It does not display amplitudes
or the decomposed gate sequence.

Four investigations cover gate noise, excessive iterations, readout errors,
and sampling uncertainty. Completion is session-local and resets when Play
mode ends. Results depend on sampling, so runs near a threshold can vary.


# License

The project's original code is available under the MIT License. Third-party packages and any future assets retain their own licenses.
