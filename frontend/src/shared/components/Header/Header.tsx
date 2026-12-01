import "./Header.css"
import { useNavigate } from "react-router-dom"
import { ThemeToggle } from "../ThemeToggle/ThemeToggle"
import { useAuth } from "../../auth/useAuth"
import { AuthSwitch } from "../AuthSwitch/AuthSwitch"
import { Logo } from "../Logo/Logo"
import userIcon from "../../assets/icons/user1.svg"

type HeaderProps = {
  variant?: "home" | "default" | "auth";
};

export function Header({ variant = "default" }: HeaderProps) {
  const navigate = useNavigate()
  const { status, user } = useAuth()
  const isAuthVariant = variant === "auth";
  const isHomeVariant = variant === "home";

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
          <button className="header__nav__button" onClick={() => navigate("/")}>
            Сессии
          </button>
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
            >
              {user?.username.charAt(0).toUpperCase()}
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
                <img
                  src={userIcon}
                  alt="User"
                  className="headerRegisterLoginTheme__buttonLogin__icon"
                />
                Войти
              </button>
            </>
          )
        )}
        <ThemeToggle />
      </div>
    </header>
  )
}