import "./Header.css"
import { NavLink, useNavigate } from "react-router-dom"
import { ThemeToggle } from "../ThemeToggle/ThemeToggle"
import { useAuth } from "../../auth/useAuth"
import { AuthSwitch } from "../AuthSwitch/AuthSwitch"
import { Logo } from "../Logo/Logo"
import { ProfileEditModal } from "../ProfileEditModal/ProfileEditModal"
import { useState } from "react"
import { updateProfile } from "../../api/authService"

type HeaderProps = {
  variant?: "home" | "default" | "auth";
};

export function Header({ variant = "default" }: HeaderProps) {
  const navigate = useNavigate()
  const { status, user } = useAuth()
  const isAuthVariant = variant === "auth";
  const isHomeVariant = variant === "home";
  const [isProfileModalOpen, setIsProfileModalOpen] = useState(false);

  return (
    <header className={`header ${isAuthVariant ? "header--auth" : ""}`}>
      <div className="header__left">
        <Logo />

        {!isHomeVariant && (
          <AuthSwitch
            text="← Главная"
            onClick={() => navigate("/")}
          />
        )}
      </div>
      {!isAuthVariant && (
        <nav className="header__nav">
          <NavLink to="/" end className={({ isActive }) =>
            `header__nav__button ${isActive ? "header__nav__button--active" : ""}`
          }>
            Сессии
          </NavLink>
          <button className="header__nav__button" onClick={() => navigate("/")}>
            История
          </button>
          <button className="header__nav__button" onClick={() => navigate("/")}>
            Команды
          </button>
        </nav>
      )}

      <div className="headerRegisterLoginTheme">
        {!isAuthVariant && (
          status === "authenticated" ? (
            <button
              className="headerRegisterLoginTheme__buttonUser"
              onClick={() => setIsProfileModalOpen(true)}
            >
              {user?.username.charAt(0).toUpperCase()} A
            </button>
          ) : (
            <>
              <button
                className="headerRegisterLoginTheme__buttonRegister"
                onClick={() => navigate("/register")}
              >
                Регистрация
              </button>

              <button
                className="headerRegisterLoginTheme__buttonLogin"
                onClick={() => navigate("/login")}
              >
                Войти
              </button>
            </>
          )
        )}
        <ThemeToggle />
        {import.meta.env.DEV && !isAuthVariant && (
          <button onClick={() => setIsProfileModalOpen(true)}>
            Открыть профиль (dev)
          </button>
        )}
      </div>
      {isProfileModalOpen && (
        <ProfileEditModal
          onClose={() => setIsProfileModalOpen(false)}
          onSave={async (updatedProfile) => {
            await updateProfile(updatedProfile);
            setIsProfileModalOpen(false);
          }}
          initialProfile={{ name: user?.username || "", 
            email: user?.email || "",
            avatarColor: user?.avatarColor || "" }}
        />
      )}
    </header>
  )
}