import { motion, AnimatePresence } from "framer-motion";
import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { login } from "../services/authService";

export default function LoginPage() {

  const navigate = useNavigate();

  const texts = [
    "Get In",
    "Get Placed"
  ];

  const [index, setIndex] = useState(0);

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {

    const interval = setInterval(() => {
      setIndex((prev) => (prev + 1) % texts.length);
    }, 2000);

    return () => clearInterval(interval);

  }, []);

  const handleLogin = async (
    e: React.FormEvent
  ) => {

    e.preventDefault();

    try {

      setLoading(true);
      setError("");

      const response = await login({
        email,
        password
      });

      localStorage.setItem(
        "token",
        response.token
      );

      localStorage.setItem(
        "role",
        response.role
      );


        localStorage.setItem(
        "fullName",
        response.fullName
        );

            if (
        response.role === "CEO"
        ) {

        navigate("/dashboard");

        }

        else if (
        response.role === "Mentor"
        ) {

        navigate("/mentor");

        }

        else {

        navigate("/portal");

        }

    } catch {

      setError("Invalid credentials");

    } finally {

      setLoading(false);

    }
  };

  return (
    <div className="min-h-screen flex bg-black text-white">

      {/* LEFT PANEL */}
      <div className="hidden md:flex w-1/3 bg-gradient-to-b from-black to-zinc-900 items-center justify-center relative border-r border-zinc-800">

        <div className="text-center px-10">

          <div className="w-20 h-20 rounded-2xl bg-zinc-950 border border-gold mx-auto flex items-center justify-center shadow-lg shadow-yellow-700/20">
            <span className="text-gold text-3xl font-bold">
              I
            </span>
          </div>

          <h1 className="mt-8 text-5xl font-bold text-gold tracking-wide">
            Inrika
          </h1>

          <p className="mt-4 text-zinc-400 text-lg">
            Premium Training Solutions
          </p>

          <div className="mt-4 h-10 flex justify-center items-center overflow-hidden">

            <AnimatePresence mode="wait">

              <motion.p
                key={texts[index]}
                initial={{ opacity: 0, y: 20 }}
                animate={{ opacity: 1, y: 0 }}
                exit={{ opacity: 0, y: -20 }}
                transition={{ duration: 0.5 }}
                className="text-gold tracking-[0.3em] uppercase text-sm"
              >
                {texts[index]}
              </motion.p>

            </AnimatePresence>

          </div>

          <div className="mt-16 space-y-6">

            <div className="bg-zinc-900 border border-zinc-800 rounded-2xl p-5 shadow-lg">

              <p className="text-zinc-500 text-sm uppercase">
                Success Rate
              </p>

              <h2 className="text-4xl font-bold text-gold mt-2">
                87.5%
              </h2>

            </div>

            <div className="bg-zinc-900 border border-zinc-800 rounded-2xl p-5 shadow-lg">

              <p className="text-zinc-500 text-sm uppercase">
                Elite Placements
              </p>

              <h2 className="text-4xl font-bold text-gold mt-2">
                650+
              </h2>

            </div>

          </div>

        </div>

      </div>

      {/* RIGHT PANEL */}
      <div className="flex-1 flex items-center justify-center px-6">

        <div className="w-full max-w-md">

          <h1 className="text-5xl font-bold mb-3">
            Welcome Back
          </h1>

          <p className="text-zinc-400 mb-10">
            Access your premium dashboard
          </p>

          <form
            onSubmit={handleLogin}
            className="space-y-6"
          >

            <div>

              <label className="block mb-2 text-sm text-zinc-400">
                Email Address
              </label>

              <input
                type="email"
                placeholder="admin@inrika.com"
                value={email}
                onChange={(e) =>
                  setEmail(e.target.value)
                }
                className="w-full bg-zinc-900 border border-zinc-800 rounded-xl px-4 py-4 focus:outline-none focus:border-gold"
              />

            </div>

            <div>

              <label className="block mb-2 text-sm text-zinc-400">
                Password
              </label>

              <input
                type="password"
                placeholder="Enter your password"
                value={password}
                onChange={(e) =>
                  setPassword(e.target.value)
                }
                className="w-full bg-zinc-900 border border-zinc-800 rounded-xl px-4 py-4 focus:outline-none focus:border-gold"
              />

            </div>

            {
              error && (
                <div className="text-red-500 text-sm">
                  {error}
                </div>
              )
            }

            <button
              type="submit"
              className="w-full py-4 rounded-xl bg-gradient-to-r from-black via-yellow-700 to-black text-white font-semibold tracking-wider hover:opacity-90 transition"
            >
              {loading
                ? "Signing In..."
                : "SIGN IN"}
            </button>

          </form>

          <div className="mt-10 text-center text-zinc-500 text-sm">
            Premium Executive Portal
          </div>

        </div>

      </div>

    </div>
  );
}