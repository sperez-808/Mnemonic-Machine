# Simulation Methodology

## 1. Overview

Mnemonic-Machine explores how quantum search behaves under ideal conditions and simulated hardware errors. The project uses Grover's algorithm to demonstrate how quantum operations influence the probability of finding a marked state.

The simulation provides an interactive environment for studying the relationship between circuit configuration, noise, measurement, and search performance.

## 2. Mathematical Foundation

### Search Space

A quantum register containing \(n\) qubits represents a computational basis with \(N\) possible states.

$$
N = 2^n
$$

| Qubits | Possible States |
|---|---:|
| 2 | 4 |
| 3 | 8 |
| 4 | 16 |

Each computational basis state is represented by a binary string. For example, a three-qubit register contains the states `000` through `111`.

### Initial Superposition

Hadamard gates prepare the register in an equal superposition of all possible basis states.

$$
|\psi_0\rangle =
\frac{1}{\sqrt{N}}\sum_{x=0}^{N-1}|x\rangle
$$

Before applying Grover's operations, each state has an equal probability of being measured.

For a single marked state, the initial probability of finding it is:

$$
P_{\text{initial}} = \frac{1}{N}
$$

### Oracle

The oracle identifies the marked state by reversing the sign of its probability amplitude.

$$
O|x\rangle =
\begin{cases}
-|x\rangle & x = \text{target} \\
|x\rangle & x \neq \text{target}
\end{cases}
$$

This phase change does not immediately increase the probability of measuring the target. Its importance becomes apparent when the diffuser acts on the resulting quantum state.

### Diffuser

The diffuser reflects the amplitudes of the states about their average.

$$
D = 2|s\rangle\langle s| - I
$$

Here, \(|s\rangle\) represents the initial equal superposition and \(I\) is the identity operator.

The interaction between the oracle and diffuser produces interference that can increase the probability of measuring the marked state.

### Grover Iterations

One Grover iteration consists of an oracle followed by a diffuser.

$$
G = DO
$$

For a single marked state, the theoretical success probability after \(k\) iterations is:

$$
P_{\text{success}} =
\sin^2((2k+1)\theta)
$$

where

$$
\theta = \arcsin\left(\frac{1}{\sqrt{N}}\right)
$$

Increasing the number of iterations does not always improve performance. Excessive iterations can reduce the probability of measuring the target.

| Qubits | Example Optimal Iterations | Theoretical Success |
|---|---:|---:|
| 2 | 1 | 100% |
| 3 | 2 | 94.53% |
| 4 | 3 | 96.13% |

These values assume one marked state and an ideal, noiseless circuit.

## 3. Noise Modeling

Real quantum devices can introduce errors during gate execution and measurement. Mnemonic-Machine models selected forms of these errors to make their effects observable.

### One-Qubit Noise

One-qubit noise represents errors associated with individual single-qubit gates.

The simulation uses a depolarizing noise model to describe how a quantum state can become less distinguishable from a completely mixed state.

For a standalone single-qubit state, the channel can be expressed as:

$$
\mathcal{E}(\rho) =
(1-\lambda)\rho + \lambda\frac{I}{2}
$$

Here, \(\rho\) is the density matrix and \(\lambda\) is the depolarizing parameter.

Increasing this setting can weaken the intended effect of single-qubit operations.

### Two-Qubit Noise

Two-qubit noise applies to gates acting on two qubits.

These operations help implement the relationships between qubits required by the oracle and diffuser. Errors introduced during their execution can reduce the effectiveness of the search.

For a standalone two-qubit state, the corresponding depolarizing channel is:

$$
\mathcal{E}(\rho) =
(1-\lambda)\rho + \lambda\frac{I}{4}
$$

In a larger circuit, the channel acts on the relevant subsystem.

### Readout Error

Readout error represents the possibility that a measured qubit is reported incorrectly.

For a symmetric readout error probability \(p\), the classical reporting model is:

| Actual Bit | Reported Correctly | Reported Incorrectly |
|---|---:|---:|
| 0 | \(1-p\) | \(p\) |
| 1 | \(1-p\) | \(p\) |

Unlike gate noise, readout error affects the reported measurement result after the quantum operations have taken place.

The readout setting allows users to investigate how measurement errors can obscure an otherwise successful search.

## 4. Measurement and Sampling

A shot represents one execution and measurement of the circuit.

The simulator estimates the probability of each outcome using its observed frequency.

$$
\hat{P}(x) =
\frac{\text{Count}(x)}{\text{Total shots}}
$$

For example, if the target appears 890 times in 1,024 shots:

$$
\hat{P}(\text{target}) =
\frac{890}{1024}
\approx 86.91\%
$$

### No Noise

The no-noise result represents a simulation with gate and readout errors disabled.

It provides a reference for evaluating the effect of the selected noise settings.

### With Noise

The with-noise result represents a simulation using the configured gate and readout error settings.

Comparing the two distributions helps reveal changes in the probability of finding the marked state.

### Sampling Variation

Measurement outcomes are probabilistic. Two runs can produce slightly different results even when their settings are identical.

Increasing the number of shots generally reduces sampling uncertainty.

An approximate standard error for an estimated outcome probability is:

$$
SE(\hat{P}) =
\sqrt{\frac{\hat{P}(1-\hat{P})}{S}}
$$

where \(S\) is the number of shots.

More shots improve the precision of the estimate. They do not remove gate or readout errors from the modeled circuit.

## 5. Experimental Design

The simulator supports controlled experiments in which one setting changes while the others remain fixed.

### Experiment A — Iteration Count

**Objective**

