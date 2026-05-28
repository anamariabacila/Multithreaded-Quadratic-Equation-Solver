# Multithreaded Quadratic Equation Solver

A C# console application created for the Operating Systems Laboratory.  
The project solves a quadratic equation using multiple threads synchronized with Windows API events.

## Features

- Reads the coefficients `a`, `b`, and `c`
- Validates that `a` is not zero
- Calculates the discriminant
- Computes both equation solutions
- Uses multiple WinAPI threads
- Synchronizes execution with WinAPI events

## Technologies

- C#
- .NET Framework 4.7.2
- Windows API
- Multithreading
- Console Application

## Project Structure

```text
Multithreaded-Quadratic-Equation-Solver/
├── lab_ecuatiagr2/
│   ├── Properties/
│   ├── App.config
│   ├── Program.cs
│   ├── WinApiClass.cs
│   └── lab_ecuatiagr2.csproj
├── .gitattributes
├── .gitignore
├── README.md
└── lab_ecuatiagr2.slnx
```

- `Program.cs` contains the main application logic and thread functions.
- `WinApiClass.cs` contains the Windows API imports used for threads and events.
- `App.config` contains the application configuration.
- `lab_ecuatiagr2.csproj` is the C# project file.
- `lab_ecuatiagr2.slnx` is the Visual Studio solution file.

## How It Works

The application creates separate threads for reading coefficients, calculating the discriminant, computing `x1`, computing `x2`, and displaying the final results.

The threads are synchronized using Windows API events, so each step starts only after the required previous step is completed.

## How to Run

1. Clone the repository:

```bash
git clone https://github.com/anamariabacila/Multithreaded-Quadratic-Equation-Solver.git
```

2. Open `lab_ecuatiagr2.slnx` in Visual Studio.

3. Build and run the project.

4. Enter the values for `a`, `b`, and `c` in the console.

## Purpose

This project was developed as a laboratory assignment to demonstrate multithreading and synchronization using Windows API events.
