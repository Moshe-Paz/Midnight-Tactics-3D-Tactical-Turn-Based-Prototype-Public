# 3D Turn-Based Strategy Game (Unity 6)

A 3D grid-based turn-based strategy game inspired by tactical games such as XCOM, built in Unity 6 using C#.

This project was developed while following Code Monkey’s Turn-Based Strategy course and was later expanded to include additional mechanics, gameplay systems, and architectural improvements.

## Features

* Grid-based movement system
* Turn-based combat
* Enemy AI with score-based decision making
* Multiple unit actions:

  * Move
  * Shoot
  * Grenade throw
  * Melee attack
  * Object interaction (doors & switches)
* Action Point system
* Health & combat system
* Tactical camera controls
* Interactive level objective system
* Pathfinding system
* Support multi-floor grid

## Technical Highlights

* Modular action system using inheritance (`BaseAction`)
* Event-driven communication using Events, Actions, and Delegates
* Generic grid architecture (`GridSystem<T>`)
* Custom pathfinding implementation
* Interfaces for reusable gameplay interactions
* Independent systems with separated responsibilities

## Built With

* Unity 6
* C#
* Cinemachine

## Play

Playable demo: https://scarecrew.itch.io/midnight-tactics
