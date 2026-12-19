import "./SessionParticipant.css";
import crownIcon from "../../../../shared/assets/icons/Crown.svg";
import urn from "../../../../shared/assets/icons/Urn.svg";


type SessionParticipantProps = {
  name: string;
  color: string;
  isCreator: boolean;
  isYou: boolean;
  onRemove?: () => void;
  removeDisabled?: boolean;
}

export function SessionParticipant({
  name,
  color,
  isCreator,
  isYou,
  onRemove,
  removeDisabled = false,
}: SessionParticipantProps) {
  return (
    <div className="sessionParticipant">
      <div className="sessionParticipantInfoWrapper">
        <span className="sessionParticipantAvatar"
          style={{ backgroundColor: color }}>{name.charAt(0)}
          {isCreator &&
            <img className="sessionParticipantCrownIcon" src={crownIcon} alt="Crown icon" />}
        </span>
        <div className="sessionParticipantInfo">
          <div className="sessionParticipantNameWrapper">
            <p className="sessionParticipantName">{name}</p>
            {isYou && <p className="sessionParticipantYou">(вы)</p>}
          </div>
          <div className="sessionParticipantStatusWrapper">
            <p className="sessionParticipantStatus">В сети</p>
            {isCreator && <p className="sessionParticipantCreator">Создатель</p>}
          </div>
        </div>
      </div>
      {onRemove && (
        <button
          type="button"
          className="sessionParticipantRemove"
          disabled={removeDisabled}
          onClick={onRemove}
          aria-label={`Удалить участника ${name}`}
        >
          {<img src={urn} alt="Remove icon" />}
        </button>
      )}
    </div>
  )
}