## Command-line entry point for the Grover laboratory
import argparse
import json

from .grover_simulation import run_grover


def main():
    parser = argparse.ArgumentParser(description="Run a Grover search simulation.")
    parser.add_argument("--target", default="11")
    parser.add_argument("--shots", type=int, default=1024)
    parser.add_argument("--one-qubit-error", type=float, default=.01)
    parser.add_argument("--two-qubit-error", type=float, default=.05)
    parser.add_argument("--readout-error", type=float, default=0)
    parser.add_argument("--iterations", type=int, default=1)
    parser.add_argument("--seed", type=int)
    args = parser.parse_args()
    try:
        result = run_grover(args.target, args.shots, args.one_qubit_error,
                            args.two_qubit_error, args.seed, args.iterations, args.readout_error)
    except ValueError as exc:
        parser.error(str(exc))
    print(json.dumps(result))


if __name__ == "__main__":
    main()
