import "./Footer.css";
import { Logo } from "../Logo/Logo";

export function Footer() {
  return (
    <footer className="footer">
      <div className="footerInfo">
        <div className="footerLogo">
          <Logo />
          <p className="footerInfoText">
            Превращаем командное обсуждение в понятные <dt /> и согласованные оценки задач.
          </p>
        </div>
        <div className="footerInfoItem">
          <h3 className="footerTitle">Помощь</h3>
          <button className="footerButton">ЧаВо</button>
          <button className="footerButton">Обратная связь</button>
        </div>
        <div className="footerInfoItem">
          <h3 className="footerTitle">О проекте</h3>
          <button className="footerButton"
            onClick={() => window.open("https://github.com/GenerationYOO/GetSP",
               "_blank", "noopener,noreferrer")}
          >
            GitHub
          </button>
          <button className="footerButton">Команда</button>
        </div>
      </div>
      <span className="footerDivider"></span>
      <p className="footerText">© 2027 GetSP. Все права защищены.</p>
    </footer>
  );
}