import { ActionButton } from "../../../shared/components/ActionButton/ActionButton";
import type { SessionDetailsState } from "../models/sessionDetailsState";
import { SessionParticipant } from "./SessionParticipant/SessionParticipant";
import { SessionTask } from "./SessionTask/SessionTask";
import "./SessionLobby.css";
import { useSessionLobby } from "../hooks/useSessionLobby";

type SessionLobbyProps = {
  navigationState: SessionDetailsState;
};

export function SessionLobby({ navigationState }: SessionLobbyProps) {
  const {
    isCreator,
    participants,
    inviteDetails,
    tasks,
    tasksLoading,
    tasksError,
    sessionError,
    actionError,
    isStarting,
    isStarted,
    isLeaving,
    removingParticipantId,
    youParticipantId,
    displayedParticipantCount,
    handleStartSession,
    handleLeaveSession,
    handleRemoveParticipant
  } = useSessionLobby(navigationState);

  return (
    <div className="sessionLobby">
      <header className="sessionLobbyHeader">
        <h1 className="sessionLobbTitle">{navigationState.session.name}</h1>
        <p className="sessionLobbyDescription">
          {isStarted ? "Сессия запущена" : "Ожидаем подключения участников…"}
        </p>
      </header>

      <div className="sessionLobbyInfo">
        <div className="sessionLobbyInfoItem participants">
          <header className="sessionLobbyInfoItemHeader">
            <h2 className="sessionLobbyInfoItemTitle">Участники</h2>
            <p className="sessionLobbyInfoItemDescription">
              {displayedParticipantCount} / 50
            </p>
          </header>
          <span className="sessionLobbyInfoItemDevider" />
          {sessionError && (
            <p className="sessionLobbyError" role="alert">{sessionError}</p>
          )}
          <div className="sessionLobbyInfoItemParticipants">
            {participants.map((participant) => {
              const isYou = participant.participantId === youParticipantId;
              const isParticipantCreator =
                participant.role.toLowerCase() === "creator";

              return (
                <SessionParticipant
                  key={participant.participantId}
                  name={participant.name}
                  color={participant.avatarColor}
                  isCreator={isParticipantCreator}
                  isYou={isYou}
                  onRemove={
                    isCreator && !isYou
                      ? () => handleRemoveParticipant(participant.participantId)
                      : undefined
                  }
                  removeDisabled={
                    removingParticipantId === participant.participantId
                  }
                />
              );
            })}
          </div>
        </div>
        <div className="sessionLobbyInfoItem join">
          <h2 className="sessionLobbyInfoItemTitle">Приглашение в сессию</h2>
          <div className="sessionLobbyInfoItemJoin">
            <p className="sessionLobbyInfoItemDescription">Код приглашения</p>
            <h3 className="sessionLobbyInfoItemJoinCode">
              {inviteDetails.inviteCode}
            </h3>
          </div>
          {inviteDetails.qrCodeBase64 && (
            <img
              src={`data:image/png;base64,${inviteDetails.qrCodeBase64}`}
              alt="QR-код приглашения"
              width={200}
              height={200}
            />
          )}
          {inviteDetails.inviteLink && (
            <ActionButton
              text="Копировать ссылку"
              type="button"
              className="sessionLobbyInfoItemJoinCopyButton"
              onClick={() => {
                void navigator.clipboard.writeText(
                  inviteDetails.inviteLink
                );
              }}
            />
          )}
          <p className="sessionLobbyInfoItemDescription">
            Поделитесь ссылкой или QR-кодом с участниками команды.
          </p>
        </div>
        <div className="sessionLobbyInfoItem tasks">
          <header className="sessionLobbyInfoItemHeader">
            <h2 className="sessionLobbyInfoItemTitle">Загруженные задачи</h2>
            <p className="sessionLobbyInfoItemDescription">
              {tasksLoading ? "…" : tasks.length}
            </p>
          </header>
          {tasksError && (
            <p className="sessionLobbyError" role="alert">{tasksError}</p>
          )}
          <div className="sessionLobbyInfoItemTasks">
            {tasks.map((task) => (
              <SessionTask key={task.id} task={task} />
            ))}
            {!tasksLoading && !tasksError && tasks.length === 0 && (
              <p className="sessionLobbyEmpty">В сессии пока нет задач.</p>
            )}
          </div>
        </div>
      </div>

      {actionError && (
        <p className="sessionLobbyError" role="alert">{actionError}</p>
      )}
      {isCreator ? (
        <footer className="sessionLobbyFooter">
          <p className="sessionLobbyFooterDescription">
            {isStarted
              ? "Сессия планирования запущена."
              : "Начните оценку, когда команда будет готова."}
          </p>
          <ActionButton
            text={isStarted ? "Сессия запущена" : "Начать оценку"}
            type="button"
            className="sessionLobbyFooterButton create"
            disabled={isStarting || isStarted}
            onClick={() => void handleStartSession()}
          />
        </footer>
      ) : (
        <footer className="sessionLobbyFooter">
          <p className="sessionLobbyFooterDescription">Ожидаем начала оценки создателем.</p>
          <ActionButton
            text={isLeaving ? "Выходим…" : "Покинуть лобби"}
            type="button"
            className="sessionLobbyFooterButton leave"
            disabled={isLeaving}
            onClick={() => void handleLeaveSession()}
          />
        </footer>
      )}
    </div>
  );
}
