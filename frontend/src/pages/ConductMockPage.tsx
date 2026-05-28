import { useState } from "react";

export default function
ConductMockPage() {

  const criteria = [

    "Systems",
    "Agile",
    "BA",
    "Communication"

  ];

  const [candidate, setCandidate] =
    useState("");

  const [overallScore,
    setOverallScore] =
      useState(7);

  const [feedback,
    setFeedback] =
      useState("");

  const [scores, setScores] =
    useState<Record<string, number>>({

      Systems: 3,
      Agile: 2,
      BA: 1,
      Communication: 4

    });

  const handleScoreChange =
  (
    key: string,
    value: number
  ) => {

    setScores({

      ...scores,

      [key]: value

    });
  };

  const handleSubmit = () => {

    console.log({

      candidate,

      overallScore,

      feedback,

      scores

    });

    alert(
      "Mock Interview Saved"
    );
  };

  return (

    <div className="min-h-screen bg-black text-white p-8">

      <div className="max-w-5xl mx-auto">

        <div className="mb-10">

          <h1 className="text-5xl font-bold">

            Conduct Mock Interview

          </h1>

          <p className="text-zinc-500 mt-3">

            Evaluate trainee readiness and performance

          </p>

        </div>

        <div className="bg-card border border-zinc-800 rounded-3xl p-8 space-y-8">

          {/* CANDIDATE */}
          <div>

            <label className="block mb-3 text-zinc-400">

              Candidate Name

            </label>

            <input
              type="text"
              value={candidate}
              onChange={(e) =>
                setCandidate(
                  e.target.value
                )
              }
              className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
            />

          </div>

          {/* OVERALL SCORE */}
          <div>

            <label className="block mb-3 text-zinc-400">

              Overall Score (1–10)

            </label>

            <input
              type="number"
              min={1}
              max={10}
              value={overallScore}
              onChange={(e) =>
                setOverallScore(
                  Number(e.target.value)
                )
              }
              className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
            />

          </div>

          {/* CRITERIA */}
          <div>

            <h2 className="text-3xl font-bold mb-6">

              Evaluation Criteria

            </h2>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">

              {
                criteria.map(
                  criterion => (

                  <div
                    key={criterion}
                    className="bg-zinc-900 border border-zinc-800 rounded-2xl p-6"
                  >

                    <div className="flex items-center justify-between">

                      <h3 className="text-xl font-semibold">

                        {criterion}

                      </h3>

                      <input
                        type="number"
                        min={0}
                        max={5}
                        value={
                          scores[criterion]
                        }
                        onChange={(e) =>
                          handleScoreChange(
                            criterion,
                            Number(
                              e.target.value
                            )
                          )
                        }
                        className="w-24 bg-black border border-zinc-700 rounded-xl px-4 py-3 focus:outline-none focus:border-yellow-600"
                      />

                    </div>

                  </div>
                ))
              }

            </div>

          </div>

          {/* FEEDBACK */}
          <div>

            <label className="block mb-3 text-zinc-400">

              Feedback

            </label>

            <textarea
              rows={6}
              value={feedback}
              onChange={(e) =>
                setFeedback(
                  e.target.value
                )
              }
              className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
            />

          </div>

          {/* SAVE */}
          <button
            onClick={handleSubmit}
            className="bg-gradient-to-r from-black via-yellow-700 to-black px-8 py-4 rounded-2xl font-semibold tracking-wide hover:opacity-90 transition"
          >

            SAVE MOCK INTERVIEW

          </button>

        </div>

      </div>

    </div>
  );
}