🎬 AnimeStreaming Project Documentation

📌 Overview

AnimeStreaming is a C# console-based application designed to demonstrate Object-Oriented Programming (OOP) concepts such as inheritance, encapsulation, and polymorphism.

The system models anime characters, including heroes and villains, and evaluates their popularity based on predefined rules.

⸻

🛠️ Technologies Used
	•	Language: C#
	•	Framework: .NET 9.0
	•	IDE: Visual Studio / VS Code

⸻

📂 Project Structure
AnimeStreaming/
│
├── Program.cs
├── Character.cs
├── PositiveCharacter.cs
├── Villain.cs
├── AnimeStreaming.csproj
└── AnimeStreaming.sln

🧩 Class Descriptions

🔹 Character (Base Class)

Represents a generic anime character.

Properties:
	•	CharacterID → Unique identifier
	•	CharacterName → Name of the character
	•	AnimeName → Name of the anime

Methods:
	•	ShowInfo() → Displays character details
	•	CheckPopularity() → Virtual method (default returns false)

⸻

🔹 PositiveCharacter (Derived Class)

Represents a hero or positive character.

Additional Properties:
	•	PowerLevel → Strength level
	•	IsMainCharacter → Indicates main role (Yes/No)
	•	NumberOfEpisodes → Total appearances

Overridden Methods:
	•	CheckPopularity() → Returns true if:
	•	Character is main character
	•	Power level > 9000
	•	Appears in more than 150 episodes
	•	ShowInfo() → Displays full details including popularity

⸻

🔹 Villain (Derived Class)

Represents an antagonist.

Additional Properties:
	•	EvilScore → Villain strength
	•	FinalBattleOutcome → “Won” or “Defeated”

Methods:
	•	ShowInfo() → Displays villain details

⸻

⚠️ Merge Conflict Issue

There is a merge conflict in Villain.cs. Fix it by replacing with:
public override bool CheckPopularity()
{
    return EvilScore > 80 && FinalBattleOutcome.Equals("Won", StringComparison.OrdinalIgnoreCase);
}
🚀 Program Flow
	1.	Create objects:
	•	Positive character (Naruto)
	•	Secondary character
	•	Villain
	2.	Call ShowInfo() method
	3.	Evaluate popularity using CheckPopularity()
  ⚠️ Improvements Needed
	•	Fix merge conflict
	•	Use bool instead of string for IsMainCharacter
	•	Add dynamic user input
	•	Improve validation

⸻

🚀 Future Enhancements
	•	Add anime database
	•	Implement ranking system
	•	Build Web API or UI
	•	Add episode tracking system

⸻

👨‍💻 Author

Developed as a learning project to practice C# OOP concepts.
