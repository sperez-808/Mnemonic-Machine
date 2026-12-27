# Experimental Study

## 1. Research Objective

This study investigates how quantum noise, circuit configuration, and measurement sample size affect Grover's search algorithm.

Mnemonic-Machine provides an interactive environment for conducting controlled experiments and comparing simulated quantum search outcomes.

### Research Question

How do gate errors, readout errors, and circuit depth influence the probability of successfully identifying a marked state in Grover's algorithm?

### Supporting Questions

- Which type of modeled error produces the greatest reduction in search success?
- How does increasing the number of Grover iterations affect performance?
- How does increasing the number of qubits influence sensitivity to noise?
- How do measurement shots affect the reliability of estimated probabilities?
- Under what conditions does adding another Grover iteration become counterproductive?

---

## 2. Experimental Setup

### Software

- Python
- Qiskit
- Qiskit Aer
- Unity
- C#

### Simulation Variables

| Variable | Role | Values |
|---|---|---|
| Qubits | Search space size | 2, 3, 4 |
| Marked state | Search target | Valid binary states |
| Grover iterations | Number of oracle-diffuser repetitions | Configurable |
| One-qubit noise | Single-qubit gate error strength | Configurable |
| Two-qubit noise | Two-qubit gate error strength | Configurable |
| Readout error | Probability of an incorrect reported bit | Configurable |
| Shots | Number of measurement samples | Configurable |

### Primary Measurement

The primary performance metric is the percentage of shots that produce the marked state.

$$
P_{\text{target}} =
\frac{\text{Target count}}{\text{Total shots}}
\times 100
$$

### Secondary Measurements

- Difference between noiseless and noisy success rates
- Variation across repeated runs
- Distribution of non-target outcomes
- Number of iterations required for high ideal success

---

## 3. Baseline Experiments

Before introducing noise, establish a reference for each supported register size.

### Procedure

1. Set all noise parameters to zero.
2. Select the number of qubits.
3. Choose a valid marked state.
4. Set the Grover iteration count.
5. Run the simulation.
6. Record the target-state frequency.
7. Compare the observed frequency with the theoretical probability.

### Theoretical Reference

For one marked state:

$$
P_{\text{success}} =
\sin^2\left((2k+1)
\arcsin\left(\frac{1}{\sqrt{2^n}}\right)\right)
$$

Where

- \(n\) is the number of qubits.
- \(k\) is the number of Grover iterations.

### Expected Reference Values

| Qubits | Search States | Iterations | Theoretical Success |
|---|---:|---:|---:|
| 2 | 4 | 1 | 100% |
| 3 | 8 | 2 | 94.53% |
| 4 | 16 | 3 | 96.13% |

These values come from the mathematical model. Actual sampled results may vary.

### Recorded Results

| Qubits | Iterations | Target | Shots | Theoretical | Observed |
|---|---:|---|---:|---:|---:|
| 2 | 1 | 11 | 4096 | 100% | Pending |
| 3 | 2 | 010 | 4096 | 94.53% | Pending |
| 4 | 3 | 1010 | 4096 | 96.13% | Pending |

---

## 4. Experiment A — One-Qubit Noise

### Objective

Determine how errors in single-qubit gates affect the probability of finding the marked state.

### Hypothesis

Increasing one-qubit noise will generally reduce target-state success relative to the noiseless reference.

### Independent Variable

One-qubit noise strength.

### Dependent Variable

Observed target-state success rate.

### Controlled Variables

- Qubits: 3
- Marked state: `010`
- Iterations: 2
- Two-qubit noise: 0%
- Readout error: 0%
- Shots: 4096

### Procedure

1. Begin with one-qubit noise at 0%.
2. Run the simulation and record both target frequencies.
3. Increase one-qubit noise to 1%.
4. Repeat at 3%, 5%, 10%, and 20%.
5. Repeat each condition five times.
6. Calculate the mean success rate for each condition.

### Hypothesis Evaluation

Determine whether the average noisy success rate decreases as the one-qubit noise parameter increases.

### Results

| One-Qubit Noise | Mean Noiseless Success | Mean Noisy Success | Difference |
|---:|---:|---:|---:|
| 0% | Pending | Pending | Pending |
| 1% | Pending | Pending | Pending |
| 3% | Pending | Pending | Pending |
| 5% | Pending | Pending | Pending |
| 10% | Pending | Pending | Pending |
| 20% | Pending | Pending | Pending |

### Observations

Pending data collection.

### Conclusion

Pending analysis.

---

## 5. Experiment B — Two-Qubit Noise

### Objective

Investigate how errors in two-qubit operations affect Grover's search.

### Hypothesis

Increasing two-qubit noise will generally reduce target-state success, with the size of the effect depending on the number and arrangement of affected gates.

### Independent Variable

Two-qubit noise strength.

### Dependent Variable

Observed target-state success rate.

### Controlled Variables

- Qubits: 3
- Marked state: `010`
- Iterations: 2
- One-qubit noise: 0%
- Readout error: 0%
- Shots: 4096

