/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,ts,jsx,tsx}'],
  theme: {
    extend: {
      colors: {
        brand: {
          50: '#effcf9',
          100: '#d7f7f0',
          200: '#b3eee2',
          300: '#7fe1d0',
          400: '#45cbb9',
          500: '#20b3a2',
          600: '#159487',
          700: '#11776f',
          800: '#12605b',
          900: '#124f4b',
          950: '#062f2e',
        },
      },
      boxShadow: {
        card: '0 12px 34px rgba(15, 23, 42, 0.06)',
      },
    },
  },
  plugins: [],
};
