## A configurable two-qubit Lov Grover simulation with ideal and noisy runs

from __future__ import annotations

from qiskit import QuantumCircuit
from qiskit_aer import AerSimulator
from qiskit_aer.noise import NoiseModel, depolarizing_error


def _validate_inputs(
    target: str,
    shots: int,
    one_qubit_error: float,
    two_qubit_error: float,
) -> None:
    if len(target) != 2 or any(bit not in "01" for bit in target):
        raise ValueError("target must be a two-bit string such as '11'.")
    if shots < 1:
        raise ValueError("shots must be at least 1.")
    for label, probability in (
        ("one_qubit_error", one_qubit_error),
        ("two_qubit_error", two_qubit_error),
    ):
        if not 0.0 <= probability <= 1.0:
            raise ValueError(f"{label} must be between 0 and 1.")


def build_grover_circuit(target: str = "11") -> QuantumCircuit:
    """
    Build one Grover iteration for a two-qubit marked state, and the displayed target uses the 
    usual bit-string order (q1 q0), so target``"01"`` marks q1=0, q0=1
    """
    if len(target) != 2 or any(bit not in "01" for bit in target):
        raise ValueError("target must be a two-bit string such as '11'.")

    circuit = QuantumCircuit(2, 2)
    circuit.h([0, 1])

    # Conjugating CZ by X gates marks the selected basis state
    if target[0] == "0":
        circuit.x(1)
    if target[1] == "0":
        circuit.x(0)
    circuit.cz(0, 1)
    if target[1] == "0":
        circuit.x(0)
    if target[0] == "0":
        circuit.x(1)

    # Two-qubit Grover diffuser, up to a global phase
    circuit.h([0, 1])
    circuit.x([0, 1])
    circuit.cz(0, 1)
    circuit.x([0, 1])
    circuit.h([0, 1])
    circuit.measure([0, 1], [0, 1])
    return circuit


def _noise_model(one_qubit_error: float, two_qubit_error: float) -> NoiseModel:
    model = NoiseModel()
    model.add_all_qubit_quantum_error(
        depolarizing_error(one_qubit_error, 1), ["h", "x"]
    )
    model.add_all_qubit_quantum_error(
        depolarizing_error(two_qubit_error, 2), ["cz"]
    )
    return model


def _counts_to_probabilities(counts: dict[str, int], shots: int) -> dict[str, float]:
    states = ("00", "01", "10", "11")
    return {state: counts.get(state, 0) / shots for state in states}


def run_grover(
    target: str = "11",
    shots: int = 1024,
    one_qubit_error: float = 0.01,
    two_qubit_error: float = 0.05,
    seed: int | None = None,
) -> dict[str, object]:
    # Run ideal and depolarizing-noise simulations and return JSON-friendly data
    _validate_inputs(target, shots, one_qubit_error, two_qubit_error)
    circuit = build_grover_circuit(target)

    ideal_result = AerSimulator(seed_simulator=seed).run(
        circuit, shots=shots
    ).result()
    noisy_result = AerSimulator(
        noise_model=_noise_model(one_qubit_error, two_qubit_error),
        seed_simulator=seed,
    ).run(circuit, shots=shots).result()

    ideal_counts = ideal_result.get_counts()
    noisy_counts = noisy_result.get_counts()
    return {
        "algorithm": "grover",
        "target": target,
        "shots": shots,
        "noise": {
            "model": "depolarizing",
            "one_qubit_error": one_qubit_error,
            "two_qubit_error": two_qubit_error,
        },
        "circuit": circuit.draw(output="text", fold=-1).__str__(),
        "ideal": {
            "counts": ideal_counts,
            "probabilities": _counts_to_probabilities(ideal_counts, shots),
        },
        "noisy": {
            "counts": noisy_counts,
            "probabilities": _counts_to_probabilities(noisy_counts, shots),
        },
    }
