import "./SessionVoting.css"
import { SurfaceCard } from "../../../shared/components/SurfaceCard/SurfaceCard";
import { SessionParticipant } from "../../sessionLobby";
import { useState, useRef } from "react";
import { ActionButton } from "../../../shared/components/ActionButton/ActionButton";
import { AssessmentCard } from "./AssessmentCard/AssessmentCard";
import { SimilarTask } from "./SimilarTask/SimilarTask";
import { SessionTask } from "../../sessionLobby";
import type { SessionTaskDto } from "../../sessionLobby/models/sessionTask";
import { TaskVoteStatistic } from "./TaskVoteStatistic/TaskVoteStatistic";
import { TaskVoteInfo } from "./TaskVoteInfo/TaskVoteInfo";
import { useEffect } from "react";
import { InputForm } from "../../../shared/components/InputForm/InputForm";


const mockTask: SessionTaskDto = {
  id: "1",
  externalId: "PP-101",
  title: "Разработка авторизации",
  assignee: "Мария Волкова",
  reporter: "Алексей Смирнов",
  description: "Реализовать вход и регистрацию по электронной почте. Если пользователь открыл ссылку на голосование, после входа он должен попасть в ту же сессию, даже если за это время команда уже начала раунд.",
}
type VoteMessage = "choose" | "accepted" | "waiting";