### Procedure

1. Set two-qubit noise to 0%.
2. Run the simulation.
3. Increase two-qubit noise through the values in the results table.
4. Repeat each condition five times.
5. Calculate the mean success rate.
6. Compare the results with Experiment A.

### Results

| Two-Qubit Noise | Mean Noiseless Success | Mean Noisy Success | Difference |
|---:|---:|---:|---:|
| 0% | Pending | Pending | Pending |
| 1% | Pending | Pending | Pending |
| 3% | Pending | Pending | Pending |
| 5% | Pending | Pending | Pending |
| 10% | Pending | Pending | Pending |
| 20% | Pending | Pending | Pending |

### Observations

Pending data collection.

### Conclusion

Pending analysis.

---

## 6. Experiment C — Readout Error

### Objective

Determine how incorrect measurement reporting influences the observed search result.

### Hypothesis

Increasing readout error will reduce the observed frequency of the marked state when the noiseless circuit strongly favors that state.

### Independent Variable

Readout error probability.

### Dependent Variable

Observed target-state success rate.

### Controlled Variables

- Qubits: 3
- Marked state: `010`
- Iterations: 2
- One-qubit noise: 0%
- Two-qubit noise: 0%
- Shots: 4096

### Procedure

1. Run the simulation with readout error set to 0%.
2. Increase readout error gradually.
3. Record the target frequency and non-target outcomes.
4. Repeat each condition five times.
5. Compare the observed distribution with the noiseless reference.

### Results

| Readout Error | Mean Noiseless Success | Mean Noisy Success | Difference |
|---:|---:|---:|---:|
| 0% | Pending | Pending | Pending |
| 0.5% | Pending | Pending | Pending |
| 1% | Pending | Pending | Pending |
| 2% | Pending | Pending | Pending |
| 5% | Pending | Pending | Pending |
| 10% | Pending | Pending | Pending |

### Interpretation

Readout errors affect the classical reporting of measured bits.

For a three-qubit register, an incorrect report on any one bit can change the complete target string.

### Observations

Pending data collection.

### Conclusion

Pending analysis.

---

## 7. Experiment D — Grover Iterations

### Objective

Investigate how the number of Grover iterations affects search performance.

### Hypothesis

Success will increase toward an optimal iteration count and may decrease with additional iterations.

### Independent Variable

Number of Grover iterations.

### Dependent Variable

Target-state success rate.

### Controlled Variables

- Qubits: 3
- Marked state: `010`
- All noise parameters: 0%
- Shots: 4096

### Procedure

1. Begin with one Grover iteration.
2. Record the observed success rate.
3. Increase the iteration count one step at a time.
4. Compare each result with the theoretical formula.
5. Repeat the experiment for two and four qubits.
6. Repeat selected conditions with gate noise enabled.

### Results

| Iterations | Theoretical Success | Observed Success |
|---:|---:|---:|
| 1 | 78.13% | Pending |
| 2 | 94.53% | Pending |
| 3 | 33.01% | Pending |
| 4 | 1.56% | Pending |
| 5 | 60.17% | Pending |

The theoretical values in this table assume three qubits and one marked state.

### Research Question

Does the iteration count with the highest ideal success also produce the highest observed success under noise?

### Observations

Pending data collection.

### Conclusion

Pending analysis.

---

## 8. Experiment E — Measurement Shots

### Objective

Evaluate how measurement sample size affects the stability of probability estimates.

### Hypothesis

Larger shot counts will generally produce more stable estimates across repeated runs.

### Independent Variable

Number of measurement shots.

### Dependent Variable

Variation in observed target success across repeated runs.

### Controlled Variables

- Qubits: 3
- Marked state: `010`
- Iterations: 2
- One-qubit noise: 1%
- Two-qubit noise: 5%
- Readout error: 2%

### Procedure

1. Select the smallest available shot count.
2. Run the simulation ten times.
3. Record the noisy target-state percentage after each run.
4. Increase the shot count.
5. Repeat until all selected shot counts have been tested.
6. Compare the mean and standard deviation of the results.

### Suggested Shot Counts

| Shots | Repetitions |
|---:|---:|
| 128 | 10 |
| 256 | 10 |
| 512 | 10 |
| 1024 | 10 |
| 4096 | 10 |
| 8192, if supported | 10 |

### Results

| Shots | Mean Success | Standard Deviation |
|---:|---:|---:|
| 128 | Pending | Pending |
| 256 | Pending | Pending |
| 512 | Pending | Pending |
| 1024 | Pending | Pending |
| 4096 | Pending | Pending |
| 8192 | Optional | Optional |

### Observations

Pending data collection.

### Conclusion

Pending analysis.

---

## 9. Experiment F — Search Space and Noise Sensitivity

### Objective

Investigate how increasing the size of the search space affects performance under fixed noise settings.

### Hypothesis

Larger search configurations may experience greater performance degradation when their compiled circuits require more noisy gate operations.

