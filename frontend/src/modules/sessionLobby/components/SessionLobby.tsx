import "./SessionLobby.css"
import { SessionParticipant } from "./SessionParticipant/SessionParticipant";
import { MOCK_SESSION_PARTICIPANTS } from "../mocks/sessionLobbyMocks";
import type { SessionDetailsState } from "../models/sessionDetailsState";
import { ActionButton } from "../../../shared/components/ActionButton/ActionButton";
import { SessionTask } from "./SessionTask/SessionTask";

type SessionLobbyProps = {
  navigationState: SessionDetailsState;
};

export function SessionLobby({ navigationState }: SessionLobbyProps) {
  const isCreator = navigationState.kind === "created";

  return (
    <div className="sessionLobby">
      <header className="sessionLobbyHeader">
        <h1 className="sessionLobbTitle">{navigationState.session.name}</h1>
        <p className="sessionLobbyDescription">Ожидаем подключения участников…</p>
      </header>

      <div className="sessionLobbyInfo">
        <div className="sessionLobbyInfoItem participants">
          <header className="sessionLobbyInfoItemHeader">
            <h2 className="sessionLobbyInfoItemTitle">Участники</h2>
            <p className="sessionLobbyInfoItemDescription">
              {MOCK_SESSION_PARTICIPANTS.length} / 50
            </p>
          </header>
          <span className="sessionLobbyInfoItemDevider" />
          <div className="sessionLobbyInfoItemParticipants">
            {MOCK_SESSION_PARTICIPANTS.map((participant) => (
              <SessionParticipant key={participant.name} {...participant} />
            ))}
          </div>
        </div>
        {navigationState.kind === "created" && (
          <div className="sessionLobbyInfoItem join">
            <h2 className="sessionLobbyInfoItemTitle">Приглашение в сессию</h2>
            <div className="sessionLobbyInfoItemJoin">
              <p className="sessionLobbyInfoItemDescription">Код приглашения</p>
              <h3 className="sessionLobbyInfoItemJoinCode">
                {navigationState.session.inviteCode}
              </h3>
            </div>
            {navigationState.session.qrCodeBase64 && (
              <img
                src={`data:image/png;base64,${navigationState.session.qrCodeBase64}`}
                alt="QR-код приглашения"
                width={200}
                height={200}
              />
            )}
            <ActionButton
              text="Копировать ссылку"
              className="sessionLobbyInfoItemJoinCopyButton"
              onClick={() => {
                navigator.clipboard.writeText(
                  navigationState.session.inviteLink
                );
              }}
            />
            <p className="sessionLobbyInfoItemDescription">
              Поделитесь ссылкой или QR-кодом
              с участниками команды.
            </p>
          </div>
        )}
        <div className="sessionLobbyInfoItem tasks">
          <header className="sessionLobbyInfoItemHeader">
            <h2 className="sessionLobbyInfoItemTitle">Загруженные задачи</h2>
            <p className="sessionLobbyInfoItemDescription">
              {navigationState.session.tasks?.length ?? 0}
            </p>
          </header>
          <div className="sessionLobbyInfoItemTasks">
            <SessionTask />
            <SessionTask />
          </div>
        </div>
      </div>

      {isCreator ? (
        <footer className="sessionLobbyFooter">
          <p className="sessionLobbyFooterDescription">
            Начните оценку, когда команда будет готова.
          </p>
          <ActionButton
            text="Начать оценку"
            className="sessionLobbyFooterButton create"
            onClick={() => {
              console.log("Начать сессию");
            }}
          />
        </footer>
      ) : (
        <footer className="sessionLobbyFooter">
          <p className="sessionLobbyFooterDescription">
            Покинуть лобби
          </p>
          <ActionButton
            text="Покинуть лобби"
            className="sessionLobbyFooterButton leave"
            onClick={() => {
              console.log("Начать сессию");
            }}
          />
        </footer>
      )}
    </div>
  );
}