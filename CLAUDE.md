<!-- >>> FrogBox shared guidelines (managed; keep project rules outside this block) >>> -->
@.frogbox/CLAUDE.shared.md
<!-- <<< FrogBox shared guidelines <<< -->

# Project instructions

Project-specific rules for Claude. They override the shared FrogBox guidelines above where they conflict.
Keep this file short: every line is loaded into every session.

@Docs/PROJECT_BRIEF.md

Canonical design: before planning or implementing a milestone, read `Docs/GAME_DESIGN.md` in full. Follow established requirements; treat proposed and open decisions accordingly. Update it when the owner approves changes. It supersedes the older creative design, not historical releases.

Read the **Current** section of `Docs/MILESTONES.md` when starting work. On the cabin redesign branch, U002 is historical; only a newly owner-approved commission authorizes implementation. (Project docs live in `Docs/`, capital D.)

## Project rules
- Game code: `Assets/Scripts` (editor builders in `Assets/Scripts/Editor`). For generated scenes, change their builders rather than hand-editing generated scene content; rebuilding replaces hand edits. Retired Hall/hospital builders are not required by the redesign. Audit references before removing old systems/assets; preserve relevant assets and tooling.
- Keep HDRP, Steam Audio (`Assets/Plugins/SteamAudio`) and all ProjectSettings as they are unless the owner asks.
- Git LFS is required (see `.gitattributes`). Record every third-party asset in `Docs/ASSETS.md`.

## Verification and reporting
- Compile check: close the Editor, then `powershell -NoProfile -ExecutionPolicy Bypass -File .frogbox/scripts/check.ps1`. Build: `.frogbox/scripts/build.ps1` the same way. Both record their own GDT results; never wrap them in `gdt run`.
- Tests: the project has no Test Framework tests yet; when added, `check.ps1 -Tests EditMode`.
- With the Editor open (Unity CLI / `com.unity.pipeline`, or the `Unwritten Memories > Build Windows x64` menu), exit codes are unreliable: after observing the outcome, record it with `bash .claude/gdt/gdt.sh result --kind check|test|build --result succeeded|failed|not_run`. Never record a result you did not observe.
- When a milestone is delivered and released: `bash .claude/gdt/gdt.sh commission completed --ref U###`.

<!-- >>> FrogBox GDT (managed by the GameDevTracker installer; edits inside are replaced) -->
## FrogBox status reporting (GameDevTracker)

Hooks report session activity automatically. Reporting is best-effort: if it fails or is silent, carry on and don't debug it unless asked.
- Run real builds, compile checks and tests through the reporter so their results are recorded honestly (exit 3 = not run; pass `--dry-run` for a dry run):
  `bash .claude/gdt/gdt.sh run --kind build|check|test -- <command>` (PowerShell tool: `powershell -NoProfile -ExecutionPolicy Bypass -File .claude/gdt/gdt.ps1 run --kind ... -- <command>`)
- When the whole commission is finished and verified, not merely at the end of a reply: `bash .claude/gdt/gdt.sh commission completed` (same `gdt.ps1` form in PowerShell).
- Never claim a build, check or test result you didn't run. Don't edit `.claude/gdt/`.
<!-- <<< FrogBox GDT -->
