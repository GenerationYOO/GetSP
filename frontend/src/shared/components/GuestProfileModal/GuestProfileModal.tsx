import "./GuestProfileModal.css";
import { SurfaceCard } from "../SurfaceCard/SurfaceCard";
import { InputForm } from "../InputForm/InputForm";
import { ActionButton } from "../ActionButton/ActionButton";
import { useState } from "react";


type GuestProfileModalProps = {
  onCancel: () => void;
  onContinue: (guestProfile: { guestName: string; avatarColor: string }) => void;
  error?: string;
  onNameChange?: (name: string) => void;
};

const avatarColors = [
  "#1E7656",
  "#315EA8",
  "#6941A5",
  "#A34C73",
  "#8B5D24",
  "#475569",
];

export function GuestProfileModal({ onCancel, onContinue, error }: GuestProfileModalProps) {
  const [name, setName] = useState("");
  const [avatarColor, setAvatarColor] = useState(avatarColors[0]);

  return (
    <div className="guestModalOverlay"
      onClick={(event) => {
        if (event.target === event.currentTarget) {
          onCancel();
        }
      }}
    >
      <SurfaceCard className="guestModalCard">
        <h2 className="guestModalTitle">Представьтесь</h2>
        <p className="guestModalDescription">Имя и аватар будут видны участникам сессии.</p>
        <div className="guestModalForm">
          <InputForm
            title="Ваше имя"
            type="text"
            placeholder="Как к вам обращаться?"
            value={name}
            onChange={setName}
            error={error}
          />
          <div className="guestModalAvatarSection">
            <h3 className="guestModalAvatarTitle">Цвет аватара</h3>

            <div
              className="guestModalAvatar"
              style={{ backgroundColor: avatarColor }}
            >
              {name.trim().charAt(0).toUpperCase() || "?"}
            </div>

            <div className="guestModalAvatarColors">
              {avatarColors.map((color) => (
                <button
                  key={color}
                  type="button"
                  aria-label={`Выбрать цвет ${color}`}
                  aria-pressed={avatarColor === color}
                  className={`guestModalAvatarColor ${avatarColor === color ? "isSelected" : ""
                    }`}
                  style={{ backgroundColor: color }}
                  onClick={() => setAvatarColor(color)}
                />
              ))}
            </div>
          </div>
        </div>


        <div className="guestModalFooter">
          <ActionButton
            className="guestModalCancelButton"
            type="button"
            text="Отмена"
            onClick={onCancel}
          />

          <ActionButton
            type="button"
            text="Продолжить"
            disabled={!name.trim()}
            onClick={() =>
              onContinue({
                guestName: name.trim(),
                avatarColor,
              })
            }
          />
        </div>
      </SurfaceCard>
    </div>
  );
}