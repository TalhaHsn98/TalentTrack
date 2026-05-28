import api from "./api";

export const getTrainees = async () => {

  const response =
    await api.get("/user/trainees");

  return response.data;
};

export const getMentors = async () => {

  const response =
    await api.get("/user/mentors");

  return response.data;
};


export const getTraineeById =
  async (id: string) => {

  const response =
    await api.get(
      `/user/trainees/${id}`
    );

  return response.data;
};


export const getTraineeProjects =
  async (id: string) => {

  const response =
    await api.get(
      `/user/trainees/${id}/projects`
    );

  return response.data;
};

export const getTraineeSkills =
  async (id: string) => {

  const response =
    await api.get(
      `/user/trainees/${id}/skills`
    );

  return response.data;
};