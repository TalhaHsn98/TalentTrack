import {
  useEffect,
  useState
} from "react";

import {
  UserCog,
  Users,
  Briefcase
} from "lucide-react";

import {
  getMentors,
  getTrainees
} from "../services/userService";

export default function MentorsPage() {

  const [mentors, setMentors] =
    useState<any[]>([]);

  const [trainees, setTrainees] =
    useState<any[]>([]);

  const [loading, setLoading] =
    useState(true);

  useEffect(() => {

    loadData();

  }, []);

  const loadData = async () => {

    try {

      const mentorData =
        await getMentors();

      const traineeData =
        await getTrainees();

      setMentors(mentorData);
      setTrainees(traineeData);

    } catch (error) {

      console.error(error);

    } finally {

      setLoading(false);

    }
  };

  if (loading) {

    return (
      <div className="text-white text-2xl">
        Loading mentors...
      </div>
    );
  }

  return (
    <div>

      {/* HEADER */}
      <div className="mb-10">

        <h1 className="text-5xl font-bold text-gold">
          Mentors
        </h1>

        <p className="text-zinc-500 mt-2">
          Mentor workforce management
        </p>

      </div>

      {/* GRID */}
      <div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-4 gap-6">

        {
          mentors.map((mentor, index) => {

            const traineeCount =
              trainees.slice(
                index * 10,
                index * 10 + 10
              ).length;

            const placedCount =
              trainees
                .slice(index * 10,
                  index * 10 + 10)
                .filter(
                  (x) => x.isPlaced
                ).length;

            return (

              <div
                key={mentor.id}
                className="bg-card border border-zinc-800 rounded-3xl p-6 hover:border-gold transition"
              >

                {/* ICON */}
                <div className="w-16 h-16 rounded-2xl bg-yellow-900/20 border border-yellow-700/30 flex items-center justify-center">

                  <UserCog
                    className="text-gold"
                    size={28}
                  />

                </div>

                {/* NAME */}
                <h2 className="text-2xl font-bold mt-6">
                  {mentor.fullName}
                </h2>

                <p className="text-zinc-500 mt-2">
                  Senior Mentor
                </p>

                {/* STATS */}
                <div className="space-y-4 mt-8">

                  <div className="flex items-center justify-between bg-zinc-900 rounded-2xl p-4 border border-zinc-800">

                    <div className="flex items-center gap-3">

                      <Users
                        className="text-gold"
                        size={20}
                      />

                      <span>
                        Trainees
                      </span>

                    </div>

                    <span className="font-bold text-xl">
                      {traineeCount}
                    </span>

                  </div>

                  <div className="flex items-center justify-between bg-zinc-900 rounded-2xl p-4 border border-zinc-800">

                    <div className="flex items-center gap-3">

                      <Briefcase
                        className="text-green-400"
                        size={20}
                      />

                      <span>
                        Placements
                      </span>

                    </div>

                    <span className="font-bold text-xl text-green-400">
                      {placedCount}
                    </span>

                  </div>

                </div>

                {/* WORKLOAD BAR */}
                <div className="mt-8">

                  <div className="flex justify-between text-sm mb-2">

                    <span className="text-zinc-500">
                      Capacity
                    </span>

                    <span className="text-gold">
                      {traineeCount}/10
                    </span>

                  </div>

                  <div className="w-full h-3 bg-zinc-800 rounded-full overflow-hidden">

                    <div
                      className="h-full bg-gradient-to-r from-yellow-700 to-gold"
                      style={{
                        width:
                          `${(traineeCount / 10) * 100}%`
                      }}
                    />

                  </div>

                </div>

              </div>
            );
          })
        }

      </div>

    </div>
  );
}