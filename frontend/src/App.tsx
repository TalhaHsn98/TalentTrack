import {
  BrowserRouter,
  Routes,
  Route
} from "react-router-dom";

import LoginPage from "./pages/LoginPage";

import DashboardPage
  from "./pages/DashboardPage";

import TraineeDetailsPage
from "./pages/TraineeDetailsPage";

import TraineesPage
  from "./pages/TraineesPage";

import MentorsPage
  from "./pages/MentorPage";

import DashboardLayout
  from "./layouts/DashboardLayout";

import ProtectedRoute
  from "./routes/ProtectedRoute";

  import UserPortalPage
from "./pages/UserPortalPage";

import EditProfilePage
from "./pages/EditProfilePage";

import ManageSkillsPage
from "./pages/ManageSkillsPage";
import ManageVisaPage
from "./pages/ManageVisaPage";

import ConductMockPage
from "./pages/ConductMockPage";


function App() {

  return (
    <BrowserRouter>

      <Routes>

        {/* LOGIN */}
        <Route
          path="/"
          element={<LoginPage />}
        />

        {/* PROTECTED ROUTES */}
        <Route
          path="/"
          element={
            <ProtectedRoute>
              <DashboardLayout />
            </ProtectedRoute>
          }
        >

          <Route
            path="dashboard"
            element={<DashboardPage />}
          />

          <Route
            path="trainees"
            element={<TraineesPage />}
          />

          <Route
            path="trainees/:id"
            element={<TraineeDetailsPage />}
          />

          <Route
            path="mentors"
            element={<MentorsPage />}
          />

          <Route
            path="/portal"
            element={
              <ProtectedRoute>
                <UserPortalPage />
              </ProtectedRoute>
            }
          />

          <Route
              path="/portal/profile"
              element={
                <ProtectedRoute>
                  <EditProfilePage />
                </ProtectedRoute>
              }
          />

          <Route
            path="/portal/skills"
            element={
              <ProtectedRoute>
                <ManageSkillsPage />
              </ProtectedRoute>
            }
          />

          <Route
            path="/portal/visa"
            element={
              <ProtectedRoute>
                <ManageVisaPage />
              </ProtectedRoute>
            }
          />

        </Route>

        <Route
          path="/mock"
          element={
            <ProtectedRoute>
              <ConductMockPage />
            </ProtectedRoute>
          }
        />

      </Routes>

    </BrowserRouter>
  );
}

export default App;