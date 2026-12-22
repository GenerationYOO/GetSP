import "./SessionParticipant.css";
import crownIcon from "../../../../shared/assets/icons/Crown.svg";
import urn from "../../../../shared/assets/icons/urn.svg";


type SessionParticipantProps = {
  name: string;
  color: string;
  isCreator: boolean;
  isYou: boolean;
  onRemove?: () => void;
  removeDisabled?: boolean;
  showVoteStatus?: boolean;
  isVoted?: boolean;
  voteValue?: string | number;
  isVoteRevealed?: boolean;
}

export function SessionParticipant({
  name,
  color,
  isCreator,
  isYou,
  onRemove,
  removeDisabled = false,
  showVoteStatus,
  isVoted,
  voteValue,
  isVoteRevealed = false,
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
      {onRemove ? (
        <button
          type="button"
          className="sessionParticipantRemove"
          disabled={removeDisabled}
          onClick={onRemove}
          aria-label={`Удалить участника ${name}`}
        >
          {<img src={urn} alt="Remove icon" />}
        </button>
      ) : showVoteStatus ? (
        <div
          className={`sessionParticipantVoteCard ${isVoted ? "isVoted" : "isWaiting"}`}
          role="img"
          aria-label={isVoted ? "Оценка отправлена" : "Оценка не отправлена"}
        >
          {!isVoted && (
            <svg className="sessionParticipantVoteCardOutline" viewBox="0 0 32 40" aria-hidden="true">
              <rect
                x="0.5"
                y="0.5"
                width="31"
                height="39"
                rx="8"
                fill="none"
                stroke="currentColor"
                strokeWidth="2"
                strokeDasharray="4 3"
              />
            </svg>
          )}
          {isVoted && isVoteRevealed ? (
            voteValue === "coffee" ? (
              <span className="sessionParticipantVoteCardCoffee">
                <span className="sessionParticipantVoteCardCupSteam sessionParticipantVoteCardCupSteam--1" />
                <span className="sessionParticipantVoteCardCupSteam sessionParticipantVoteCardCupSteam--2" />
                <span className="sessionParticipantVoteCardCupSteam sessionParticipantVoteCardCupSteam--3" />
                <span className="sessionParticipantVoteCardCup" />
              </span>
            ) : (
              <span className="sessionParticipantVoteCardValue">
                {voteValue}
              </span>
            )
          ) : (
            <span className="sessionParticipantVoteCardInner" />
          )}
        </div>
      ) : null
      }
    </div>
  )
}