import "./ProfileEditModal.css"
import { SurfaceCard } from "../SurfaceCard/SurfaceCard";
import { AVATAR_COLORS } from "../../constants/avatarColors";
import { useState } from "react";
import { InputForm } from "../InputForm/InputForm";
import { ActionButton } from "../ActionButton/ActionButton";

type ProfileEditModalProps = {
  onClose: () => void;
  onSave: (updatedProfile: { username: string; avatarColor: string }) => void;
  initialProfile: { username: string; avatarColor: string; email: string };
};

export function ProfileEditModal({
  onClose,
  onSave,
  initialProfile }: ProfileEditModalProps) {
  const [name, setName] = useState(initialProfile.username);
  const [avatarColor, setAvatarColor] = useState(initialProfile.avatarColor);


  return (
    <div className="profileEditModalOverlay"
      onClick={(event) => event.stopPropagation()}
    >
      <SurfaceCard className="profileEditModal">
        <header className="profileEditModalHeader">
          <div className="profileEditModalHeaderTop">
            <h2 className="profileEditModalHeaderTitle">Редактирование профиля</h2>
            <button onClick={onClose} className="profileEditModalCloseButton" aria-label="Close modal">
              ×
            </button>
          </div>
          <p className="profileEditModalDescription">Имя и аватар видны участникам сессий.</p>
        </header>

        <div className="profileEditModalBody">
          <div className="profileEditAvatarSection">
            <h3 className="profileEditModalTitle">Цвет аватара</h3>
            <div className="profileEditModalAvatar">
              <div
                className="guestModalAvatar"
                style={{ backgroundColor: avatarColor }}
              >
                {name.trim().charAt(0).toUpperCase() || "?"}
              </div>

              <div className="guestModalAvatarColors">
                {AVATAR_COLORS.map((color) => (
                  <button
                    key={color}
                    type="button"
                    aria-label={`Выбрать цвет ${color}`}
                    aria-pressed={avatarColor === color}
                    className={`avatarColor ${avatarColor === color ? "isSelected" : ""
                      }`}
                    style={{ backgroundColor: color }}
                    onClick={() => setAvatarColor(color)}
                  />
                ))}
              </div>
            </div>
          </div>
          <InputForm
            title="Отображаемое имя"
            type="text"
            placeholder="Введите имя"
            value={name}
            onChange={setName}
          />
          <div className="profileEditModalEmailSection">
            <h3 className="profileEditModalTitle">Электронная почта</h3>
            <p className="profileEditModalEmail">{initialProfile.email}</p>
            <p className="profileEditModalDescription">Почта используется для входа в аккаунт.</p>
          </div>
        </div>
        <div className="profileEditModalFooter">
          <ActionButton
            className="profileEditModalCancelButton"
            variant="outline"
            type="button"
            text="Отмена"
            onClick={onClose}
          />

          <ActionButton
            type="button"
            text="Продолжить"
            disabled={!name.trim()}
            onClick={() =>
              onSave({
                avatarColor,
                username: name.trim(),
              })
            }
          />
        </div>
      </SurfaceCard>
    </div>
  )
}