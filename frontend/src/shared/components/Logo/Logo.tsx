import "./Logo.css";
import logo from "../../assets/icons/logo.svg"
import { useNavigate } from "react-router-dom";

export function Logo() {
  const navigate = useNavigate();
  return (
    <div className="logo"
      onClick={() => navigate("/")}
    >
      <img src={logo} alt="Logo" />
      <h1 className="logoTitle">GetSP</h1>
    </div>
  );
}