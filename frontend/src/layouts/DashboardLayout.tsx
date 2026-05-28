import { Outlet } from "react-router-dom";
import Sidebar from "../Components/Sidebar";

export default function DashboardLayout() {
  return (
    <div className="min-h-screen bg-background text-white flex">

      <Sidebar />

      <main className="flex-1 p-6 overflow-auto">
        <Outlet />
      </main>
      

    </div>

    
  );
}