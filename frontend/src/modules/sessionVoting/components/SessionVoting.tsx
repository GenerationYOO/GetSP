import "./SessionVoting.css"
import { SurfaceCard } from "../../../shared/components/SurfaceCard/SurfaceCard";
import { SessionParticipant } from "../../sessionLobby";
import { ActionButton } from "../../../shared/components/ActionButton/ActionButton";
import { AssessmentCard } from "./AssessmentCard/AssessmentCard";
import { SimilarTask } from "./SimilarTask/SimilarTask";
import { SessionTask } from "../../sessionLobby";
import type { SessionTaskDto } from "../../sessionLobby/models/sessionTask";
import { TaskVoteStatistic } from "./TaskVoteStatistic/TaskVoteStatistic";
import { TaskVoteInfo } from "./TaskVoteInfo/TaskVoteInfo";
import { InputForm } from "../../../shared/components/InputForm/InputForm";
import { useSessionVoting } from "../hooks/useSessionVoting";
import { useSessionVotingView } from "../hooks/useSessionVotingView";
import { MOCK_SESSION_VOTING } from "../models/mockData";
import type { VoteValue } from "../models/VotingModels";

const mockTask: SessionTaskDto = {
  id: "1",
  externalId: "PP-101",
  title: "Разработка авторизации",
  assignee: "Мария Волкова",
  reporter: "Алексей Смирнов",
  description: "Реализовать вход и регистрацию по электронной почте. Если пользователь открыл ссылку на голосование, после входа он должен попасть в ту же сессию, даже если за это время команда уже начала раунд.",
}


