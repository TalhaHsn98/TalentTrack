import {
  useEffect,
  useState
} from "react";

import {
  useParams
} from "react-router-dom";

import {
  CalendarDays,
  Briefcase,
  Building2
} from "lucide-react";


import {
  getTraineeById,
  getTraineeProjects,
  getTraineeSkills
} from "../services/userService";

export default function
  TraineeDetailsPage() {

  const { id } = useParams();

  const [trainee, setTrainee] =
    useState<any>(null);

  const [projects, setProjects] =
    useState<any[]>([]);

  const [skills, setSkills] =
    useState<any[]>([]);

  const [loading, setLoading] =
    useState(true);

  useEffect(() => {

    loadTrainee();

  }, []);

  const loadTrainee = async () => {

    try {

      const data =
        await getTraineeById(id!);

      setTrainee(data);

      const projectData =
        await getTraineeProjects(id!);

      setProjects(projectData);

      const skillData =
        await getTraineeSkills(id!);

      setSkills(skillData);

    } catch (error) {

      console.error(error);

    } finally {

      setLoading(false);

    }

  };

  if (loading) {

    return (
      <div className="text-white text-2xl">
        Loading trainee...
      </div>
    );
  }

  const calculateDuration =
(
  startDate?: string,
  endDate?: string
) => {

  if (!startDate)
    return 0;

  const start =
    new Date(startDate);

  const end =
    endDate
      ? new Date(endDate)
      : new Date();

  const diff =
    end.getTime()
    - start.getTime();

  return Math.floor(
    diff / (
      1000 * 60 * 60 * 24
    )
  );
};

const trainingDays =
  calculateDuration(
    trainee.dateOfJoining,
    trainee.transitionStartDate
  );

const transitionDays =
  trainee.transitionStartDate
    ? calculateDuration(
        trainee.transitionStartDate,
        trainee.marketingStartDate
      )
    : 0;

const marketingDays =
  trainee.marketingStartDate
    ? calculateDuration(
        trainee.marketingStartDate
      )
    : 0;

  return (
    <div>

      {/* HEADER */}
      <div className="flex items-center justify-between mb-10">

        <div>

          <h1 className="text-5xl font-bold text-gold">
            {trainee.fullName}
          </h1>

          <p className="text-zinc-500 mt-2">
            Candidate Lifecycle Overview
          </p>

        </div>

        <div>

          {
            trainee.isPlaced ? (

              <span className="bg-green-900/30 text-green-400 px-5 py-3 rounded-full border border-green-700/30">
                Placed
              </span>

            ) : (

              <span className="bg-red-900/30 text-red-400 px-5 py-3 rounded-full border border-red-700/30">
                Unplaced
              </span>

            )
          }

        </div>

      </div>

      {/* TOP CARDS */}
      <div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-4 gap-6">

        <div className="bg-card border border-zinc-800 rounded-3xl p-6">

          <Building2
            className="text-gold"
            size={28}
          />

          <p className="text-zinc-500 mt-4">
            Department
          </p>

          <h2 className="text-2xl font-bold mt-2">
            {
              trainee.department?.name
            }
          </h2>

        </div>

        <div className="bg-card border border-zinc-800 rounded-3xl p-6">

          <CalendarDays
            className="text-gold"
            size={28}
          />

          <p className="text-zinc-500 mt-4">
            Days In System
          </p>

          <h2 className="text-2xl font-bold mt-2">

            {
              calculateDuration(
                trainee.dateOfJoining
              )
            } Days

          </h2>

        </div>

        <div className="bg-card border border-zinc-800 rounded-3xl p-6">

          <Briefcase
            className="text-gold"
            size={28}
          />

          <p className="text-zinc-500 mt-4">
            Placement Company
          </p>

          <h2 className="text-2xl font-bold mt-2">

            {
              trainee.placementCompany
              || "-"
            }

          </h2>

        </div>

        <div className="bg-card border border-zinc-800 rounded-3xl p-6">

          <Briefcase
            className="text-gold"
            size={28}
          />

          <p className="text-zinc-500 mt-4">
            Package
          </p>

          <h2 className="text-2xl font-bold mt-2">

            {
              trainee.package
                ? `$${trainee.package}`
                : "-"
            }

          </h2>

        </div>

      </div>

      {/* TIMELINE */}
<div className="bg-card border border-zinc-800 rounded-3xl p-8 mt-10">

  <h2 className="text-3xl font-bold mb-8">
    Candidate Timeline
  </h2>

  <div className="space-y-8">

    {/* JOINED */}
    <div className="flex items-start gap-5">

      <div className="w-5 h-5 rounded-full bg-gold mt-2" />

      <div>

        <h3 className="text-xl font-semibold">
          Joined Inrika
        </h3>

        <p className="text-zinc-500 mt-1">

          {
            new Date(
              trainee.dateOfJoining
            ).toLocaleDateString()
          }

          {" • "}

          <span className="text-gold font-semibold">

            {trainingDays}
            {" "}
            Days In Training

          </span>

        </p>

      </div>

    </div>

    {/* TRANSITION */}
    {
      trainee.transitionStartDate
      && (

        <div className="flex items-start gap-5">

          <div className="w-5 h-5 rounded-full bg-blue-500 mt-2" />

          <div>

            <h3 className="text-xl font-semibold">
              Transition Started
            </h3>

            <p className="text-zinc-500 mt-1">

              {
                new Date(
                  trainee.transitionStartDate
                ).toLocaleDateString()
              }

              {" • "}

              <span className="text-blue-400 font-semibold">

                {transitionDays}
                {" "}
                Days In Transition

              </span>

            </p>

          </div>

        </div>
      )
    }

    {/* MARKETING */}
    {
      trainee.marketingStartDate
      && (

        <div className="flex items-start gap-5">

          <div className="w-5 h-5 rounded-full bg-purple-500 mt-2" />

          <div>

            <h3 className="text-xl font-semibold">
              Marketing Started
            </h3>

            <p className="text-zinc-500 mt-1 flex items-center gap-3 flex-wrap">

              {
                new Date(
                  trainee.marketingStartDate
                ).toLocaleDateString()
              }

              {" • "}

              <span
                className={
                  marketingDays > 90
                  ? "text-red-500 font-bold"
                  : "text-purple-400 font-semibold"
                }
              >

                {marketingDays}
                {" "}
                Days In Marketing

              </span>

              {
                marketingDays > 90
                && (

                  <span className="bg-red-900/30 text-red-400 px-3 py-1 rounded-full text-xs border border-red-700/30">

                    Attention Needed

                  </span>
                )
              }

            </p>

          </div>

        </div>
      )
    }

    {/* PLACEMENT */}
    {
      trainee.placementDate
      && (

        <div className="flex items-start gap-5">

          <div className="w-5 h-5 rounded-full bg-green-500 mt-2" />

          <div>

            <h3 className="text-xl font-semibold">
              Successfully Placed
            </h3>

            <p className="text-zinc-500 mt-1">

              {
                new Date(
                  trainee.placementDate
                ).toLocaleDateString()
              }

            </p>

          </div>

        </div>
      )
    }

  </div>

</div>



{/* VISA STATUS */}
<div className="bg-card border border-zinc-800 rounded-3xl p-8 mt-10">

  <div className="flex items-center justify-between mb-8">

    <div>

      <h2 className="text-3xl font-bold">
        Visa Information
      </h2>

      <p className="text-zinc-500 mt-2">
        Immigration and work authorization details
      </p>

    </div>

  </div>

  {
    trainee.visaDetail ? (

      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">

        {/* VISA TYPE */}
        <div className="bg-zinc-900 border border-zinc-800 rounded-3xl p-6">

          <p className="text-zinc-500 text-sm uppercase">
            Visa Status
          </p>

          <h3 className="text-2xl font-bold text-gold mt-3">

            {
              trainee.visaDetail.visaStatus
            }

          </h3>

        </div>

        {/* START DATE */}
        <div className="bg-zinc-900 border border-zinc-800 rounded-3xl p-6">

          <p className="text-zinc-500 text-sm uppercase">
            Visa Start
          </p>

          <h3 className="text-xl font-bold mt-3">

            {
              trainee.visaDetail
                .visaStartDate
                ? new Date(
                    trainee.visaDetail
                      .visaStartDate
                  ).toLocaleDateString()
                : "-"
            }

          </h3>

        </div>

        {/* END DATE */}
        <div className="bg-zinc-900 border border-zinc-800 rounded-3xl p-6">

          <p className="text-zinc-500 text-sm uppercase">
            Visa Expiry
          </p>

          <h3 className="text-xl font-bold mt-3">

            {
              trainee.visaDetail
                .visaEndDate
                ? new Date(
                    trainee.visaDetail
                      .visaEndDate
                  ).toLocaleDateString()
                : "-"
            }

          </h3>

        </div>

      </div>

    ) : (

      <div className="text-zinc-500">
        No visa information available.
      </div>

    )
  }

</div>

{/* PROJECTS SECTION */}
<div className="bg-card border border-zinc-800 rounded-3xl p-8 mt-10">

  <div className="flex items-center justify-between mb-8">

    <div>

      <h2 className="text-3xl font-bold">
        Assigned Projects
      </h2>

      <p className="text-zinc-500 mt-2">
        Active project engagements
      </p>

    </div>

  </div>

  {
    projects.length === 0 ? (

      <div className="text-zinc-500">
        No projects assigned.
      </div>

    ) : (

      <div className="grid grid-cols-1 xl:grid-cols-2 gap-6">

        {
          projects.map((item) => (

            <div
              key={item.id}
              className="bg-zinc-900 border border-zinc-800 rounded-3xl p-6 hover:border-gold transition"
            >

              <div className="flex items-center justify-between">

                <h3 className="text-2xl font-bold text-gold">

                  {
                    item.project.name
                  }

                </h3>

                <span className="bg-green-900/30 text-green-400 px-4 py-2 rounded-full text-sm border border-green-700/30">
                  Active
                </span>

              </div>

              <p className="text-zinc-400 mt-4 leading-7">

                {
                  item.project.description
                }

              </p>

              <div className="mt-6">

                <p className="text-zinc-500 text-sm mb-2">
                  Tech Stack
                </p>

                <div className="flex flex-wrap gap-3">

                  {
                    item.project.techStack
                      .split(",")

                      .map((tech: string) => (

                        <span
                          key={tech}
                          className="bg-yellow-900/20 text-gold px-4 py-2 rounded-full text-sm border border-yellow-700/30"
                        >

                          {tech.trim()}

                        </span>
                      ))
                  }

                </div>

              </div>

              <div className="mt-8 text-sm text-zinc-500">

                Assigned On:
                {" "}

                {
                  new Date(
                    item.assignedDate
                  ).toLocaleDateString()
                }

              </div>

            </div>
          ))
        }

      </div>
    )
  }

</div>
{/* SKILLS SECTION */}
<div className="bg-card border border-zinc-800 rounded-3xl p-8 mt-10">

  <div className="flex items-center justify-between mb-8">

    <div>

      <h2 className="text-3xl font-bold">
        Skills & Expertise
      </h2>

      <p className="text-zinc-500 mt-2">
        Operational competency domains
      </p>

    </div>

  </div>

  {
    skills.length === 0 ? (

      <div className="text-zinc-500">
        No skills assigned.
      </div>

    ) : (

      <div className="flex flex-wrap gap-4">

        {
          skills.map((item) => (

            <div
              key={item.id}
              className="bg-yellow-900/20 border border-yellow-700/30 text-gold px-6 py-4 rounded-2xl hover:border-gold transition"
            >

              <div className="flex items-center gap-3">

                <div className="w-3 h-3 rounded-full bg-gold" />

                <span className="font-medium">

                  {
                    item.skillDomain.name
                  }

                </span>

              </div>

            </div>
          ))
        }

      </div>
    )
  }

</div>

    </div>
  );
}