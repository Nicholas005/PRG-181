# 🎮 RetroSlice – Game Token Credit System

> **PRG1X2 | Project Milestone 1** · Belgium Campus iTversity · 40 Marks

A C# console application for **RetroSlice**, an entertainment complex featuring an arcade, bowling alley, and pizzeria. The app determines which loyal customers (*Retroslicers*) qualify for game token credit based on a set of eligibility criteria.

---

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Qualification Criteria](#qualification-criteria)
- [Menu Options](#menu-options)
- [Mark Allocation](#mark-allocation)
- [Getting Started](#getting-started)
- [Academic Integrity](#academic-integrity)

---

## Overview

Uncle Rocco Calzone needs a system to evaluate his loyal customers and decide who qualifies for game token credit. The application captures applicant records and runs them through a set of business rules to determine eligibility.

Each applicant record includes:

| Field | Description |
|---|---|
| Name | Applicant's full name |
| Age | Used to determine employment check rules |
| High Score Rank | Arcade performance score |
| Starting Date | Date they became a loyal customer |
| Pizzas Consumed | Total pizzas eaten since first visit |
| Bowling High Score | Bowling performance score |
| Employment Status | Employed / Parent employed (for under-18s) |
| Slush-Puppy Flavour | Preference (e.g. Gooey Gulp Galore) |
| Slush-Puppies Consumed | Total slush-puppies since first visit |

---

## Features

- ✅ Capture unlimited applicant records via console input
- ✅ Evaluate each applicant against all credit qualification rules
- ✅ Store qualified applicants in a collection
- ✅ Count and display approved vs denied applications
- ✅ Enum-driven menu for clean navigation
- ✅ Follows camelCase conventions and includes inline comments

---

## Qualification Criteria

An applicant is **granted** game token credit if they meet **all** of the following:

- [ ] Is employed *(or their parents are, if they are under 18)*
- [ ] Has been a loyal customer for **at least 2 years**
- [ ] Has a **high score rank above 2000**, OR a **bowling high score above 1500**, OR a **combined average above 1200**
- [ ] Has eaten an average of **at least 3 pizzas per month**

> ⚠️ **Automatic Denial** – Game tokens are denied if the applicant has consumed **4 or fewer slush-puppies per month**, OR if their flavour preference is **'Gooey Gulp Galore'**.

---

## Menu Options

The application uses a C# `enum` to drive the following menu:

```
╔══════════════════════════════════════╗
║         RetroSlice Token System      ║
╠══════════════════════════════════════╣
║  1. Capture Details                  ║
║  2. Check Game Token Credit          ║
║  3. Show Arcade & Bowling Stats      ║
║  4. Exit                             ║
╚══════════════════════════════════════╝
```

---

## Mark Allocation

| Criteria | Marks |
|---|:---:|
| Variable declarations | 2 |
| Menu display and navigation (Enum usage) | 4 |
| Capturing applicant details (Collections used) | 6 |
| Credit check (2 marks per successful check) | 12 |
| Displaying credit stats (count display in a nice format) | 6 |
| Method calls and definitions | 6 |
| Correct output | 2 |
| Programming standards (comments and camelCase) | 2 |
| **Total** | **40** |

---

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (6.0 or later recommended)
- Any C# IDE (Visual Studio, Rider, or VS Code with C# extension)

### Running the Application

```bash
# Clone the repository
git clone https://github.com/<your-username>/retroslice-token-system.git

# Navigate to the project folder
cd retroslice-token-system

# Build and run
dotnet run
```

### Group Members

| Name | Student Number |
|---|---|
| Viashin Pillay | 601742 |
| Nicholas Vronka | 601596 |

> **Note:** Groups of 3 are required. Solo submissions are not permitted.

---

## Academic Integrity

> ⚠️ Belgium Campus uses plagiarism detection software. Any submitted work found to be plagiarised will receive **0 marks** for the entire project.

- Late submissions are **not accepted**
- Missing the deadline results in an **automatic 0**
- All code must be the original work of the group members listed above

---

*PRG1X2 · Project Milestone 1 · Belgium Campus iTversity*
