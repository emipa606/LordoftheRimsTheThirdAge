# GitHub Copilot Instructions for Lord of the Rims - The Third Age (Continued)

## Mod Overview and Purpose

The "Lord of the Rims - The Third Age (Continued)" is an unofficial port of the original "Lord of the Rims - The Third Age" mod created by erdelf and Jecrell. This mod is intended to update and maintain the Medieval-themed gameplay experience for RimWorld players. It will eventually be removed if and when Jecrell returns to manage the project.

## Key Features and Systems

- **Removed Modern Content**: All items, incidents, and technologies beyond the Medieval period are removed to create a more focused and immersive medieval playthrough.
- **Added Medieval Content**: New items, recipes, and scenarios are added to enhance the medieval experience. This includes:
  - A blacksmith forge for forging steel.
  - Iron and mithril as new resources.
  - Medieval-style pantries and salt barrels for food storage.
  - Two new scenarios featuring Lord of the Rings races.
- **Rebalancing**: The mod rebalances the iron resource to make it the primary mineable resource instead of steel.
- **Technology Limit Option**: An option to disable the technology limit is added, replacing the mod "Lord of the Rims - Unlimited."
- **Compatibility**: Added support for Combat Extended (no longer updated) and Simple FX: Smoke.

## Coding Patterns and Conventions

This mod follows standard RimWorld modding conventions and practices. Key patterns include:

- **Mod Order**: Always place this mod high on your mod order list to ensure proper functionality.
- **Dependencies**: The mod depends on HugsLib, JecsTools, and brrainz.harmony for compatibility and smooth operation.
- **XML Definitions**: XML files are used to define new items, recipes, and scenarios. These files are located in the `Defs` directory.
- **Harmony Patching**: Harmony patching is used to modify the behavior of vanilla RimWorld methods and add new functionality.

## XML Integration

The mod extensively uses XML files to define new items, recipes, and scenarios. Key XML files include:

- `LotR_Buildings_Base.xml`: Defines base building definitions.
- `LotR_Cram.xml`: Defines recipes and items related to cram.
- `LotR_Iron.xml`: Defines recipes, slag, and iron-related items.
- `LotR_Lighting.xml`: Defines lighting-related items.
- `LotR_Pantry.xml`: Defines medieval-style pantries and salt barrels.

## Harmony Patching

Harmony patching is a crucial part of the mod, allowing for the modification of vanilla RimWorld methods. Key harmony patches include:

- `CEPatch\SteamWorldCE.cs`: Contains patches for compatibility with Combat Extended.
- `CEPatch\LetterTracker_MapComponentTick.cs`: Contains a patch to modify map component ticking behavior.
- `RemoveModernStuff\AutoRotate.cs`: Contains a patch to automatically rotate items.
- `RemoveModernStuff\BackstoryHandler.cs`: Contains patches to handle backstories and remove incompatible ones.
- `RemoveModernStuff\Building_RottableFixer.cs`: Contains patches to fix rottable item handling.

## Suggestions for Copilot

To effectively use GitHub Copilot for this mod, consider the following suggestions:

1. **Understand the XML Schema**: Familiarize yourself with the RimWorld XML schema to understand how to define new items, recipes, and scenarios.
2. **Use Harmony Patching Templates**: Utilize templates for harmony patches to ensure proper integration and functionality.
3. **Follow Coding Conventions**: Adhere to the established coding patterns and conventions used in the mod to maintain consistency.
4. **Mod Order Management**: Always ensure that the mod order is correctly configured to avoid conflicts and ensure proper functionality.
5. **Test Thoroughly**: Test changes made with Copilot thoroughly to ensure they do not introduce bugs or conflicts with other mods.

By following these guidelines, developers can effectively use GitHub Copilot to enhance and maintain the "Lord of the Rims - The Third Age (Continued)" mod.

---
**Note:** For support and discussion, join the Lord of the Rims channel. If you encounter errors, use the Log Uploader to share your log files for assistance.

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

