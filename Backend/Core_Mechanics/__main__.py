## Command-line entry point for the first Grover learning slice

from __future__ import annotations

import argparse
import json

from .grover_simulation import run_grover


def main() -> None:
    parser = argparse.ArgumentParser(description="Run a two-qubit Grover simulation.")
    parser.add_argument("--target", default="11", help="marked state: 00, 01, 10, or 11")
    parser.add_argument("--shots", type=int, default=1024)
    parser.add_argument("--one-qubit-error", type=float, default=0.01)
    parser.add_argument("--two-qubit-error", type=float, default=0.05)
    parser.add_argument("--seed", type=int, default=None)
    args = parser.parse_args()

    result = run_grover(
        target=args.target,
        shots=args.shots,
        one_qubit_error=args.one_qubit_error,
        two_qubit_error=args.two_qubit_error,
        seed=args.seed,
    )
    print(json.dumps(result, indent=2))


if __name__ == "__main__":
    main()