export function SessionVoting({ sessionId }: { sessionId: string }) {
  const {
    sessionVotingInfo,
    error,
    statistics,
    hubError,
    revealSecondsLeft,

    handleRevealRound,
    handleGetRoundStatistic,
    handleVote,
    handleRevoteRound,
    handleGoToNextTask,
  } = useSessionVoting(sessionId);

  const {
    selectedVote,
    statisticsOpen,
    showNextTasks,
    finalScore,
    cardScores,
    voteMessage,
    isVoteRevealed,
    selectVote,
    handleFinalScoreChange,
    handleSetShowNextTasks,
    handleToggleStatistics
  } = useSessionVotingView(sessionId);

  const isCreator = true; // Исправить после
  const isLastRound = false; // Исправить после
  function handleStatisticsClick() {
    const isOpening = !statisticsOpen;

    handleToggleStatistics();

    if (isOpening && !statistics && !import.meta.env.DEV) {
      void handleGetRoundStatistic();
    }
  }

  function handlePrimaryAction() {
    if (!isVoteRevealed) {
      void handleRevealRound();
    } else if (!isLastRound) {
      void handleGoToNextTask();
    }
  }

  async function submitVote(value: string) {
    if (import.meta.env.DEV) {
      selectVote(value);
      return;
    }

    const vote: VoteValue =
      value === "?"
        ? { specialValue: "CannotEstimate" }
        : value === "coffee"
          ? { specialValue: "NeedBreak" }
          : { value: Number(value) };

    if (await handleVote(vote)) {
      selectVote(value);
    }
  }

  const displaySessionVoting = import.meta.env.DEV
    ? MOCK_SESSION_VOTING
    : sessionVotingInfo;

  const displayedStatistics =
    statistics ?? displaySessionVoting?.statistics;


  const myVote = displaySessionVoting?.myVote;

  const displaySelectedVote = import.meta.env.DEV
    ? selectedVote
    : !myVote
      ? null
      : "specialValue" in myVote
        ? myVote.specialValue === "CannotEstimate"
          ? "?"
          : myVote.specialValue === "NeedBreak"
            ? "coffee"
            : null
        : String(myVote.value);

  if (!displaySessionVoting) {
    return <p>Ошибка загрузки данных сессии голосования.</p>;
  }

  return (
    <div className="sessionVoting">
      {(error || hubError) && (
        <div className="sessionVotingMessages">
          {error && <p role="alert">{error}</p>}
          {hubError && <p role="status">{hubError}</p>}
        </div>
      )}
      <SurfaceCard className="sessionVotingParticipants">
        <h1 className="sessionVoteTitle">Planning Poker — Sprint 12</h1>
        <header className="sessionVotingParticipantsHeader">
          <h2 className="sessionVotingParticipantsTitle">Участники</h2>
          <p className="sessionVotingParticipantsCount">{displaySessionVoting.answeredCount} / 19 ответили</p>
        </header>
        <span className="sessionVotingDevider" />
        <div className="sessionVotingParticipantsList">
          {displaySessionVoting.participants.map((participant) => (
            <SessionParticipant
              key={participant.id}
              name={participant.name}
              color={participant.avatarColor}
              isYou={false}
              isCreator={participant.role === "Creator"}
              isVoted={participant.hasAnswered}
              showVoteStatus={true}
              isVoteRevealed={isVoteRevealed}
              voteValue={participant.answer?.value}
            />
          ))}
        </div>
      </SurfaceCard>
      <div className="sessionVotingTaskCardWrapper">
        <SurfaceCard className="sessionVotingTask">
          <header className="sessionVotingTaskHeader">
            <div className="sessionVotingTaskHeaderTop">
              <div className="sessionVotingTaskInfo">
                <h2 className="sessionVotingTaskId">{displaySessionVoting.currentTask?.externalId || "Не указан ID"}</h2>
                <span className="sessionVotingDot" />
                <p className="sessionVotingTaskRound">{displaySessionVoting.round.roundNumber}</p>
              </div>
              <div className="sessionVotingTaskStatistics">
                <h3 className="sessionVotingTaskStatisticsTitle">{!statisticsOpen ? "Статистика" : "К задаче"}</h3>
                <button
                  onClick={handleStatisticsClick}
                  className="sessionVotingTaskStatisticsButton"
                  disabled={!isVoteRevealed}
                >
                  <span className={`sessionVotingStatisticsIcon 
                    ${statisticsOpen ? "sessionVotingStatisticsIcon--open" : ""}`} />
                </button>
              </div>
            </div>
            <h1 className="sessionVotingTaskTitle">{displaySessionVoting.currentTask?.title || "Не указана задача"}</h1>
          </header>
          {revealSecondsLeft !== null ? (
            <div className="sessionVotingCountdown" aria-live="assertive">
              <span className="sessionVotingCountdownNumber">{revealSecondsLeft}</span>
              <h3>Открываем карточки</h3>
              <p>{displaySessionVoting.answeredCount} участников проголосовали</p>
            </div>
          ) : statisticsOpen ? (
            displayedStatistics ? (
              <TaskVoteStatistic statistics={displayedStatistics} />
            ) : (
              <p>Статистика пока недоступна</p>
            )
          ) : (
            <TaskVoteInfo
              task={displaySessionVoting.currentTask}
            />
          )}
        </SurfaceCard>

        <div className="sessionVotingTaskCardVote">
          <header className="sessionVotingTaskCardVoteHeader">
            {!isVoteRevealed ? (
              <h3 className="sessionVotingTaskDescriptionTitle"
                style={{ color: voteMessage == "accepted" ? "var(--color-text-link)" : "#000000" }}
              >
                {voteMessage === "choose"
                  ? "Выберите оценку"
                  : voteMessage === "accepted"
                    ? "Ваша оценка принята"
                    : "Ожидаем оценки остальных участников"}
              </h3>
            ) : (
              <div>
                <InputForm
                  className="sessionVotingFinalScoreInput"
                  title="Итоговая оценка, SP"
                  type="number"
                  placeholder="Введите оценку"
                  value={finalScore}
                  onChange={event => handleFinalScoreChange(event)}
                />
              </div>
            )}
            <div>
              {isCreator && isVoteRevealed && (
                <ActionButton
                  className="sessionVotingTaskCardVoteButton"
                  text={"Переголосовать"}
                  onClick={() => void handleRevoteRound()}
                  disabled={revealSecondsLeft !== null}
                />
              )}
              {isCreator && (
                <ActionButton
                  className="sessionVotingTaskCardVoteButton"
                  text={
                    !isVoteRevealed
                      ? "Показать карточки"
                      : isLastRound
                        ? "Завершить сессию"
                        : "Сохранить и перейти к следующей задаче"
                  }
                  onClick={() => handlePrimaryAction()}
                  disabled={revealSecondsLeft !== null || isVoteRevealed && finalScore === ""}
                />
              )}
            </div>


          </header>
          <div className="sessionVotingTaskCardVoteCards">
            {cardScores.map((score) => (
              <AssessmentCard
                key={score}
                score={score}
                isSelected={displaySelectedVote === score}
                onSelect={() => void submitVote(score)}
              />
            ))}
            <AssessmentCard
              score={"?"}
              isSelected={displaySelectedVote === "?"}
              onSelect={() => void submitVote("?")}
            />
            <AssessmentCard
              coffee={true}
              isSelected={displaySelectedVote === "coffee"}
              onSelect={() => void submitVote("coffee")}
            />
          </div>
          <div className="sessionVotingTaskCardVoteFooter">
            <button
              onClick={() => handleSetShowNextTasks(!showNextTasks)}
              className={`sessionVotingTaskDetailsButton ${showNextTasks ? "sessionVotingTaskDetailsButton--open" : ""}`}>
              {showNextTasks ? "Скрыть предстоящие задачи" : "Показать предстоящие задачи"}
            </button>
          </div>
        </div>
      </div>
      <SurfaceCard className="sessionVotingSimilarTask">
        <h3 className="sessionVotingSimilarTaskTitle">Похожие задачи</h3>
        <span className="sessionVotingDevider" />
        <div className="sessionVotingParticipantsList">
          <SimilarTask
            id="PP-047"
            title="Авторизация через JWT"
            sp="5"
            description="Реализовать вход и регистрацию по электронной почте. Если пользователь открыл ссылку на голосование, после входа он должен попасть в ту же сессию, даже если за это время команда уже начала раунд."
          />
          <SimilarTask
            id="PP-047"
            title="Авторизация через JWT"
            sp="5"
            description="Реализовать вход и регистрацию по электронной почте. Если пользователь открыл ссылку на голосование, после входа он должен попасть в ту же сессию, даже если за это время команда уже начала раунд."
          />
          <SimilarTask
            id="PP-047"
            title="Авторизация через JWT"
            sp="5"
            description="Реализовать вход и регистрацию по электронной почте. Если пользователь открыл ссылку на голосование, после входа он должен попасть в ту же сессию, даже если за это время команда уже начала раунд."
          />
          <SimilarTask
            id="PP-047"
            title="Авторизация через JWT"
            sp="5"
            description="Реализовать вход и регистрацию по электронной почте. Если пользователь открыл ссылку на голосование, после входа он должен попасть в ту же сессию, даже если за это время команда уже начала раунд."
          />
          <SimilarTask
            id="PP-047"
            title="Авторизация через JWT"
            sp="5"
            description="Реализовать вход и регистрацию по электронной почте. Если пользователь открыл ссылку на голосование, после входа он должен попасть в ту же сессию, даже если за это время команда уже начала раунд."
          />
          <SimilarTask
            id="PP-047"
            title="Авторизация через JWT"
            sp="5"
            description="Реализовать вход и регистрацию по электронной почте. Если пользователь открыл ссылку на голосование, после входа он должен попасть в ту же сессию, даже если за это время команда уже начала раунд."
          />
        </div>
      </SurfaceCard>
      {showNextTasks && (
        <div className="sessionVotingNextTasks">
          <SessionTask
            task={mockTask}
            size="large"
            queuePosition={1}
          />
          <SessionTask
            task={mockTask}
            size="large"
            queuePosition={2}
          />
          <SessionTask
            task={mockTask}
            size="large"
            queuePosition={3}
          />
        </div>
      )}
    </div>
  );
}