import { useState } from "react";

export default function
ManageVisaPage() {

  const [visaData, setVisaData] =
    useState({

      visaStatus: "OPT",

      visaStartDate: "",

      visaEndDate: ""

    });

  const handleChange =
  (
    e: React.ChangeEvent<
      HTMLInputElement |
      HTMLSelectElement
    >
  ) => {

    setVisaData({

      ...visaData,

      [e.target.name]:
        e.target.value

    });
  };

  const handleSave = () => {

    console.log(visaData);

    alert(
      "Visa Information Updated"
    );
  };

  return (

    <div className="min-h-screen bg-black text-white p-8">

      <div className="max-w-4xl mx-auto">

        <div className="mb-10">

          <h1 className="text-5xl font-bold">

            Visa Information

          </h1>

          <p className="text-zinc-500 mt-3">

            Update immigration and work authorization details

          </p>

        </div>

        <div className="bg-card border border-zinc-800 rounded-3xl p-8 space-y-8">

          {/* VISA TYPE */}
          <div>

            <label className="block mb-3 text-zinc-400">

              Visa Status

            </label>

            <select
              name="visaStatus"
              value={visaData.visaStatus}
              onChange={handleChange}
              className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
            >

              <option>OPT</option>

              <option>STEM OPT</option>

              <option>H1B</option>

              <option>GC</option>

              <option>Citizen</option>

            </select>

          </div>

          {/* START DATE */}
          <div>

            <label className="block mb-3 text-zinc-400">

              Visa Start Date

            </label>

            <input
              type="date"
              name="visaStartDate"
              value={visaData.visaStartDate}
              onChange={handleChange}
              className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
            />

          </div>

          {/* END DATE */}
          <div>

            <label className="block mb-3 text-zinc-400">

              Visa Expiry Date

            </label>

            <input
              type="date"
              name="visaEndDate"
              value={visaData.visaEndDate}
              onChange={handleChange}
              className="w-full bg-zinc-900 border border-zinc-800 rounded-2xl px-5 py-4 focus:outline-none focus:border-yellow-600"
            />

          </div>

          <button
            onClick={handleSave}
            className="bg-gradient-to-r from-black via-yellow-700 to-black px-8 py-4 rounded-2xl font-semibold tracking-wide hover:opacity-90 transition"
          >

            SAVE VISA DETAILS

          </button>

        </div>

      </div>

    </div>
  );
}