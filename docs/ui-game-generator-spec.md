# Text / Menu Game Concept Generator
## .NET Console Application Specification (Complete)

### 1) High-level goal
Build a **.NET console application** that generates **text/menu-based game concepts** with **no animations**.  
The app does not build full games. It outputs a structured **concept** made from combinable **tags** and a short human-readable description.

The generator uses predefined tag catalogs (below) and composes them into a game pitch.

---

### 2) Tech and runtime constraints
- Target: **.NET console app** (C#, **.NET 8+**).
- Cross-platform via standard console I/O.
- Pure text interface. No graphics. No animations.
- Optional persistence:
  - Save generated concepts to JSON and/or Markdown.
  - Reload and append concepts.

---

### 3) Functional requirements

#### 3.1 Main menu
- `1) Generate random game concept`
- `2) Manual tag selection`
- `3) View tag catalogs`
- `4) Export last concept`
- `5) Exit`

#### 3.2 Random game generation
Randomly pick at least:
- **1–2** from `corePatterns`
- **1** from `rulesGenres`
- **1** from `uiMetaphors`
- **1** from `timeStructures`
- **1** from `progressions`
- **1** from `tones`
- **1–2** from `domainThemes` (human or speculative)
- **1–2** from `activityThemes`

Produce a `GameConcept` object (see Data model) and display it.

#### 3.3 Manual tag selection
For each bucket, let the user:
- Pick “random,” or
- Select one or multiple tags from a numbered list.

Generate a concept from the resulting tag selections.

#### 3.4 View tag catalogs
- Browse all tags by bucket.
- Print ID, label, and description.

#### 3.5 Export last concept
- If a concept exists:
  - Ask for filename or use a default with timestamp.
  - Write JSON and optionally Markdown.
- If none exists, print a clear message.

---

### 4) Non-functional requirements
- Modular code structure:
  - `TagCatalog` (data), `Generator` (logic), `ConsoleUI` (I/O).
- Data-driven catalog:
  - Load from embedded JSON string or external `tags.json` at startup.
- Clear naming. Small methods. No hidden I/O.
- Deterministic randomness option:
  - Accept an optional seed for reproducible output.

---

### 5) Data model

```csharp
public class GameConcept
{
    public string Id { get; set; }              // slug or GUID
    public string Title { get; set; }
    public string OneLinePitch { get; set; }
    public string ShortDescription { get; set; }

    public List<string> CorePatterns { get; set; }
    public List<string> RulesGenres { get; set; }
    public List<string> UiMetaphors { get; set; }
    public List<string> TimeStructures { get; set; }
    public List<string> Progressions { get; set; }
    public List<string> Tones { get; set; }
    public List<string> DomainThemes { get; set; }
    public List<string> ActivityThemes { get; set; }
}
```

```csharp
public class TagDefinition
{
    public string Id { get; set; }          // e.g. "RESOURCE_MANAGEMENT"
    public string Label { get; set; }       // e.g. "Resource management"
    public string Description { get; set; } // short human explanation
}
```

```csharp
public class TagCatalog
{
    public List<TagDefinition> CorePatterns { get; set; }
    public List<TagDefinition> RulesGenres { get; set; }
    public List<TagDefinition> UiMetaphors { get; set; }
    public List<TagDefinition> TimeStructures { get; set; }
    public List<TagDefinition> Progressions { get; set; }
    public List<TagDefinition> Tones { get; set; }
    public List<TagDefinition> DomainThemes { get; set; }
    public List<TagDefinition> ActivityThemes { get; set; }
}
```

---

### 6) Concept generation logic

**Inputs:** Selected or random tag IDs per bucket.  
**Outputs:** `GameConcept` with title, one-liner, and short description.

1. Collect selected tag IDs for each bucket.
2. Generate a **title**. Example template candidates:
   - `"{Tone} {RulesGenre} in a {DomainTheme}"`
   - `"{DomainTheme}: {ActivityTheme} Manager"`
   - `"{UiMetaphor} {RulesGenre} – {ActivityTheme}"`
3. Generate a **one-line pitch** using tags:
   - `A {tone} {rulesGenre} about {activityThemes} set in a {domainTheme}, viewed through {uiMetaphors}.`
4. Generate a **short description** (80–200 words):
   - Define player role.
   - Explain the core loop using `corePatterns`.
   - Mention `timeStructures` and `progressions`.
   - Explicitly state it is menu/text based, no animations.
5. Optionally provide an **implementation nudge** section listing the chosen tags for downstream tools.

Provide a `--seed` option to the app for deterministic random selection.

---

### 7) Example console flow

```
> Text/Menu Game Concept Generator
1) Generate random game concept
2) Manual tag selection
3) View tag catalogs
4) Export last concept
5) Exit
> 1

[Generated Concept]
Title: Dockside Dispatch
Pitch: A cozy travel/logistics sim about emergency dispatch set in a small port authority, viewed through control-room panels.
Short Description:
You coordinate tug crews and harbor pilots across a week-based schedule...
Tags:
  CorePatterns: [SCHEDULING, ROUTE_PLANNING]
  RulesGenres: [TRAVEL_LOGISTICS_SIM]
  UiMetaphors: [CONTROL_ROOM_PANELS]
  TimeStructures: [WEEKLY_CYCLE]
  Progressions: [ESCALATING_LICENSES_TIERS]
  Tones: [COZY]
  DomainThemes: [SMALL_BUSINESS, CITY_SERVICES]
  ActivityThemes: [EMERGENCY_DISPATCH, SUPPLY_CHAIN]
```

---

### 8) Tag catalog (machine-readable JSON)
Load or embed this JSON. These are the complete tag options to use in generation.

```json
{
  "corePatterns": [
    {
      "id": "RESOURCE_MANAGEMENT",
      "label": "Resource management",
      "description": "Allocate resources like money, time, workers, energy, or cargo."
    },
    {
      "id": "SCHEDULING",
      "label": "Scheduling",
      "description": "Assign tasks to time slots, shifts, or days."
    },
    {
      "id": "QUEUE_MANAGEMENT",
      "label": "Queue management",
      "description": "Handle incoming jobs or people by approving, rejecting, or routing them."
    },
    {
      "id": "RISK_MANAGEMENT",
      "label": "Risk management",
      "description": "Make probabilistic decisions and manage chances of failure."
    },
    {
      "id": "OPTIMIZATION",
      "label": "Optimization",
      "description": "Tune parameters or configurations to maximize score or efficiency."
    },
    {
      "id": "NEGOTIATION",
      "label": "Negotiation",
      "description": "Use dialogue or offers to influence NPC demands or outcomes."
    },
    {
      "id": "PATTERN_RECOGNITION",
      "label": "Pattern recognition",
      "description": "Spot patterns in numbers, logs, maps, or text."
    },
    {
      "id": "LOGIC_SOLVING",
      "label": "Logic solving",
      "description": "Solve deduction or logic puzzles using clues and constraints."
    },
    {
      "id": "EXPLORATION_TEXTUAL",
      "label": "Textual exploration",
      "description": "Navigate locations or nodes through menus and textual descriptions."
    },
    {
      "id": "PROGRAMMING_LIGHT",
      "label": "Light programming",
      "description": "Create small scripts, routines, or rule chains that run automatically."
    },
    {
      "id": "DECK_BUILDING",
      "label": "Deck building",
      "description": "Construct a set of actions or cards that determine available moves."
    },
    {
      "id": "COLLECTION_SET_COMPLETION",
      "label": "Collection and set completion",
      "description": "Fill out catalogs, bestiaries, or achievement boards."
    },
    {
      "id": "SOCIAL_RELATIONSHIP_MANAGEMENT",
      "label": "Social relationship management",
      "description": "Balance stats like trust, loyalty, and fear across characters."
    },
    {
      "id": "CHARACTER_BUILDING",
      "label": "Character building",
      "description": "Assign skills, perks, or jobs to build up characters or units."
    },
    {
      "id": "TRIAGE",
      "label": "Triage",
      "description": "Handle more problems than resources and choose what to prioritize."
    },
    {
      "id": "TAGGING_CATEGORIZATION",
      "label": "Tagging and categorization",
      "description": "Label or classify items correctly, sometimes under pressure."
    },
    {
      "id": "ROUTE_PLANNING",
      "label": "Route planning",
      "description": "Plan paths or sequences of stops under constraints."
    },
    {
      "id": "MARKET_TRADING",
      "label": "Market trading",
      "description": "Buy and sell assets, speculating on changing prices."
    },
    {
      "id": "INFORMATION_GATHERING",
      "label": "Information gathering",
      "description": "Request reports, ask questions, and act based on new data."
    }
  ],
  "rulesGenres": [
    {
      "id": "IDLE_INCREMENTAL",
      "label": "Idle incremental",
      "description": "Numbers grow automatically while the player upgrades multipliers and systems."
    },
    {
      "id": "TYCOON_MANAGEMENT",
      "label": "Tycoon management",
      "description": "Run a business or facility with layered menus and upgrades."
    },
    {
      "id": "CITY_BASE_MANAGEMENT_MINIMAL",
      "label": "Minimal city/base management",
      "description": "Manage a city or base via abstract stats and lists rather than maps."
    },
    {
      "id": "SPORTS_MANAGEMENT",
      "label": "Sports management",
      "description": "Manage a team or league and simulate matches."
    },
    {
      "id": "LIFE_SIM_CAREER_SIM",
      "label": "Life or career sim",
      "description": "Manage the life, job, and relationships of a single character."
    },
    {
      "id": "ROGUELIKE_TEXT",
      "label": "Text roguelike",
      "description": "Procedural runs with permadeath and text or ASCII output."
    },
    {
      "id": "STRATEGY_TACTICS_ABSTRACT",
      "label": "Abstract strategy/tactics",
      "description": "Battles resolved via numbers, tables, and logs instead of visuals."
    },
    {
      "id": "CARD_GAME_MENU",
      "label": "Card game (menu-based)",
      "description": "Card draws and plays handled through text menus."
    },
    {
      "id": "VISUAL_NOVEL_CHOICE",
      "label": "Visual novel / choice story",
      "description": "Branching narrative advanced through discrete choices."
    },
    {
      "id": "IF_PARSER_LITE",
      "label": "Interactive fiction (lite parser)",
      "description": "Room descriptions and actions with simplified verb choices."
    },
    {
      "id": "MYSTERY_DEDUCTION",
      "label": "Mystery and deduction",
      "description": "Collect clues and deduce the correct explanation or culprit."
    },
    {
      "id": "HACKING_SIM_TERMINAL",
      "label": "Terminal hacking sim",
      "description": "Operate in a fake console environment with tools and logs."
    },
    {
      "id": "BUREAUCRACY_SIM",
      "label": "Bureaucracy sim",
      "description": "Process forms, approvals, and paperwork under constraints."
    },
    {
      "id": "POLITICAL_SIM",
      "label": "Political sim",
      "description": "Manage polls, laws, factions, and crises."
    },
    {
      "id": "ECONOMY_SIM",
      "label": "Economy sim",
      "description": "Model markets, supply, and demand across systems."
    },
    {
      "id": "TRAVEL_LOGISTICS_SIM",
      "label": "Travel/logistics sim",
      "description": "Control routes, vehicles, schedules, and cargo."
    },
    {
      "id": "DATING_SIM_MENU",
      "label": "Dating sim (menu-based)",
      "description": "Use choices, schedules, and gifts to manage romantic routes."
    },
    {
      "id": "PUZZLE_LOGIC_SERIES",
      "label": "Puzzle/logic series",
      "description": "A sequence of self-contained logic, word, or number puzzles."
    },
    {
      "id": "ROGUE_DECKBUILDER",
      "label": "Rogue deckbuilder",
      "description": "Short runs where a deck of actions is built over time."
    },
    {
      "id": "OFFICE_JOB_SIM",
      "label": "Office job sim",
      "description": "Handle email, tickets, and metrics in an office environment."
    }
  ],
  "uiMetaphors": [
    {
      "id": "TERMINAL_UI",
      "label": "Terminal UI",
      "description": "Single-screen text console with logs and status panes."
    },
    {
      "id": "RETRO_COMPUTER_DESKTOP",
      "label": "Retro computer desktop",
      "description": "Windows, folders, and fake applications inside the game world."
    },
    {
      "id": "SMARTPHONE_UI",
      "label": "Smartphone UI",
      "description": "Chats, notifications, and apps on a phone-like interface."
    },
    {
      "id": "PAPERWORK_DESK",
      "label": "Paperwork desk",
      "description": "Forms, files, stamps, and in/out trays."
    },
    {
      "id": "BULLETIN_BOARD",
      "label": "Bulletin board",
      "description": "Jobs, notes, and photos pinned to a board."
    },
    {
      "id": "SPREADSHEET_DASHBOARD",
      "label": "Spreadsheet dashboard",
      "description": "Tables, charts, and filters showing KPIs and stats."
    },
    {
      "id": "CONTROL_ROOM_PANELS",
      "label": "Control room panels",
      "description": "Gauges, switches, alerts, and status indicators."
    },
    {
      "id": "MAP_WITH_TOKENS_STATIC",
      "label": "Static map with tokens",
      "description": "Static map and icons, with changes described via text."
    },
    {
      "id": "CARD_TABLE",
      "label": "Card table",
      "description": "Hands, decks, and discard piles represented textually."
    },
    {
      "id": "CHAT_LOG_MESSENGER",
      "label": "Chat log / messenger",
      "description": "Everything appears as messages between characters or systems."
    },
    {
      "id": "SURVEILLANCE_MONITOR_WALL",
      "label": "Surveillance monitor wall",
      "description": "Lists of camera feeds and logs instead of live video."
    },
    {
      "id": "IN_UNIVERSE_SOFTWARE",
      "label": "In-universe software",
      "description": "The entire game happens inside one fictional app or tool."
    }
  ],
  "timeStructures": [
    {
      "id": "TURN_BASED_STRICT",
      "label": "Turn-based (strict)",
      "description": "One player input per turn followed by resolution."
    },
    {
      "id": "PHASE_BASED",
      "label": "Phase-based",
      "description": "Planning phase followed by a resolution phase each cycle."
    },
    {
      "id": "TICK_BASED_IDLE",
      "label": "Tick-based idle",
      "description": "Game state advances automatically every fixed time interval."
    },
    {
      "id": "DAY_NIGHT_CYCLE_MENU",
      "label": "Day/night cycle (menu)",
      "description": "Days are broken into discrete segments like morning and evening."
    },
    {
      "id": "WEEKLY_CYCLE",
      "label": "Weekly cycle",
      "description": "Player plans or acts in weekly slices."
    },
    {
      "id": "RUN_BASED_SHORT",
      "label": "Short runs",
      "description": "Self-contained playthroughs intended to last minutes, not hours."
    },
    {
      "id": "LONGFORM_CAMPAIGN",
      "label": "Longform campaign",
      "description": "Persistent campaign with chapters or acts."
    },
    {
      "id": "ASYNC_TIME_SKIPS",
      "label": "Asynchronous time skips",
      "description": "Large jumps in in-game time between key decisions."
    },
    {
      "id": "REALTIME_TIMER_LIGHT",
      "label": "Light realtime timers",
      "description": "Occasional timed prompts or deadlines; mostly relaxed pacing."
    }
  ],
  "progressions": [
    {
      "id": "LINEAR_STORY",
      "label": "Linear story",
      "description": "Mostly fixed sequence of events with minimal branching."
    },
    {
      "id": "BRANCHING_STORY_WEB",
      "label": "Branching story web",
      "description": "Multiple paths and endings based on choices."
    },
    {
      "id": "ROGUELIKE_META_UNLOCKS",
      "label": "Roguelike meta unlocks",
      "description": "Short runs that grant currency or unlocks for future runs."
    },
    {
      "id": "SANDBOX_OPEN_ENDED",
      "label": "Sandbox open-ended",
      "description": "No fixed end; focus on long-term optimization or collection."
    },
    {
      "id": "SCENARIO_BASED",
      "label": "Scenario-based",
      "description": "A set of independent missions, cases, or scenarios."
    },
    {
      "id": "ACHIEVEMENT_GRID",
      "label": "Achievement grid",
      "description": "A board of achievements that guide player experimentation."
    },
    {
      "id": "TECH_TREE",
      "label": "Tech tree",
      "description": "Directed unlock graph for technologies or abilities."
    },
    {
      "id": "JOB_CLASS_TREE",
      "label": "Job/class tree",
      "description": "Characters progress through jobs, classes, and specializations."
    },
    {
      "id": "RELATIONSHIP_WEB",
      "label": "Relationship web",
      "description": "Progress is tracked via evolving relationships between characters."
    },
    {
      "id": "MYSTERY_CASE_BOOK",
      "label": "Mystery case book",
      "description": "Finite set of cases to solve, each with a correct solution."
    },
    {
      "id": "ESCALATING_LICENSES_TIERS",
      "label": "Escalating licenses/tiers",
      "description": "New systems unlocked by gaining ranks, permits, or certifications."
    },
    {
      "id": "LEGACY_GENERATIONAL",
      "label": "Legacy/generational",
      "description": "Each generation or run affects the starting state of the next."
    }
  ],
  "tones": [
    {
      "id": "COZY",
      "label": "Cozy",
      "description": "Low-stress, warm, and comforting tone."
    },
    {
      "id": "SARDONIC",
      "label": "Sardonic",
      "description": "Dry, sarcastic tone with a bit of bite."
    },
    {
      "id": "GRIM",
      "label": "Grim",
      "description": "Bleak, serious tone with high stakes."
    },
    {
      "id": "ABSURDIST",
      "label": "Absurdist",
      "description": "Illogical and surreal, leaning into weirdness."
    },
    {
      "id": "CORPORATE_DRY",
      "label": "Corporate dry",
      "description": "Deadpan corporate jargon and stiff tone."
    },
    {
      "id": "NOIR",
      "label": "Noir",
      "description": "Moody, cynical, and crime-focused."
    },
    {
      "id": "OPTIMISTIC",
      "label": "Optimistic",
      "description": "Hopeful and positive outlook."
    },
    {
      "id": "APOCALYPTIC",
      "label": "Apocalyptic",
      "description": "Tone of collapse, catastrophe, and survival."
    },
    {
      "id": "DOCUMENTARY",
      "label": "Documentary",
      "description": "Detached, factual, and observational tone."
    },
    {
      "id": "PARANOID",
      "label": "Paranoid",
      "description": "Anxious and distrustful tone; threats may be hidden."
    }
  ],
  "domainThemes": [
    {
      "id": "WORKPLACE_OFFICE",
      "label": "Workplace office",
      "description": "Day-to-day office environments and politics."
    },
    {
      "id": "SMALL_BUSINESS",
      "label": "Small business",
      "description": "Running or working at a small company or shop."
    },
    {
      "id": "FREELANCER_GIG",
      "label": "Freelancer/gig work",
      "description": "Short contracts, clients, and fluctuating income."
    },
    {
      "id": "POLITICS_GOV",
      "label": "Politics and government",
      "description": "Public office, campaigns, and policy-making."
    },
    {
      "id": "ACADEMIC_SCHOOL",
      "label": "Academic/school",
      "description": "Schools, universities, and research departments."
    },
    {
      "id": "HOSPITAL_MEDICAL",
      "label": "Hospital/medical",
      "description": "Clinics, hospitals, and medical systems."
    },
    {
      "id": "LAW_COURT",
      "label": "Law and courts",
      "description": "Legal disputes, trials, and casework."
    },
    {
      "id": "JOURNALISM_MEDIA",
      "label": "Journalism/media",
      "description": "Newsrooms, broadcasting, and investigative reporting."
    },
    {
      "id": "TRANSPORT_LOGISTICS",
      "label": "Transport/logistics",
      "description": "Trucking, shipping, and routing operations."
    },
    {
      "id": "SPORTS_INDUSTRY",
      "label": "Sports industry",
      "description": "Teams, leagues, and sports business."
    },
    {
      "id": "SECURITY_CYBER",
      "label": "Security/cyber",
      "description": "Cybersecurity, breaches, and digital defense."
    },
    {
      "id": "CRIME_UNDERGROUND",
      "label": "Crime/underground",
      "description": "Gangs, smuggling, and illicit economies."
    },
    {
      "id": "RELATIONSHIPS_FAMILY",
      "label": "Family relationships",
      "description": "Family dynamics across generations."
    },
    {
      "id": "RELATIONSHIPS_ROMANCE",
      "label": "Romantic relationships",
      "description": "Dating, long-term relationships, and breakups."
    },
    {
      "id": "SPACE_STATION",
      "label": "Space station",
      "description": "Life and work aboard an orbital facility."
    },
    {
      "id": "STARSHIP_CREW",
      "label": "Starship crew",
      "description": "Operations aboard a travelling starship."
    },
    {
      "id": "CYBERPUNK_CITY",
      "label": "Cyberpunk city",
      "description": "High-tech, low-life urban sprawl."
    },
    {
      "id": "FANTASY_KINGDOM",
      "label": "Fantasy kingdom",
      "description": "Castles, guilds, and magic in a medieval-like setting."
    },
    {
      "id": "DUNGEON_ADMIN",
      "label": "Dungeon administration",
      "description": "Running a dungeon from the manager's point of view."
    },
    {
      "id": "MAGIC_SCHOOL",
      "label": "Magic school",
      "description": "Education and politics in a school for magic."
    },
    {
      "id": "POST_APOC_SETTLEMENT",
      "label": "Post-apocalyptic settlement",
      "description": "Rebuilding society after a disaster."
    },
    {
      "id": "DEMON_CORPORATION",
      "label": "Demon corporation",
      "description": "Hellish corporate structures and contracts."
    },
    {
      "id": "AI_DATA_CENTER",
      "label": "AI data center",
      "description": "Servers, jobs, and machine learning pipelines."
    },
    {
      "id": "COLONY_OUTPOST",
      "label": "Colony outpost",
      "description": "Remote outposts on new worlds."
    },
    {
      "id": "UNDERWATER_FACILITY",
      "label": "Underwater facility",
      "description": "Operations beneath the ocean surface."
    },
    {
      "id": "MUSEUM_ARCHIVE",
      "label": "Museum/archive",
      "description": "Curation, preservation, and exhibitions."
    }
  ],
  "activityThemes": [
    {
      "id": "SUPPLY_CHAIN",
      "label": "Supply chain",
      "description": "Managing flows of goods from source to customer."
    },
    {
      "id": "CUSTOMER_SUPPORT",
      "label": "Customer support",
      "description": "Handling requests, complaints, and resolutions."
    },
    {
      "id": "BUREAUCRACY_PAPERWORK",
      "label": "Bureaucracy/paperwork",
      "description": "Forms, approvals, rejections, and red tape."
    },
    {
      "id": "INVESTIGATION_DETECTIVE",
      "label": "Investigation/detective",
      "description": "Gathering clues and solving cases."
    },
    {
      "id": "ESPIONAGE",
      "label": "Espionage",
      "description": "Spying, infiltration, and covert ops."
    },
    {
      "id": "SMUGGLING",
      "label": "Smuggling",
      "description": "Moving contraband past authorities."
    },
    {
      "id": "REPAIR_MAINTENANCE",
      "label": "Repair and maintenance",
      "description": "Fixing equipment and preventing breakdowns."
    },
    {
      "id": "ANIMAL_CARE",
      "label": "Animal care",
      "description": "Feeding, breeding, and managing animals."
    },
    {
      "id": "FARMING_PLANNING",
      "label": "Farming/planning",
      "description": "Planning crops, seasons, and yields."
    },
    {
      "id": "RESEARCH_LAB",
      "label": "Research lab",
      "description": "Running experiments and managing lab resources."
    },
    {
      "id": "TALENT_AGENCY",
      "label": "Talent agency",
      "description": "Managing clients, bookings, and reputations."
    },
    {
      "id": "EVENT_PLANNING",
      "label": "Event planning",
      "description": "Coordinating schedules, vendors, and guests."
    },
    {
      "id": "CITY_SERVICES",
      "label": "City services",
      "description": "Managing utilities, sanitation, and public works."
    },
    {
      "id": "EMERGENCY_DISPATCH",
      "label": "Emergency dispatch",
      "description": "Routing police, fire, or medical units to incidents."
    }
  ]
}
```

---

### 9) Deliverables
- Compilable .NET console app source.
- Embedded `tags.json` or external file loading.
- README with run instructions and CLI flags (e.g., `--seed`, `--export`).
- Sample exported concept JSON and Markdown.

### 10) Acceptance
- App runs on Windows and Linux terminals.
- Menus work per spec.
- Random and manual generation both produce valid `GameConcept` objects.
- Export writes JSON successfully. Markdown optional but preferred.
