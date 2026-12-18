# GitHub Copilot Instructions for Call of Cthulhu - Straitjackets (Continued)

## Mod Overview and Purpose

The "Call of Cthulhu - Straitjackets (Continued)" mod is an update of Jecrell's mod that introduces straitjackets to RimWorld. The purpose of this mod is to enhance the gameplay by providing a way to prevent colonists from experiencing mental breaks, thereby reducing the risk of self-harm or harm to others.

## Key Features and Systems

### Key Features
- **Straitjackets**: Colonists can equip straitjackets, which significantly reduce their work speed and movement speed while boosting their mental break threshold.
- **Craftable**: Straitjackets can be crafted at tailoring stations.
- **Multiple Languages**: The mod is available in English and French (translated by byorh2).

### Systems
- **Harmony Patching**: The mod uses Harmony for patching existing RimWorld code to integrate straitjacket functionality.
- **Apparel System**: Straitjackets are implemented as a type of apparel.
- **Mental Health System**: The mod modifies the mental health system to integrate straitjackets.

## Coding Patterns and Conventions

### Coding Patterns
- **Modular Design**: The mod is designed to be modular, with different classes handling specific aspects such as apparel, utility functions, and harmony patches.
- **Harmony Patching**: Harmony patches are used to modify existing RimWorld methods to add or alter functionality.

### Conventions
- **Naming Conventions**: Classes and methods follow PascalCase naming conventions.
- **Code Comments**: Code is well-commented to explain the purpose of different sections and logic.

## XML Integration

The mod uses XML files to define various RimWorld objects such as hediffs, jobs, thing definitions, and thoughts. Here is a brief overview of the XML files:

- **HediffDefs/Straitjacket_Hediff.xml**: Defines the hediff associated with the straitjacket.
- **JobDefs/Straitjacket_Jobs.xml**: Defines jobs related to the straitjacket.
- **ThingDefs_Apparel/StraitJacket_Apparel.xml**: Defines the straitjacket as a type of apparel.
- **ThoughtDefs/Thoughts_Memory_Straitjacket.xml**: Defines thoughts related to the straitjacket.

## Harmony Patching

The mod uses Harmony to patch existing RimWorld methods to integrate straitjacket functionality. Some key harmony patches include:

- **CurrentPossibleMoodBreaksPostFix**: Modifies the possible mood breaks for colonists.
- **InterfaceDropPreFix**: Prevents colonists from dropping items while wearing a straitjacket.
- **SetNextOptimizeTickPreFix**: Adjusts optimization ticks for colonists wearing straitjackets.

## Suggestions for Copilot

1. **Harmony Patching**: Provide examples of how to patch RimWorld methods using Harmony.
2. **XML Integration**: Assist with the creation and modification of XML files for RimWorld objects.
3. **Coding Patterns**: Follow the modular design and naming conventions used in the mod.
4. **Utility Functions**: Suggest utility functions that can be used across different parts of the mod.
5. **Apparel System**: Provide examples of how to implement new types of apparel.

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
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

