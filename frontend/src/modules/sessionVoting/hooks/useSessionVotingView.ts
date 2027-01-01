import { useEffect, useRef, useState } from "react";

type VoteMessage = "choose" | "accepted" | "waiting";



export function useSessionVotingView(sessionId: string) {
  const storageKey = (sessionId: string, name: string) =>
    `getsp:session-voting:${sessionId}:${name}`;
  const [selectedVote, setSelectedVote] = useState<string | null>(null);
  const [showNextTasks, setShowNextTasks] = useState(
    () => localStorage.getItem(storageKey(sessionId, "showNextTasks")) === "true"
  );
  const [statisticsOpen, setStatisticsOpen] = useState(
    () => localStorage.getItem(storageKey(sessionId, "statisticsOpen")) === "true"
  );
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
  const [agreeScoreModalOpen, setAgreeScoreModalOpen] = useState(false);
  const [taskAddModalOpen, setTaskAddModalOpen] = useState(false);

  const [voteMessage, setVoteMessage] = useState<VoteMessage>("choose");
  const waitTimer = useRef<number | undefined>(undefined);

  useEffect(() => {
    localStorage.setItem(storageKey(sessionId, "showNextTasks"), String(showNextTasks));
  }, [sessionId, showNextTasks]);

  useEffect(() => {
    localStorage.setItem(storageKey(sessionId, "statisticsOpen"), String(statisticsOpen));
  }, [sessionId, statisticsOpen]);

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

  function handleFinalScoreChange(value: string) {
    setFinalScore(value);
  }

  function handleSetShowNextTasks(isShowNextTasks: boolean) {
    setShowNextTasks(isShowNextTasks);
  }

  function handleSetCountdown(value: number) {
    setCountdown(value);
  }
  function handleToggleStatistics() {
    setStatisticsOpen((open) => !open);
  }
  function handleToggleAgreeScoreModal() {
    setAgreeScoreModalOpen((open) => !open);
  }
  function handleOpenTaskAddModal() {
    setTaskAddModalOpen((open) => !open);
  }

  return {
    selectedVote,
    showNextTasks,
    statisticsOpen,
    isVoteRevealed,
    countdown,
    finalScore,
    cardScores,
    taskAddModalOpen,
    voteMessage,
    agreeScoreModalOpen,
    selectVote,
    handleOpenTaskAddModal,
    handleFinalScoreChange,
    handleSetShowNextTasks,
    handleToggleStatistics,
    setCountdown,
    handleToggleAgreeScoreModal,
    handleSetCountdown
  };
}