import {
  useEffect,
  useState
} from "react";

import {
  Search
} from "lucide-react";

import {
  useNavigate
} from "react-router-dom";

import {
  getTrainees
} from "../services/userService";

export default function TraineesPage() {

  const navigate = useNavigate();

  const [trainees, setTrainees] =
    useState<any[]>([]);

  const [filteredTrainees,
    setFilteredTrainees] =
    useState<any[]>([]);

  const [loading, setLoading] =
    useState(true);

  const [search, setSearch] =
    useState("");

  const [departmentFilter,
    setDepartmentFilter] =
    useState("All");

  useEffect(() => {

    loadTrainees();

  }, []);

  useEffect(() => {

    const filtered =
      trainees.filter((trainee) => {

        const matchesSearch =
          trainee.fullName
            .toLowerCase()
            .includes(
              search.toLowerCase()
            );

        const matchesDepartment =
          departmentFilter === "All"
          ||
          trainee.department?.name
            === departmentFilter;

        return (
          matchesSearch
          &&
          matchesDepartment
        );
      });

    setFilteredTrainees(filtered);

  }, [
    search,
    trainees,
    departmentFilter
  ]);

  const loadTrainees = async () => {

    try {

      const data =
        await getTrainees();

      setTrainees(data);
      setFilteredTrainees(data);

    } catch (error) {

      console.error(error);

    } finally {

      setLoading(false);

    }
  };

  if (loading) {

    return (
      <div className="text-white text-2xl">
        Loading trainees...
      </div>
    );
  }

  return (
    <div>

      {/* HEADER */}
      <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4 mb-10">

        <div>

          <h1 className="text-5xl font-bold text-gold">
            Trainees
          </h1>

          <p className="text-zinc-500 mt-2">
            Manage trainee workforce
          </p>

        </div>

        {/* SEARCH + FILTER */}
        <div className="flex flex-col md:flex-row gap-4 w-full md:w-auto">

          {/* SEARCH */}
          <div className="relative w-full md:w-96">

            <Search
              className="absolute left-4 top-4 text-zinc-500"
              size={18}
            />

            <input
              type="text"
              placeholder="Search trainees..."
              value={search}
              onChange={(e) =>
                setSearch(e.target.value)
              }
              className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl py-4 pl-12 pr-4 text-white focus:outline-none focus:border-gold"
            />

          </div>

          {/* FILTER */}
          <select
            value={departmentFilter}
            onChange={(e) =>
              setDepartmentFilter(
                e.target.value
              )
            }
            className="bg-zinc-900 border border-zinc-800 rounded-2xl px-4 py-4 text-white focus:outline-none focus:border-gold"
          >

            <option value="All">
              All Departments
            </option>

            <option value="Training">
              Training
            </option>

            <option value="Transition">
              Transition
            </option>

            <option value="Marketing">
              Marketing
            </option>

          </select>

        </div>

      </div>

      {/* TABLE */}
      <div className="bg-card border border-zinc-800 rounded-3xl overflow-hidden">

        <div className="overflow-x-auto">

          <table className="w-full">

            <thead className="bg-zinc-900">

              <tr className="text-left">

                <th className="p-6 text-zinc-400 font-medium">
                  Name
                </th>

                <th className="p-6 text-zinc-400 font-medium">
                  Email
                </th>

                <th className="p-6 text-zinc-400 font-medium">
                  Department
                </th>

                <th className="p-6 text-zinc-400 font-medium">
                  Status
                </th>

                <th className="p-6 text-zinc-400 font-medium">
                  Company
                </th>

              </tr>

            </thead>

            <tbody>

              {
                filteredTrainees.map(
                  (trainee) => (

                    <tr
                      key={trainee.id}
                      onClick={() =>
                        navigate(
                          `/trainees/${trainee.id}`
                        )
                      }
                      className="border-t border-zinc-800 hover:bg-zinc-900/40 transition cursor-pointer"
                    >

                      <td className="p-6 font-medium text-gold hover:underline">
                        {trainee.fullName}
                      </td>

                      <td className="p-6 text-zinc-400">
                        {trainee.email}
                      </td>

                      <td className="p-6">

                        <span className="bg-yellow-900/30 text-gold px-4 py-2 rounded-full text-sm border border-yellow-700/30">

                          {
                            trainee.department?.name
                          }

                        </span>

                      </td>

                      <td className="p-6">

                        {
                          trainee.isPlaced ? (

                            <span className="bg-green-900/30 text-green-400 px-4 py-2 rounded-full text-sm border border-green-700/30">
                              Placed
                            </span>

                          ) : (

                            <span className="bg-red-900/30 text-red-400 px-4 py-2 rounded-full text-sm border border-red-700/30">
                              Unplaced
                            </span>

                          )
                        }

                      </td>

                      <td className="p-6 text-zinc-400">

                        {
                          trainee.placementCompany
                          || "-"
                        }

                      </td>

                    </tr>
                  )
                )
              }

            </tbody>

          </table>

        </div>

      </div>

    </div>
  );
}