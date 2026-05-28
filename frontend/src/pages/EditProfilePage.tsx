import { useState } from "react";

export default function EditProfilePage() {

  const [formData, setFormData] =
    useState({

      fullName: "",

      email: "",

      phone: "",

      linkedIn: "",

      location: "",

      experience: "",

      previousCompany: "",

      targetRole: ""

    });

  const handleChange =
  (
    e: React.ChangeEvent<
      HTMLInputElement
    >
  ) => {

    setFormData({

      ...formData,

      [e.target.name]:
        e.target.value

    });
  };

  const handleSubmit =
  (
    e: React.FormEvent
  ) => {

    e.preventDefault();

    console.log(formData);

    alert(
      "Profile Updated Successfully"
    );
  };

  return (

    <div className="min-h-screen bg-black text-white p-8">

      <div className="max-w-5xl mx-auto">

        <div className="mb-10">

          <h1 className="text-5xl font-bold">

            Edit Profile

          </h1>

          <p className="text-zinc-500 mt-3">

            Update your professional information

          </p>

        </div>

        <form
          onSubmit={handleSubmit}
          className="space-y-8"
        >

          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">

            {/* FULL NAME */}
            <div>

              <label className="block mb-3 text-zinc-400">

                Full Name

              </label>

              <input
                type="text"
                name="fullName"
                value={formData.fullName}
                onChange={handleChange}
                className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
              />

            </div>

            {/* EMAIL */}
            <div>

              <label className="block mb-3 text-zinc-400">

                Email

              </label>

              <input
                type="email"
                name="email"
                value={formData.email}
                onChange={handleChange}
                className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
              />

            </div>

            {/* PHONE */}
            <div>

              <label className="block mb-3 text-zinc-400">

                Phone

              </label>

              <input
                type="text"
                name="phone"
                value={formData.phone}
                onChange={handleChange}
                className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
              />

            </div>

            {/* LINKEDIN */}
            <div>

              <label className="block mb-3 text-zinc-400">

                LinkedIn

              </label>

              <input
                type="text"
                name="linkedIn"
                value={formData.linkedIn}
                onChange={handleChange}
                className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
              />

            </div>

            {/* LOCATION */}
            <div>

              <label className="block mb-3 text-zinc-400">

                Location

              </label>

              <input
                type="text"
                name="location"
                value={formData.location}
                onChange={handleChange}
                className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
              />

            </div>

            {/* EXPERIENCE */}
            <div>

              <label className="block mb-3 text-zinc-400">

                Years of Experience

              </label>

              <input
                type="text"
                name="experience"
                value={formData.experience}
                onChange={handleChange}
                className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
              />

            </div>

            {/* PREVIOUS COMPANY */}
            <div>

              <label className="block mb-3 text-zinc-400">

                Previous Company

              </label>

              <input
                type="text"
                name="previousCompany"
                value={formData.previousCompany}
                onChange={handleChange}
                className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
              />

            </div>

            {/* TARGET ROLE */}
            <div>

              <label className="block mb-3 text-zinc-400">

                Target Role

              </label>

              <input
                type="text"
                name="targetRole"
                value={formData.targetRole}
                onChange={handleChange}
                className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
              />

            </div>

          </div>

          <button
            type="submit"
            className="bg-gradient-to-r from-black via-yellow-700 to-black px-8 py-4 rounded-2xl font-semibold tracking-wide hover:opacity-90 transition"
          >

            SAVE PROFILE

          </button>

        </form>

      </div>

    </div>
  );
}