import {
  useEffect,
  useState
} from "react";

import {
  PieChart,
  Pie,
  Cell,
  ResponsiveContainer,
  Tooltip
} from "recharts";

import {
  getDashboardSummary,
  getDepartmentStats
} from "../services/dashboardService";

const COLORS = [
  "#D4AF37",
  "#E5C76B",
  "#8B7355"
];

export default function DashboardPage() {

  const [summary, setSummary] =
    useState<any>(null);

  const [departments, setDepartments] =
    useState<any[]>([]);

  const [loading, setLoading] =
    useState(true);

  useEffect(() => {

    loadDashboard();

  }, []);

  const loadDashboard = async () => {

    try {

      const summaryData =
        await getDashboardSummary();

      const departmentData =
        await getDepartmentStats();

      setSummary(summaryData);
      setDepartments(departmentData);

    } catch (error) {

      console.error(error);

    } finally {

      setLoading(false);

    }
  };

  if (loading) {
    return (
      <div className="text-white text-2xl">
        Loading Dashboard...
      </div>
    );
  }

  return (
    <div>

      <div className="mb-10">

        <h1 className="text-5xl font-bold text-gold">
          Executive Dashboard
        </h1>

        <p className="text-zinc-500 mt-2">
          Real-time operational analytics
        </p>

      </div>

      {/* KPI CARDS */}
      <div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-5 gap-6">

        <div className="bg-card border border-zinc-800 rounded-2xl p-6">
          <p className="text-zinc-500">
            Total Trainees
          </p>

          <h2 className="text-4xl font-bold mt-4">
            {summary.totalTrainees}
          </h2>
        </div>

        <div className="bg-card border border-zinc-800 rounded-2xl p-6">
          <p className="text-zinc-500">
            Active Mentors
          </p>

          <h2 className="text-4xl font-bold mt-4">
            {summary.totalMentors}
          </h2>
        </div>

        <div className="bg-card border border-zinc-800 rounded-2xl p-6">
          <p className="text-zinc-500">
            Placed
          </p>

          <h2 className="text-4xl font-bold mt-4 text-green-500">
            {summary.totalPlaced}
          </h2>
        </div>

        <div className="bg-card border border-zinc-800 rounded-2xl p-6">
          <p className="text-zinc-500">
            Unplaced
          </p>

          <h2 className="text-4xl font-bold mt-4 text-red-500">
            {summary.totalUnplaced}
          </h2>
        </div>

        <div className="bg-card border border-zinc-800 rounded-2xl p-6">
          <p className="text-zinc-500">
            Attendance Today
          </p>

          <h2 className="text-4xl font-bold mt-4">
            {summary.todayAttendanceCount}
          </h2>
        </div>

      </div>

      {/* CHARTS */}
      <div className="grid grid-cols-1 xl:grid-cols-2 gap-8 mt-10">

        {/* DEPARTMENT PIE */}
        <div className="bg-card border border-zinc-800 rounded-2xl p-6 h-[420px]">

          <h2 className="text-2xl font-semibold mb-6">
            Department Distribution
          </h2>

          <ResponsiveContainer width="100%" height="100%">

            <PieChart>

              <Pie
                data={departments}
                dataKey="traineeCount"
                nameKey="departmentName"
                outerRadius={130}
              >

                {
                  departments.map(
                    (_, index) => (
                      <Cell
                        key={index}
                        fill={
                          COLORS[
                            index % COLORS.length
                          ]
                        }
                      />
                    )
                  )
                }

              </Pie>

              <Tooltip />

            </PieChart>

          </ResponsiveContainer>

        </div>

        {/* RIGHT SIDE PANEL */}
        <div className="space-y-6">

          <div className="bg-card border border-zinc-800 rounded-2xl p-6">

            <h2 className="text-2xl font-semibold mb-4">
              System Insights
            </h2>

            <div className="space-y-4">

              <div className="bg-zinc-900 rounded-xl p-4 border border-zinc-800">
                <p className="text-gold font-semibold">
                  Marketing Leading
                </p>

                <p className="text-zinc-500 mt-1 text-sm">
                  Highest trainee count currently.
                </p>
              </div>

              <div className="bg-zinc-900 rounded-xl p-4 border border-zinc-800">
                <p className="text-gold font-semibold">
                  Placement Momentum
                </p>

                <p className="text-zinc-500 mt-1 text-sm">
                  20 trainees already placed.
                </p>
              </div>

              <div className="bg-zinc-900 rounded-xl p-4 border border-zinc-800">
                <p className="text-gold font-semibold">
                  Mentor Capacity Stable
                </p>

                <p className="text-zinc-500 mt-1 text-sm">
                  Each mentor managing 10 trainees.
                </p>
              </div>

            </div>

          </div>

        </div>

      </div>

    </div>
  );
}