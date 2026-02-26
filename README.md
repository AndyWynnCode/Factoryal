# Factoryal

Factoryal is a simple console application for finding factorials in factory-style games like **Beltmatic** and possibly the unreleased, **Another Game About Automation**.  

Tested on relatively early levels, so results may vary

- Computes factorials for game mechanics
- Uses addition, subtraction, and multiplication to find common factors
- Lightweight console application

## Usage

1. Clone the repository:

```bash
git clone https://github.com/AndyWynnCode/Factoryal.git
````

2. Navigate to the project folder:

```bash
cd Factoryal
```

3. Run the program and provide an input:

```bash
dotnet run
```

4. Enter the number to compute factorials with. The program will attempt to find the neatest sum to create that output.

## Examples

```bash
Target: 584

120 solutions found. Page 1 / 24

1. (8 * 8 * 9 + 8)
   Ops: 3, Score: 3040.19

2. (8 * 9 * 9 - 8 * 8)
   Ops: 4, Score: 4040.24

3. (3 * 3 * 8 * 8 + 8)
   Ops: 4, Score: 4046.00

4. (4 * 4 * 4 * 9 + 8)
   Ops: 4, Score: 4094.96

5. (4 * 4 * 6 * 6 + 8)
   Ops: 4, Score: 4112.24

PageUp / PageDown to browse, Enter for next number, ESC to quit.
```

```bash
Target: 2999

28 solutions found. Page 1 / 6

1. (3 * 10 * 10 * 10 - 1)
   Ops: 4, Score: 4105.76

2. (5 * 6 * 10 * 10 - 1)
   Ops: 4, Score: 4171.44

3. (4 * 5 * 5 * 5 * 6 - 1)
   Ops: 5, Score: 5142.56

4. (3 * 5 * 5 * 5 * 8 - 1)
   Ops: 5, Score: 5144.58

5. (6 * 7 * 8 * 9 - 5 * 5)
   Ops: 5, Score: 5212.22

PageUp / PageDown to browse, Enter for next number, ESC to quit.
```

## License

[GPL 3.0](LICENSE)

```

If you want, I can also make a **slightly snappier, GitHub-friendly version** that’s easier to read at a glance with emojis and code badges. It makes projects look more polished without adding complexity. Do you want me to do that?
```
