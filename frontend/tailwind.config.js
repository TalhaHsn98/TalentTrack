/** @type {import('tailwindcss').Config} */
export default {
  content: ["./index.html", "./src/**/*.{js,ts,jsx,tsx}"],
  theme: {
    extend: {
      colors: {
        background: "#0B0B0F",
        card: "#121218",
        gold: "#D4AF37",
        softGold: "#E5C76B",
        borderDark: "#2A2A2A",
      },
    },
  },
  plugins: [],
};
