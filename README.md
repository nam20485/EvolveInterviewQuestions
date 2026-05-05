# Evolve Interview Questions

This repository contains two small C# interview-question solutions:

- `ParkingStructures` models vehicles and parking structures with lot and garage behavior using a basic class hierarchy.
- `YbcParserLib` parses and writes YBC bend-operation records.

## Build

```bash
dotnet build EvolveInterviewQuestions.slnx
```

## ParkingStructures

`ParkingStructures` models a simple parking system with vehicles (`Car`, `Motorcycle`, and `Bus`) and parking structures (`ParkingLot` and `ParkingGarage`) using a basic class hierarchy. No implementation details are provided.

`ParkingLot` accepts any vehicle while it has full-size spaces available. `ParkingGarage` accepts only cars and motorcycles, tries to use compact spaces for vehicles under the compact weight limit, and falls back to full-size spaces when needed.

## YBC Parser

`YbcBendOperationsRecord` represents a single YBC file: a `Y\tB\tC\tR` header, one or more bend-operation rows, and a footer containing diameter, overall length, and wall thickness.

Use `YbcBendOperationsRecord.Parse(...)` to read a record as a string or a stream, and `Write()` or `Write(filePath)` to serialize the record again.