export function SessionVoting() {
  const [selectedVote, setSelectedVote] = useState<string | null>(null);
  const [showNextTasks, setShowNextTasks] = useState(false);
  const [statisticsOpen, setStatisticsOpen] = useState(false);
  const [isVoteRevealed, setIsVoteRevealed] = useState(false);
  const [countdown, setCountdown] = useState<number | null>(null);
  const [finalScore, setFinalScore] = useState("");
  const cardScores = [
    "0.5",
    "1",
    "2",
    "3",
    "5",
    "8",
    "13",
    "21",
    "34",
    "55",
    "89",
  ];
  const isCreator = true; // Replace with actual logic to determine if the user is the creator of the session
  const isLastRound = true; // Replace with actual logic to determine if this is the last round
  const [voteMessage, setVoteMessage] = useState<VoteMessage>("choose");
  const waitTimer = useRef<number | undefined>(undefined);

  useEffect(() => {
    if (countdown === null) return;

    const timer = window.setTimeout(() => {
      if (countdown === 1) {
        setCountdown(null);
        setIsVoteRevealed(true);
        setStatisticsOpen(true);
      } else {
        setCountdown(countdown - 1);
      }
    }, 1000);

    return () => window.clearTimeout(timer);
  }, [countdown]);

  function selectVote(vote: string) {
    setSelectedVote(vote);
    setVoteMessage("accepted");

    if (waitTimer.current !== undefined) {
      window.clearTimeout(waitTimer.current);
    }

    waitTimer.current = window.setTimeout(() => {
      setVoteMessage("waiting");
    }, 2000);
  }

  useEffect(() => () => {
    if (waitTimer.current !== undefined) {
      window.clearTimeout(waitTimer.current);

    }
  }, []);


  return (
    <div className="sessionVoting">
      <SurfaceCard className="sessionVotingParticipants">
        <h1 className="sessionVoteTitle">Planning Poker — Sprint 12</h1>
        <header className="sessionVotingParticipantsHeader">
          <h2 className="sessionVotingParticipantsTitle">Участники</h2>
          <p className="sessionVotingParticipantsCount">15 / 19 ответили</p>
        </header>
        <span className="sessionVotingDevider" />
        <div className="sessionVotingParticipantsList">
          <SessionParticipant
            name="Иван Иванов"
            color="#FF5733"
            isYou={true}
            isCreator={true}
            isVoted={false}
            showVoteStatus={true}
            isVoteRevealed={isVoteRevealed}
            voteValue={5}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#FF5733"
            isYou={false}
            isCreator={false}
            isVoted={false}
            showVoteStatus={true}
            isVoteRevealed={isVoteRevealed}
            voteValue={"coffee"}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#FF5733"
            isYou={false}
            isCreator={false}
            isVoted={false}
            showVoteStatus={true}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#FF5733"
            isYou={false}
            isCreator={false}
            isVoted={false}
            showVoteStatus={true}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#FF5733"
            isYou={false}
            isCreator={false}
            isVoted={false}
            showVoteStatus={true}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#FF5733"
            isYou={false}
            isCreator={false}
            isVoted={true}
            showVoteStatus={true}
            isVoteRevealed={isVoteRevealed}
            voteValue={"coffee"}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#37591a"
            isYou={false}
            isCreator={false}
            isVoted={true}
            showVoteStatus={true}
            isVoteRevealed={isVoteRevealed}
            voteValue={5}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#37591a"
            isYou={false}
            isCreator={false}
            isVoted={true}
            showVoteStatus={true}
            isVoteRevealed={isVoteRevealed}
            voteValue={89}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#37591a"
            isYou={false}
            isCreator={false}
            isVoted={true}
            showVoteStatus={true}
            isVoteRevealed={isVoteRevealed}
            voteValue={"?"}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#37591a"
            isYou={false}
            isCreator={false}
            isVoted={true}
            showVoteStatus={true}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#37591a"
            isYou={false}
            isCreator={false}
            isVoted={true}
            showVoteStatus={true}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#37591a"
            isYou={false}
            isCreator={false}
            isVoted={true}
            showVoteStatus={true}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#37591a"
            isYou={false}
            isCreator={false}
            isVoted={true}
            showVoteStatus={true}
          />
          <SessionParticipant
            name="Иван Иванов"
            color="#37591a"
            isYou={false}
            isCreator={false}
            isVoted={true}
            showVoteStatus={true}
          />

        </div>
      </SurfaceCard>
      <div className="sessionVotingTaskCardWrapper">
        <SurfaceCard className="sessionVotingTask">
          <header className="sessionVotingTaskHeader">
            <div className="sessionVotingTaskHeaderTop">
              <div className="sessionVotingTaskInfo">
                <h2 className="sessionVotingTaskId">PP-101</h2>
                <span className="sessionVotingDot" />
                <p className="sessionVotingTaskRound">Раунд 1</p>
              </div>
              <div className="sessionVotingTaskStatistics">
                <h3 className="sessionVotingTaskStatisticsTitle">{!statisticsOpen ? "Статистика" : "К задаче"}</h3>
                <button
                  onClick={() => setStatisticsOpen(!statisticsOpen)}
                  className="sessionVotingTaskStatisticsButton"
                  disabled={!isVoteRevealed}
                >
                  <span className={`sessionVotingStatisticsIcon 
                    ${statisticsOpen ? "sessionVotingStatisticsIcon--open" : ""}`} />
                </button>
              </div>
            </div>
            <h1 className="sessionVotingTaskTitle">Разработка авторизации</h1>
          </header>
          {countdown !== null ? (
            <div className="sessionVotingCountdown" aria-live="assertive">
              <span className="sessionVotingCountdownNumber">{countdown}</span>
              <h3>Открываем карточки</h3>
              <p>19 участников проголосовали</p>
            </div>
          ) : statisticsOpen ? (
            <TaskVoteStatistic />
          ) : (
            <TaskVoteInfo />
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
                  onChange={setFinalScore}
                />
              </div>
            )}
            <div>
              {isCreator && isVoteRevealed && (
                <ActionButton
                  className="sessionVotingTaskCardVoteButton"
                  text={"Переголосовать"}
                  disabled={countdown !== null || isVoteRevealed && finalScore === ""}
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
                  onClick={() => setCountdown(3)}
                  disabled={countdown !== null || isVoteRevealed && finalScore === ""}
                />
              )}
            </div>


          </header>
          <div className="sessionVotingTaskCardVoteCards">
            {cardScores.map((score) => (
              <AssessmentCard
                key={score}
                score={score}
                isSelected={selectedVote === score}
                onSelect={() => selectVote(score)}
              />
            ))}
            <AssessmentCard
              score={"?"}
              isSelected={selectedVote === "?"}
              onSelect={() => setSelectedVote("?")}
            />
            <AssessmentCard
              coffee={true}
              isSelected={selectedVote === "coffee"}
              onSelect={() => setSelectedVote("coffee")}
            />
          </div>
          <div className="sessionVotingTaskCardVoteFooter">
            <button
              onClick={() => setShowNextTasks(!showNextTasks)}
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
          />
          <SimilarTask
            id="PP-047"
            title="Авторизация через JWT"
            sp="5"
          />
          <SimilarTask
            id="PP-047"
            title="Авторизация через JWT"
            sp="5"
          />
          <SimilarTask
            id="PP-047"
            title="Авторизация через JWT"
            sp="5"
          />
          <SimilarTask
            id="PP-047"
            title="Авторизация через JWT"
            sp="5"
          />
          <SimilarTask
            id="PP-047"
            title="Авторизация через JWT"
            sp="5"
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