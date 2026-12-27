import unittest

from Core_Mechanics.grover_simulation import build_grover_circuit, run_grover

class GroverTests(unittest.TestCase):
    def test_two_qubit_targets(self):
        for target in ("00", "01", "10", "11"):
            with self.subTest(target=target):
                result = run_grover(target, 256, 0, 0, seed=42)
                self.assertEqual(result["ideal"]["probabilities"][target], 1)
                self.assertEqual(result["noisy"]["probabilities"][target], 1)

    def test_iteration_overshoot(self):
        best = run_grover("111", 2048, 0, 0, seed=42, iterations=2)
        extra = run_grover("111", 2048, 0, 0, seed=42, iterations=4)
        self.assertGreater(best["ideal"]["probabilities"]["111"], .90)
        self.assertLess(extra["ideal"]["probabilities"]["111"], .05)

    def test_readout_and_gate_noise(self):
        clean = run_grover("11", 4096, 0, 0, seed=42)
        gate = run_grover("11", 4096, .01, .18, seed=42)
        read = run_grover("11", 4096, 0, 0, seed=42, readout_error=.18)
        for result in (gate, read):
            self.assertLess(result["noisy"]["probabilities"]["11"],
                            clean["noisy"]["probabilities"]["11"])
            self.assertAlmostEqual(sum(result["noisy"]["probability_values"]), 1)

    def test_four_qubit_output(self):
        result = run_grover("1010", 256, 0, 0, seed=42)
        self.assertEqual(len(result["noisy"]["probability_values"]), 16)
        self.assertGreater(result["ideal"]["probabilities"]["1010"], .4)

    def test_validation(self):
        for target, iterations in (("1", 1), ("12", 1), ("111", 0), ("111", 9)):
            with self.subTest(target=target, iterations=iterations):
                with self.assertRaises(ValueError):
                    build_grover_circuit(target, iterations)
        with self.assertRaises(ValueError):
            run_grover(readout_error=1.1)

if __name__ == "__main__":
    unittest.main()
