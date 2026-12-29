import { useEffect, useRef, useState } from "react";

type VoteMessage = "choose" | "accepted" | "waiting";
export function useSessionVotingView() {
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

  return {
    selectedVote,
    showNextTasks,
    statisticsOpen,
    isVoteRevealed,
    countdown,
    finalScore,
    cardScores,
    isCreator,
    isLastRound,
    voteMessage,
    selectVote,
    handleFinalScoreChange,
    handleSetShowNextTasks,
    handleToggleStatistics,
    handleSetCountdown
  };
}