import "./Logo.css";
import logo from "../../assets/icons/logo.svg"

export function Logo() {
  return (
    <div className="logo">
      <img src={logo} alt="Logo" />
      <h1 className="logoTitle">GetSP</h1>
    </div>
  );
}