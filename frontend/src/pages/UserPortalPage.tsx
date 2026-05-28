import { useNavigate } from "react-router-dom";

export default function UserPortalPage() {

  const navigate = useNavigate();

  const fullName =
    localStorage.getItem("fullName");

  const role =
    localStorage.getItem("role");

  return (

    <div className="min-h-screen bg-black text-white p-8">

      {/* HEADER */}
      <div className="flex items-center justify-between mb-10">

        <div>

          <h1 className="text-5xl font-bold">

            Welcome,
            {" "}

            <span className="text-gold">

              {fullName}

            </span>

          </h1>

          <p className="text-zinc-500 mt-3 text-lg">

            Trainee Self-Service Portal

          </p>

        </div>

        <div className="bg-yellow-900/20 border border-yellow-700/30 text-gold px-5 py-3 rounded-2xl">

          {role}

        </div>

      </div>

      {/* TOP METRICS */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">

        {/* CURRENT STATUS */}
        <div className="bg-card border border-zinc-800 rounded-3xl p-8">

          <p className="text-zinc-500 uppercase text-sm">

            Current Status

          </p>

          <h2 className="text-3xl font-bold mt-4 text-gold">

            Marketing

          </h2>

        </div>

        {/* DAYS */}
        <div className="bg-card border border-zinc-800 rounded-3xl p-8">

          <p className="text-zinc-500 uppercase text-sm">

            Days In Marketing

          </p>

          <h2 className="text-3xl font-bold mt-4 text-red-500">

            31 Days

          </h2>

        </div>

        {/* PROFILE */}
        <div className="bg-card border border-zinc-800 rounded-3xl p-8">

          <p className="text-zinc-500 uppercase text-sm">

            Profile Completion

          </p>

          <h2 className="text-3xl font-bold mt-4 text-green-400">

            72%

          </h2>

        </div>

      </div>

      {/* QUICK ACTIONS */}
      <div className="bg-card border border-zinc-800 rounded-3xl p-8 mt-10">

        <h2 className="text-3xl font-bold mb-8">

          Quick Actions

        </h2>

        <div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-4 gap-6">

          {/* EDIT PROFILE */}
          <button
            onClick={() => navigate("/portal/profile")}
            className="bg-zinc-900 border border-zinc-800 hover:border-gold rounded-3xl p-8 text-left transition"
          >

            <h3 className="text-2xl font-bold text-gold">

              Edit Profile

            </h3>

            <p className="text-zinc-500 mt-3">

              Update personal and professional details

            </p>

          </button>

          {/* UPDATE SKILLS */}
            <button
            onClick={() =>
                navigate("/portal/skills")
            }
            className="bg-zinc-900 border border-zinc-800 hover:border-gold rounded-3xl p-8 text-left transition"
            >

            <h3 className="text-2xl font-bold text-gold">

                Skills

            </h3>

            <p className="text-zinc-500 mt-3">

                Manage technical and domain expertise

            </p>

            </button>

          {/* VISA */}
          <button
            onClick={() =>
                navigate("/portal/visa")
            }
            className="bg-zinc-900 border border-zinc-800 hover:border-gold rounded-3xl p-8 text-left transition"
            >

            <h3 className="text-2xl font-bold text-gold">

              Visa Info

            </h3>

            <p className="text-zinc-500 mt-3">

              Update immigration and work authorization

            </p>

          </button>

          {/* MOCKS */}
          <button
            onClick={() =>
                navigate("/mock")
            }
            className="bg-zinc-900 border border-zinc-800 hover:border-gold rounded-3xl p-8 text-left transition"
            >

            <h3 className="text-2xl font-bold text-gold">

              Mock Interviews

            </h3>

            <p className="text-zinc-500 mt-3">

              Review mock feedback and scores

            </p>

          </button>

        </div>

      </div>

    </div>
  );
}