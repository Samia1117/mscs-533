# Final Project - Location Heat Map

Final project for MSCS-533(A-01) - Mobile Application Development. Begins this week, due Week 8.

## What we're building

A C# / .NET MAUI app that:
- Tracks the user's location and saves it to a local SQLite database (timestamp, latitude, longitude)
- Visualizes the saved locations as a heat map, built on top of the .NET MAUI Maps component

Heat maps aren't built into MAUI Maps - the map component just gives us the base map, so the heat map view is a visualization layer we have to write ourselves on top of it.

## Deliverables

- C# source code
- Manifest file
- Screenshot of the running app, embedded in a Word document
- Link to this GitHub repo

## Plan

Treating this as a four-week project instead of a four-day one:
1. Get a basic MAUI Maps view running
2. Add location tracking + SQLite storage (timestamp, lat, lon)
3. Build the heat map visualization layer on top of the map
4. Polish, comment the code, and put together the deliverables

## Setup

Install Visual Studio (Community edition, free for Mac and Windows) and make sure to select the .NET MAUI workload during install - without it the MAUI tooling won't show up.

## Other notes

There's also a short video component on zero-day exploits as part of this assignment. The focus there should be on cybersecurity measures that make zero-day exploits harder to land, not just on defining the term.
