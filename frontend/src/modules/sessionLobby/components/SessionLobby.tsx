import { ActionButton } from "../../../shared/components/ActionButton/ActionButton";
import type { SessionDetailsState } from "../models/sessionDetailsState";
import { SessionParticipant } from "./SessionParticipant/SessionParticipant";
import { SessionTask } from "./SessionTask/SessionTask";
import "./SessionLobby.css";
import { useSessionLobby } from "../hooks/useSessionLobby";
import { SurfaceCard } from "../../../shared/components/SurfaceCard/SurfaceCard";

type SessionLobbyProps = {
  navigationState: SessionDetailsState;
  isMockData?: boolean;
};

export function SessionLobby({
  navigationState,
  isMockData = false,
}: SessionLobbyProps) {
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
    isCopied,
    setIsCopied,
    handleStartSession,
    handleLeaveSession,
    handleRemoveParticipant
  } = useSessionLobby(navigationState, isMockData);

  console.info("[session-role-debug] footer branch", {
    isCreator,
    button: isCreator ? "Начать оценку" : "Покинуть лобби",
  });

  return (
    <div className="sessionLobby">
      <div className="sessionLobbyInfo">
        <SurfaceCard className="sessionLobbyInfoItem participants">
          <header className="sessionLobbyHeader">
            <h1 className="sessionLobbTitle">{navigationState.session.name}</h1>
            <p className="sessionLobbyDescription">
              {isStarted ? "Сессия запущена" : "Ожидаем подключения участников…"}
            </p>
          </header>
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
        </SurfaceCard>
        <div className="sessionLobbyInfoItem join">
          <div className="sessionLobbyInfoItemJoin">
            <h2 className="sessionLobbyInfoItemTitle">Код приглашения</h2>
            <h3 className="sessionLobbyInfoItemJoinCode">
              {inviteDetails.inviteCode}
            </h3>
          </div>
          {(import.meta.env.DEV || inviteDetails.qrCodeBase64) && (
            <SurfaceCard className="sessionLobbyQrCard">
              {import.meta.env.DEV ? (
                <div className="sessionLobbyQrPlaceholder">QR-код</div>
              ) : (
                <img
                  src={`data:image/png;base64,${inviteDetails.qrCodeBase64}`}
                  alt="QR-код приглашения"
                  width={426}
                  height={426}
                />
              )}
            </SurfaceCard>
          )}
          {inviteDetails.inviteLink && (
            <ActionButton
              text={isCopied ? "Ссылка скопирована" : "Копировать ссылку"}
              type="button"
              className="sessionLobbyInfoItemJoinCopyButton"
              onClick={async () => {
                await navigator.clipboard.writeText(inviteDetails.inviteLink);
                setIsCopied(true);
                setTimeout(() => {
                  setIsCopied(false);
                }, 1000);
              }}
            />
          )}
        </div>
        <SurfaceCard className="sessionLobbyInfoItem tasks">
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
        </SurfaceCard>
      </div>

      {actionError && (
        <p className="sessionLobbyError" role="alert">{actionError}</p>
      )}
      {isCreator ? (
        <footer className="sessionLobbyFooter">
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
