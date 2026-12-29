import { useEffect, useState } from "react";
import {
  getSessionVoting,
  getRoundStatistics,
  sendVote,
  getRoundVotes,
  revealRound,
  revoteRound,
  goToNextTask
} from "../api/Voting";
import { getApiErrorMessage } from "../../../shared/api/apiError";
import type { SessionVoting, VoteValue, RoundStatistics, RoundVotes } from "../models/VotingModels";
import { HubConnectionBuilder } from "@microsoft/signalr";
import { getAccessToken } from "../../../shared/api/authToken";
import type {
  VoteEvent,
  RoundUpdatedEvent,
  RevealCountdownStartedEvent,
  StatisticsUpdatedEvent,
  CardsRevealedEvent,
} from "../models/VotingEvents";



type ConnectionStatus =
  | "Disconnected"
  | "Connecting"
  | "Connected"
  | "Reconnecting";

export function useSessionVoting(sessionId: string) {
  const [sessionVotingInfo, setSessionVotingInfo] = useState<SessionVoting | null>(null);
  const [error, setError] = useState<string | undefined>(undefined);
  const [statisticsOpen, setStatisticsOpen] = useState(false);
  const [statistics, setStatistics] = useState<RoundStatistics | null>(null);
  const [roundVotes, setRoundVotes] = useState<RoundVotes | null>(null);


  const [connectionStatus, setConnectionStatus] = useState<ConnectionStatus>("Disconnected");
  const [hubError, setHubError] = useState<string | undefined>(undefined);
  const [revealCountdown, setRevealCountdown] =
    useState<RevealCountdownStartedEvent | null>(null);
  const [currentTime, setCurrentTime] = useState(() => Date.now());

  const revealSecondsLeft = revealCountdown
    ? Math.max(
      0,
      Math.ceil(
        (Date.parse(revealCountdown.revealAt) - currentTime) / 1000
      )
    )
    : null;

  useEffect(() => {
    if (!revealCountdown) return;

    const update = () => {
      setCurrentTime(Date.now());
    };

    update();

    const timer = window.setInterval(update, 250);

    return () => window.clearInterval(timer);
  }, [revealCountdown]);


  useEffect(() => {
    if (!sessionId) {
      return;
    }
    let isCurrent = true;

    async function loadSessionVoting() {
      try {
        if (!isCurrent) return;
        const data = await getSessionVoting(sessionId);
        setSessionVotingInfo(data);
        setError(undefined);
      }
      catch (error) {
        if (!isCurrent) return;
        const errorMessage = getApiErrorMessage(error);
        setError(errorMessage);
      }
    }
    loadSessionVoting();
    return () => {
      isCurrent = false;
    }
  }, [sessionId]);

  async function handleGetRoundStatistic() {
    if (!sessionVotingInfo) {
      return null;
    }
    try {
      setError(undefined);
      const statistics = await getRoundStatistics(sessionVotingInfo.round.id);
      setStatistics(statistics);
      return statistics;
    } catch (error) {
      setError(getApiErrorMessage(error));
      return null;
    }
  }

  const handleVote = async (vote: VoteValue): Promise<boolean> => {
    if (!sessionVotingInfo) {
      return false;
    }

    try {
      setError(undefined);

      await sendVote(sessionVotingInfo.round.id, vote);

      setSessionVotingInfo(prev => {
        if (!prev) return prev;

        return {
          ...prev,
          myVote: vote,
        };
      });
      return true;
    } catch (error) {
      setError(getApiErrorMessage(error));
      return false;
    }
  };

  async function handleGetRoundVotes(roundId: string) {
    if (!sessionVotingInfo) {
      return null;
    }
    try {
      setError(undefined);
      const votes = await getRoundVotes(roundId);
      setRoundVotes(votes);
      return votes;
    }
    catch (error) {
      setError(getApiErrorMessage(error));
      return null;
    }
  }

  async function handleRevealRound() {
    if (!sessionVotingInfo) {
      return;
    }
    try {
      setError(undefined);
      await revealRound(sessionVotingInfo.round.id);
    } catch (error) {
      setError(getApiErrorMessage(error));
      return null;
    }
  }

  async function handleRevoteRound() {
    if (!sessionVotingInfo) {
      return null;
    }
    try {
      setError(undefined);
      await revoteRound(sessionVotingInfo.currentTask.id);
    } catch (error) {
      setError(getApiErrorMessage(error));
      return null;
    }
  }

  async function handleGoToNextTask() {
    if (!sessionVotingInfo) {
      return;
    }
    try {
      setError(undefined);
      await goToNextTask(sessionVotingInfo.sessionId);

    } catch (error) {
      setError(getApiErrorMessage(error));
      return null;
    }
  }

  useEffect(() => {
    if (!sessionId) {
      return;
    }

    let isCurrent = true;

    const connection = new HubConnectionBuilder()
      .withUrl("/hubs/voting", {
        accessTokenFactory: () => {
          const accessToken = getAccessToken();
          if (!accessToken) {
            throw new Error("Нет токена авторизации для подключения к лобби.");
          }
          return accessToken;
        },
      })
      .withAutomaticReconnect()
      .build();

    async function syncSession() {
      if (!isCurrent) return;

      try {
        const sessionVoting = await getSessionVoting(sessionId);

        if (!isCurrent) return;

        setSessionVotingInfo(sessionVoting);
      }
      catch (error) {
        if (!isCurrent) return;

        setHubError(getApiErrorMessage(error));
      }
    }

    const handleVoteEvent = (event: VoteEvent) => {
      if (!isCurrent) return;

      setSessionVotingInfo((prev) => {
        if (!prev || prev.round.id !== event.roundId) {
          return prev;
        }

        return {
          ...prev,
          answeredCount: event.answeredCount,
          participantsCount: event.participantsCount,
          participants: prev.participants.map((participant) =>
            participant.id === event.participantId
              ? { ...participant, hasAnswered: event.hasAnswered }
              : participant
          ),
        };
      });
    };

    const handleRoundUpdatedEvent = (event: RoundUpdatedEvent) => {
      if (!isCurrent) return;

      setSessionVotingInfo((prev) => {
        if (!prev || prev.round.id !== event.roundId) {
          return prev;
        }

        return {
          ...prev,
          round: {
            ...prev.round,
            status: event.status
          }
        };
      });
    };

    const handleRevealCountdownStartedEvent = (event: RevealCountdownStartedEvent) => {
      if (!isCurrent) return;
      if (sessionVotingInfo?.round.id !== event.roundId) return;
      setRevealCountdown(event);
    }

    const handleCardsRevealedEvent = (event: CardsRevealedEvent) => {
      if (!isCurrent) return;
      setRevealCountdown(null);
      void handleGetRoundVotes(event.roundId);
      void syncSession();
    }

    const handleStatisticsUpdatedEvent = async (event: StatisticsUpdatedEvent) => {
      if (!isCurrent) return;

      try {
        const data = await getRoundStatistics(event.roundId);
        if (!isCurrent) return;
        setStatistics(data);
      }
      catch (error) {
        if (!isCurrent) return;
        setError(getApiErrorMessage(error));
      }

      void syncSession();
    }

    const handleNewRoundStartedEvent = () => {
      if (!isCurrent) return;

      setStatistics(null);
      setRevealCountdown(null);
      void syncSession();
    };

    const handleCurrentTaskChangedEvent = () => {
      if (!isCurrent) return;

      void syncSession();
    };

    const handleParticipantConnectionEvent = () => {
      if (!isCurrent) return;

      void syncSession();
    };

    connection.on("VoteSubmitted", handleVoteEvent);
    connection.on("VoteUpdated", handleVoteEvent);
    connection.on("RoundUpdated", handleRoundUpdatedEvent);
    connection.on("RevealCountdownStarted", handleRevealCountdownStartedEvent);
    connection.on("CardsRevealed", handleCardsRevealedEvent);
    connection.on("StatisticsUpdated", handleStatisticsUpdatedEvent);
    connection.on("NewRoundStarted", handleNewRoundStartedEvent);
    connection.on("CurrentTaskChanged", handleCurrentTaskChangedEvent);
    connection.on("ParticipantDisconnected", handleParticipantConnectionEvent);
    connection.on("ParticipantReconnected", handleParticipantConnectionEvent);

    connection.onreconnecting(() => {
      if (isCurrent) {
        setConnectionStatus("Reconnecting");
      }
    });
    connection.onreconnected(async () => {
      if (!isCurrent) return;

      setConnectionStatus("Connected");

      try {
        await connection.invoke("JoinSessionGroup", sessionId);
        await syncSession();

        if (isCurrent) {
          setConnectionStatus("Connected");
          setHubError(undefined);
        }
      } catch (error) {
        if (isCurrent) {
          setHubError(
            getApiErrorMessage(error) ??
            "Не удалось восстановить подключение к голосованию."
          );
        }
      }
    });

    connection.onclose((error) => {
      if (!isCurrent) return;

      setConnectionStatus("Disconnected");

      if (error) {
        setHubError(
          "Соединение с голосованием потеряно. Обновления временно недоступны."
        );
      }
    });

    async function startConnectionVoting() {
      try {
        setConnectionStatus("Connecting");
        await connection.start();

        if (!isCurrent) return;

        await connection.invoke("JoinSessionGroup", sessionId);

        if (isCurrent) {
          setConnectionStatus("Connected");
          setHubError(undefined);
          await syncSession();
        }
      }
      catch (error) {
        if (!isCurrent) return;

        setConnectionStatus("Disconnected");
        setHubError(
          getApiErrorMessage(error) ??
          "Не удалось подключиться к голосованию."
        );
      }
    }
    void startConnectionVoting();

    return () => {
      isCurrent = false;
      connection.stop();
    };
  }, [sessionId]);

  return {
    sessionVotingInfo,
    error,
    roundVotes,
    statistics,
    statisticsOpen,
    setStatisticsOpen,

    connectionStatus,
    hubError,
    revealCountdown,
    revealSecondsLeft,

    handleRevealRound,
    handleGetRoundStatistic,
    handleGetRoundVotes,
    handleVote,
    handleRevoteRound,
    handleGoToNextTask
  };
}