import "./JoinSessionForm.css";
import { JoinSessionInput } from "../JoinSessionInput/JoinSessionInput";
import { ActionButton } from "../../../../shared/components/ActionButton/ActionButton";
import link from "../../../../shared/assets/icons/link.svg";
import { useJoinSessionByGuest } from "../../hooks/useJoinSessionByGuest";
import { GuestProfileModal } from "../../../../shared/components/GuestProfileModal/GuestProfileModal";

export function JoinSessionForm() {
  const {
    formError,
    isSubmitting,
    formMessage,
    setFormError,
    handleGetSessionId,
    isGuestModalOpen,
    setIsGuestModalOpen,
    handleJoinClick,
    handleJoinAsGuest,
  } = useJoinSessionByGuest();


  return (
    <div className="joinSessionForm__container">
      <div className="joinSessionForm">
        <h2 className="joinSessionForm__title">Присоединиться к сессии</h2>
        <p className="joinSessionForm__description">Введите ссылку или код приглашения.</p>
        <JoinSessionInput
          placeholder="Ссылка или код"
          leftIcon={link}
          title="Ссылка или код сессии"
          type="text"
          onChange={(value) => {
            handleGetSessionId(value);
            setFormError((prevError) => ({
              ...prevError,
              sessionId: "",
            }));
          }}
          error={formError.sessionId}
        />
        <ActionButton
          text="Подключиться"
          disabled={isSubmitting}
          onClick={handleJoinClick}
        />
      </div>
      {formMessage && <p role="status">{formMessage}</p>}

      <span className="joinSessionForm__devider"></span>

      <div className="joinSessionForm__recentSessions">
        <h3 className="joinSessionForm__recentSessionsTitle">Недавние сессии</h3>
      </div>

      {isGuestModalOpen && (
        <GuestProfileModal
          error={formError.guestName}
          onCancel={() => {
            setIsGuestModalOpen(false);
          }}
          onContinue={({ guestName }) => {
            void handleJoinAsGuest(guestName);
          }}
        />
      )}

    </div >
  );
}