import api from "./api";

export const getDashboardSummary = async () => {

  const response = await api.get(
    "/dashboard/summary"
  );

  return response.data;
};

export const getDepartmentStats = async () => {

  const response = await api.get(
    "/dashboard/department-stats"
  );

  return response.data;
};

export const getMentorStats = async () => {

  const response = await api.get(
    "/dashboard/mentor-stats"
  );

  return response.data;
};

export const getRecentPlacements = async () => {

  const response = await api.get(
    "/dashboard/recent-placements"
  );

  return response.data;
};