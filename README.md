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

## License

The project's original code is available under the MIT License. Third-party packages and any future assets retain their own licenses.
