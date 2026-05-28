import { useState } from "react";

export default function
ManageSkillsPage() {

  const availableSkills = [

    "Banking",
    "Healthcare",
    "Finance",
    "AI",
    "Cloud",
    "Systems",
    "React",
    "Angular",
    ".NET",
    "SQL"

  ];

  const [selectedSkills,
    setSelectedSkills] =
      useState<string[]>([
        "Banking",
        ".NET"
      ]);

  const toggleSkill =
  (
    skill: string
  ) => {

    if (
      selectedSkills.includes(skill)
    ) {

      setSelectedSkills(

        selectedSkills.filter(
          x => x !== skill
        )
      );

    } else {

      setSelectedSkills([
        ...selectedSkills,
        skill
      ]);
    }
  };

  const handleSave = () => {

    console.log(selectedSkills);

    alert(
      "Skills Updated Successfully"
    );
  };

  return (

    <div className="min-h-screen bg-black text-white p-8">

      <div className="max-w-6xl mx-auto">

        <div className="mb-10">

          <h1 className="text-5xl font-bold">

            Manage Skills

          </h1>

          <p className="text-zinc-500 mt-3">

            Update technical and domain expertise

          </p>

        </div>

        <div className="bg-card border border-zinc-800 rounded-3xl p-8">

          <div className="flex flex-wrap gap-4">

            {
              availableSkills.map(
                skill => (

                <button
                  key={skill}
                  onClick={() =>
                    toggleSkill(skill)
                  }
                  className={
                    selectedSkills.includes(skill)

                    ? "bg-yellow-900/30 border border-yellow-700 text-gold px-6 py-4 rounded-2xl transition"

                    : "bg-zinc-900 border border-zinc-800 text-zinc-400 px-6 py-4 rounded-2xl hover:border-yellow-700 transition"
                  }
                >

                  {skill}

                </button>
              ))
            }

          </div>

          <button
            onClick={handleSave}
            className="mt-10 bg-gradient-to-r from-black via-yellow-700 to-black px-8 py-4 rounded-2xl font-semibold tracking-wide hover:opacity-90 transition"
          >

            SAVE SKILLS

          </button>

        </div>

      </div>

    </div>
  );
}