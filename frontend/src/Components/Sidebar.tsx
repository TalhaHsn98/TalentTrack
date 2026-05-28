import {
  LayoutDashboard,
  Users,
  UserCog,
  CalendarCheck,
  Briefcase,
  Settings
} from "lucide-react";

import {
  useNavigate,
  useLocation
} from "react-router-dom";
const menuItems = [
  {
    name: "Dashboard",
    icon: LayoutDashboard,
    path: "/dashboard"
  },
  {
    name: "Trainees",
    icon: Users,
    path: "/trainees"
  },
  {
    name: "Mentors",
    icon: UserCog,
    path: "/mentors"
  },
  {
    name: "Attendance",
    icon: CalendarCheck,
    path: "/attendance"
  },
  {
    name: "Placements",
    icon: Briefcase,
    path: "/placements"
  },
  {
    name: "Settings",
    icon: Settings,
    path: "/settings"
  }
];

export default function Sidebar() {
    const navigate = useNavigate();

    const location = useLocation();

    const handleLogout = () => {

  localStorage.removeItem("token");
  localStorage.removeItem("role");

  navigate("/");
};
  return (
    <aside className="w-72 bg-black border-r border-zinc-800 flex flex-col">

      <div className="p-8 border-b border-zinc-800">

        <h1 className="text-3xl font-bold text-gold">
          Inrika
        </h1>

        <p className="text-zinc-500 mt-2 text-sm">
          Executive Portal
        </p>

      </div>

      <nav className="flex-1 p-4 space-y-3">

        {menuItems.map((item) => {
          const Icon = item.icon;

          return (
            <button
  key={item.name}
  onClick={() => navigate(item.path)}
  className={`w-full flex items-center gap-4 px-4 py-4 rounded-xl transition border
  ${
    location.pathname === item.path
      ? "bg-gold text-black border-gold"
      : "bg-zinc-900 hover:bg-zinc-800 border-zinc-800 text-white"
  }`}
>
<Icon
  size={20}
  className={
    location.pathname === item.path
      ? "text-black"
      : "text-gold"
  }
/>
              <span className="text-zinc-300">
                {item.name}
              </span>
            </button>
          );
        })}

      </nav>

      <div className="p-6 border-t border-zinc-800">

  <div className="bg-zinc-900 rounded-2xl p-4 border border-zinc-800">

    <p className="text-zinc-500 text-sm">
      Logged in as
    </p>

    <h2 className="text-gold font-semibold mt-1">
      CEO
    </h2>

    <button
      onClick={handleLogout}
      className="mt-4 w-full bg-red-900 hover:bg-red-800 transition py-2 rounded-lg text-sm"
    >
      Logout
    </button>

  </div>

</div>

    </aside>
  );
}