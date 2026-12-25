## Grover search with explicit gate and readout noise for the Studio lab
from __future__ import annotations

from qiskit import QuantumCircuit, transpile
from qiskit_aer import AerSimulator
from qiskit_aer.noise import NoiseModel, ReadoutError, depolarizing_error


def build_grover_circuit(target: str = "11", iterations: int = 1) -> QuantumCircuit:
    ## Mark one bit string in Qiskit's q[n-1] ... q[0] ordering
    if len(target) not in (2, 3, 4) or any(bit not in "01" for bit in target):
        raise ValueError("target must contain two to four binary digits")
    if not 1 <= iterations <= 8:
        raise ValueError("iterations must be between 1 and 8")
    n = len(target)
    circuit = QuantumCircuit(n, n)
    circuit.h(range(n))

    def phase_flip():
        if n == 2:
            circuit.cz(0, 1)
        else:
            circuit.h(n - 1)
            circuit.mcx(list(range(n - 1)), n - 1)
            circuit.h(n - 1)

    for _ in range(iterations):
        zero_bits = [n - 1 - i for i, bit in enumerate(target) if bit == "0"]
        if zero_bits:
            circuit.x(zero_bits)
        phase_flip()
        if zero_bits:
            circuit.x(zero_bits)
        circuit.h(range(n))
        circuit.x(range(n))
        phase_flip()
        circuit.x(range(n))
        circuit.h(range(n))
    circuit.measure(range(n), range(n))
    return circuit


def _noise_model(one: float, two: float, readout: float) -> NoiseModel:
    model = NoiseModel()
    if one:
        model.add_all_qubit_quantum_error(
            depolarizing_error(one, 1), ["h", "x", "z", "rz", "ry", "sx"]
        )
    if two:
        model.add_all_qubit_quantum_error(depolarizing_error(two, 2), ["cz", "cx"])
    if readout:
        model.add_all_qubit_readout_error(ReadoutError([[1 - readout, readout], [readout, 1 - readout]]))
    return model


def run_grover(
    target: str = "11", shots: int = 1024, one_qubit_error: float = .01,
    two_qubit_error: float = .05, seed: int | None = None,
    iterations: int = 1, readout_error: float = 0,
) -> dict[str, object]:
    if not 1 <= shots <= 100000:
        raise ValueError("shots must be between 1 and 100000")
    if any(not 0 <= p <= 1 for p in (one_qubit_error, two_qubit_error, readout_error)):
        raise ValueError("error parameters must be between 0 and 1")
    circuit = build_grover_circuit(target, iterations)
    # Preserve CZ for the two-qubit circuit. Larger circuits are decomposed before simulation so noise acts on the actual supported gates.
    executable = circuit if len(target) == 2 else transpile(
        circuit, basis_gates=["h", "x", "z", "cx", "rz", "ry"],
        optimization_level=0, seed_transpiler=seed or 0,
    )
    states = [format(i, f"0{len(target)}b") for i in range(2 ** len(target))]
    def simulate(model=None):
        counts = dict(AerSimulator(noise_model=model, seed_simulator=seed)
                      .run(executable, shots=shots).result().get_counts())
        values = [counts.get(s, 0) / shots for s in states]
        return {"counts": counts, "probabilities": dict(zip(states, values)), "probability_values": values}
    return {
        "algorithm": "grover", "target": target, "shots": shots,
        "qubits": len(target), "iterations": iterations,
        "noise": {"model": "depolarizing", "one_qubit_error": one_qubit_error,
                  "two_qubit_error": two_qubit_error, "readout_error": readout_error},
        "circuit": str(circuit.draw(output="text", fold=-1)),
        "ideal": simulate(), "noisy": simulate(_noise_model(one_qubit_error, two_qubit_error, readout_error)),
    }

