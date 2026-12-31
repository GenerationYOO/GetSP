import { useEffect, useState } from "react"
import "./ThemeToggle.css"
import sun from "../../assets/icons/sun.svg"
import moon from "../../assets/icons/crescent-moon.svg"


export function ThemeToggle() {
  const [isDark, setIsDark] = useState(
    () => localStorage.getItem("theme") === "dark"
  )

  useEffect(() => {
    const theme = isDark ? "dark" : "light"
    document.documentElement.dataset.theme = theme
    localStorage.setItem("theme", theme)
  }, [isDark])

  return (
    <button
      className="themeToggle"
      type="button"
      aria-label="Переключить тему"
      aria-pressed={isDark}
      onClick={() => setIsDark((value) => !value)}
    >
      <span className="themeToggle__thumb" aria-pressed={isDark} />
      <img src={sun} alt="" className="themeToggle__iconSun" />
      <img src={moon} alt="" className="themeToggle__iconMoon" />
    </button>
  )
}