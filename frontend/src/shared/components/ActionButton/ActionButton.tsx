import "./ActionButton.css"

type ActionButtonProps = {
  text: string;
  className?: string;
  variant?: "primary" | "outline";
  onClick?: () => void;
  disabled?: boolean;
  type?: "button" | "submit" | "reset";
}

export function ActionButton({
  text,
  className = "",
  variant = "primary",
  onClick,
  disabled,
  type = "submit"
}: ActionButtonProps) {
  return (
    <button
      type={type}
      className={`actionButton ${variant === "outline" ? "actionButton--outline" : ""} ${className} ${disabled ? 'isDisabled' : ''}`}
      onClick={onClick}
      disabled={disabled}>
      {text}
    </button>
  )
}