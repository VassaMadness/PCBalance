# PCBalance - Inverse RAM cleaner for Windows

RAM cleaners focus on a specific program. **PCBalance works the other way around:** it takes all the processes running on your computer, and you simply choose which ones to leave untouched (for example, your game and system processes).

<img width="688" height="586" alt="image" src="https://github.com/user-attachments/assets/94def472-3b8b-4922-ab36-a0254a677550" />

## What it does
### Inverse flow
Instead of attacking one specific process, PCBalance takes **all** the processes on the computer, except your exclusions, and:

- **Cleans** their RAM.
- **Suspends** them (optional), so they stop generating new garbage in RAM.

### RAM unloading to disk
PCBalance trims the working set of each process. Windows moves those memory pages out of physical RAM, to the page file on disk or to the memory compression store.

- The cleaning interval is **customizable** (in milliseconds), so you control how often the RAM is unloaded.
- An **SSD or NVMe** drive is strongly recommended. 

### Timer resolution
based on the **[TimerTool]** project.

## Controls

| Control | What it does |

| `>>` / `<<` | Move processes between the "ignored" list and the "to clean" list |

| **Free** | Cleans the RAM of every process in the list, once |

| **Ram Cleaner** | Repeats the cleaning automatically, at the interval you set |

| **Freeze With Clean** | Also suspends each process (only once per process) |

| **UnFree** | Resumes every suspended process |

| **Refresh** | Reloads the process list and the exclusions |

| **WinApi DPI** | Applies the timer resolution you set |

| Game boxes | Drag your game's `.exe` (or double-click and paste its path) to exclude it |

Suspended processes are resumed automatically when you close PCBalance, or when you uncheck **Freeze With Clean**.

## Exclusions

The exclusion list is saved in `Excepcion.txt`, next to `PCBalance.exe`.

Keep these processes excluded, or Windows may stop responding when they are suspended: `Taskmgr`, `ctfmon`, `TextInputHost`, `ShellExperienceHost`, `StartMenuExperienceHost`, `SearchHost`, `fontdrvhost`, `WUDFHost`, `MpDefenderCoreService`.

## Requirements

- Windows 7 SP1 or later (64-bit recommended)
- .NET Framework 4.8 (already included in Windows 10 version 1903 and later, and in Windows 11)
- **Run as administrator.** Without it, Windows will not let PCBalance clean or suspend most processes.
- SSD or NVMe recommended
