# GitHub Copilot Instructions for ThisRimOfMine (Continued)

## Mod Overview and Purpose

ThisRimOfMine (Continued) is an updated version of the Asterions mod for the RimWorld game. The mod aims to recreate the bombed-out remains of a besieged city, inspired by the game "This War Of Mine" by 11bit studios. The mod includes various features such as prototype city cluster generation, city block generation, street grid generation, loot generation, and thematic quests and events. The mod requires the Ideology and Royalty DLCs for full functionality.

## Key Features and Systems

- **City Cluster Generation:** Generates prototype city clusters on the world map.
- **City Block Generation:** Generates city blocks on the player map.
- **Street Grid Generation:** Generates street grids within the city blocks.
- **Loot Generation:** Adds loot to the city environment.
- **Debris Generation:** Generates prototype debris to enhance the bombed-out city aesthetic.
- **Filth and Damage Generation:** Adds contextual filth and damage to simulate the effects of the siege.
- **Customizable Mod Settings:** Allows players to adjust various aspects of the mod's behavior.
- **Game Conditions:** Includes game conditions like shelling nearby, adding to the immersive experience.

## Coding Patterns and Conventions

1. **File Organization:** C# source files are organized into logical folders based on their functionality (e.g., BiomeWorker, CompProperties).
2. **Code Style:** Follows standard RimWorld coding conventions, including naming conventions and structure.
3. **Comments:** Use clear and concise comments to explain complex logic or important decisions.
4. **Error Handling:** Implement appropriate error handling to ensure the mod's stability.
5. **Modding Standards:** Adhere to the RimWorld modding guidelines and standards for compatibility and maintainability.

## XML Integration

1. **Def Files:** Use XML files to define game elements such as biomes, game conditions, pawn kinds, scenarios, and map generation steps.
2. **Def Naming:** Use clear and descriptive names for XML definitions to improve readability and maintainability.
3. **Def Relationships:** Ensure that XML definitions are properly linked to each other to maintain consistency and functionality.
4. **Versioning:** Use semantic versioning for XML files to manage changes and updates effectively.

## Harmony Patching

1. **Patching Principles:** Use Harmony patching to extend or modify existing RimWorld functionality without modifying the core game files.
2. **Patch Naming:** Use descriptive names for Harmony patches to indicate their purpose and impact.
3. **Patch Placement:** Place Harmony patches in appropriate C# files based on their functionality.
4. **Patch Testing:** Thoroughly test Harmony patches to ensure they work as expected and do not introduce bugs.

## Suggestions for Copilot

1. **Code Snippets:** Request code snippets for common modding tasks such as generating city blocks, adding game conditions, or implementing custom components.
2. **XML Examples:** Request examples of XML definitions for biomes, game conditions, or map generation steps.
3. **Harmony Patches:** Request examples of Harmony patches for extending existing functionality or adding new features.
4. **Mod Integration:** Request guidance on integrating new features with existing mod systems to ensure compatibility and maintainability.
5. **Documentation:** Request documentation for new features or changes to help players understand and utilize them effectively.

## Additional Information

- **Mod Dependencies:** Ensure that all dependencies, such as the brrainz.harmony package, are correctly installed and configured.
- **Error Reporting:** Use the Discord channel for reporting errors and ensure that logs are uploaded using the Log Uploader for best support.
- **Mod Compatibility:** Use RimSort to sort mods for optimal compatibility and performance.

By following these guidelines and utilizing GitHub Copilot effectively, you can contribute to the continued development and improvement of ThisRimOfMine (Continued).

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