### Independent Variable

Number of qubits.

### Dependent Variable

Difference between noiseless and noisy target success.

### Controlled Variables

- One-qubit noise: 1%
- Two-qubit noise: 5%
- Readout error: 0%
- Shots: 4096
- One marked state per search

### Procedure

1. Run a two-qubit search with one iteration.
2. Run a three-qubit search with two iterations.
3. Run a four-qubit search with three iterations.
4. Record the target-state success rates.
5. Repeat each configuration five times.
6. Compare the compiled gate counts if available.

### Results

| Qubits | Iterations | Noiseless Success | Noisy Success | Difference |
|---:|---:|---:|---:|---:|
| 2 | 1 | Pending | Pending | Pending |
| 3 | 2 | Pending | Pending | Pending |
| 4 | 3 | Pending | Pending | Pending |

### Interpretation

This experiment changes both the register size and the iteration count.

Any observed difference may reflect changes in circuit depth, gate count, or gate composition as well as register size.

Further experiments would be needed to isolate these effects.

### Observations

Pending data collection.

### Conclusion

Pending analysis.

---

## 10. Data Collection Template

Use one row per simulation run.

| Run | Experiment | Qubits | Target | Iterations | 1Q Noise | 2Q Noise | Readout | Shots | Noiseless % | Noisy % |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | A | 3 | 010 | 2 | 0% | 0% | 0% | 4096 | Pending | Pending |
| 2 | A | 3 | 010 | 2 | 1% | 0% | 0% | 4096 | Pending | Pending |
| 3 | A | 3 | 010 | 2 | 3% | 0% | 0% | 4096 | Pending | Pending |

Add additional rows as experiments are completed.

Record random seeds when available. Use different seeds for independent repetitions and retain them for reproducibility.

---

## 11. Data Analysis

### Mean Success Rate

For \(r\) repeated runs:

$$
\bar{P} =
\frac{1}{r}\sum_{i=1}^{r}P_i
$$

### Sample Standard Deviation

$$
s =
\sqrt{
\frac{\sum_{i=1}^{r}(P_i-\bar{P})^2}
{r-1}
}
$$

Standard deviation describes how much the observed success rates vary between runs.

### Absolute Change

$$
\Delta P =
P_{\text{no noise}}-P_{\text{with noise}}
$$

When success rates are expressed as percentages, this difference is measured in percentage points.

### Relative Loss

$$
L =
\frac{P_{\text{no noise}}-P_{\text{with noise}}}
{P_{\text{no noise}}}
\times 100\%
$$

Relative loss is undefined when the noiseless reference is zero.

### Example Calculation

Suppose a simulation produces the following results.

| Condition | Target Success |
|---|---:|
| No noise | 94% |
| With noise | 76% |

The absolute decrease is

$$
94-76=18
$$

This represents a decrease of 18 percentage points.

The relative loss is

$$
\frac{94-76}{94}\times100
\approx19.15\%
$$

This example illustrates the calculation using hypothetical values.

---

## 12. Recommended Visualizations

### Figure 1 — Noise Strength vs. Search Success

Plot noise strength on the horizontal axis and target success on the vertical axis.

Create separate series for one-qubit noise, two-qubit noise, and readout error.

### Figure 2 — Iterations vs. Success Probability

Plot the number of Grover iterations against theoretical and observed success.

This figure should help illustrate the periodic behavior of Grover's algorithm.

### Figure 3 — Shots vs. Sampling Variation

Plot shot count against the standard deviation across repeated runs.

### Figure 4 — Register Size vs. Performance Loss

Compare the absolute difference between noiseless and noisy success for two-, three-, and four-qubit configurations.

Include the iteration count and noise settings in the figure caption.

---

## 13. Threats to Validity

### Simplified Noise Models

Depolarizing gate noise and symmetric readout errors represent selected error mechanisms.

Physical quantum devices can exhibit additional effects that are not captured by these models.

### Limited Register Sizes

The supported register sizes are small.

Results from these experiments cannot establish how the same behavior scales to large quantum computers.

### Circuit Compilation

Gate decomposition and transpilation can affect which operations receive noise.

Comparisons should account for compiled gate counts and circuit depth when possible.

### Sampling Variation

Finite measurement samples introduce uncertainty.

A single simulation run is insufficient to establish a consistent trend.

### Comparability of Error Parameters

Equal numerical settings for different error models do not necessarily represent equal physical error rates or equal effects on circuit performance.

---

## 14. Research Findings

### Finding 1

Pending experimental results.

### Finding 2

Pending experimental results.

### Finding 3

Pending experimental results.

### Unexpected Results

Record observations that differ from the original hypotheses.

### Limitations of the Findings

Document any limitations encountered during data collection and analysis.

---

## 15. Final Research Conclusion

This section will be completed after the experiments have been conducted.

The conclusion should address the original research question using measured evidence.

It should identify which hypotheses were supported, which were unsupported, and what additional experiments could clarify the findings.