Investigate how repeated Grover iterations affect the probability of finding the target.

**Procedure**

1. Select a three-qubit register.
2. Choose a marked state.
3. Set all noise parameters to zero.
4. Run the simulation with one iteration.
5. Repeat with two, three, and four iterations.
6. Compare the target-state frequencies with the theoretical success probabilities.

**Expected behavior**

The target probability should initially increase and may decrease after the best iteration count is exceeded.

### Experiment B — One-Qubit Noise

**Objective**

Examine how errors on single-qubit gates affect search performance.

**Procedure**

1. Fix the register size, marked state, iteration count, and shot count.
2. Set two-qubit noise and readout error to zero.
3. Increase one-qubit noise in controlled increments.
4. Record the target-state frequency after each run.
5. Compare the results with the no-noise reference.

**Expected behavior**

Higher noise levels can reduce the probability of measuring the target.

### Experiment C — Two-Qubit Noise

**Objective**

Investigate the sensitivity of Grover's search to errors in two-qubit operations.

**Procedure**

1. Fix the circuit configuration.
2. Set one-qubit noise and readout error to zero.
3. Increase two-qubit noise gradually.
4. Record the target-state frequency.
5. Compare the results across register sizes and iteration counts.

**Expected behavior**

Circuits containing more noisy two-qubit operations may show greater degradation in search performance.

### Experiment D — Readout Error

**Objective**

Study how measurement errors influence the reported outcome distribution.

**Procedure**

1. Set gate noise to zero.
2. Select a fixed marked state and iteration count.
3. Increase the readout error setting.
4. Compare the no-noise and with-noise outcomes.
5. Observe how incorrect bit reports redistribute the measured results.

**Expected behavior**

Readout errors can cause successful quantum outcomes to be recorded as different bit strings.

### Experiment E — Measurement Shots

**Objective**

Explore how sample size affects the stability of estimated probabilities.

**Procedure**

1. Keep all circuit and noise settings fixed.
2. Run the simulation using a small shot count.
3. Repeat the run several times.
4. Increase the shot count and repeat.
5. Compare the variation between runs.

**Expected behavior**

Larger samples should generally produce more stable probability estimates.

## 6. Evaluation Metrics

### Target Success Rate

The fraction of measurements that produce the marked state.

$$
P_{\text{target}} =
\frac{\text{Target measurements}}{\text{Total shots}}
$$

### Change in Target Success

The difference between the no-noise and with-noise target frequencies.

$$
\Delta P =
P_{\text{no noise}} - P_{\text{with noise}}
$$

A positive value indicates a lower observed target frequency in the noisy simulation.

Small negative values can occur because of sampling variation or the particular modeled error effects.

### Relative Performance Loss

When the no-noise target probability is greater than zero, relative performance loss can be calculated as:

$$
L =
\frac{P_{\text{no noise}}-P_{\text{with noise}}}
{P_{\text{no noise}}}
\times 100\%
$$

This metric helps compare changes across configurations with different starting success rates.

## 7. Reproducibility

For meaningful comparisons, record the following information for each experiment.

- Number of qubits
- Marked state
- Number of Grover iterations
- One-qubit noise setting
- Two-qubit noise setting
- Readout error setting
- Number of measurement shots
- No-noise target frequency
- With-noise target frequency
- Software versions and random seeds, when available

Repeat experiments where possible to distinguish consistent effects from random sampling variation.

## 8. Learning Scenarios

Mnemonic-Machine includes ten guided scenarios that encourage users to reason about quantum search behavior.

The scenarios ask users to interpret outcomes, identify possible causes, adjust simulation settings, and evaluate the results.

Each scenario supports progressive hints, undo functionality, and answer revelation. Completion tracking allows users to monitor their progress.

The scenarios reinforce the relationship between mathematical concepts and practical simulation decisions.

## 9. Limitations

The simulator provides a simplified model of quantum computation.

Current limitations include:

- A small range of supported register sizes.
- A single marked state per search.
- Depolarizing gate noise as a simplified representation of hardware errors.
- Readout errors modeled separately from gate errors.
- No direct execution on physical quantum hardware.
- No comprehensive modeling of device-specific effects such as crosstalk, drift, or correlated errors.

The simulation is intended for experimentation and education. Its results should not be interpreted as a benchmark of a specific quantum processor.

## 10. Future Research Directions

Potential extensions include:

- Comparing depolarizing noise with amplitude damping and phase damping.
- Investigating how circuit depth affects accumulated errors.
- Supporting multiple marked states.
- Comparing theoretical probabilities with repeated simulation results.
- Exploring additional quantum algorithms.
- Comparing simulated outcomes with publicly documented hardware measurements.

## 11. References

- Grover, L. K. (1996). [A Fast Quantum Mechanical Algorithm for Database Search](https://arxiv.org/abs/quant-ph/9605043).
- IBM Quantum. [Grover's Algorithm](https://qiskit.qotlabs.org/learning/modules/computer-science/grovers).
- IBM Quantum. [Choosing the Number of Iterations](https://qiskit.qotlabs.org/learning/courses/fundamentals-of-quantum-algorithms/grover-algorithm/number-of-iterations).
- Qiskit Aer. [Building Noise Models](https://qiskit.github.io/qiskit-aer/tutorials/3_building_noise_models.html).
- Qiskit Aer. [Depolarizing Error](https://qiskit.github.io/qiskit-aer/stubs/qiskit_aer.noise.depolarizing_error.html).
- Nielsen, M. A., and Chuang, I. L. *Quantum Computation and Quantum Information*. Cambridge University Press.
