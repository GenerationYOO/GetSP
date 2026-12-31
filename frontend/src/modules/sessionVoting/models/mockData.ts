import type { SessionVoting } from "./VotingModels";

export const MOCK_SESSION_VOTING: SessionVoting = {
  sessionId: "mock-session-id",
  currentTask: {
    id: "mock-task-id",
    externalId: "PP-101",
    title: "Разработка авторизации",
    description: "Реализовать вход и регистрацию по электронной почте.",
    priority: 2,
    tags: ["Backend", "Auth"],
    reporter: "Алексей Смирнов",
    assignee: "Мария Волкова",
  },
  participants: [
    {
      id: "creator-1",
      name: "Иван Иванов",
      avatarColor: "#FF5733",
      role: "Creator",
      hasAnswered: true,
      answer: { value: 5 },
    },
    {
      id: "participant-1",
      name: "Мария Волкова",
      avatarColor: "#37591A",
      role: "Participant",
      hasAnswered: true,
      answer: { value: 8 },
    },
    {
      id: "participant-2",
      name: "Алексей Смирнов",
      avatarColor: "#4A90E2",
      role: "Participant",
      hasAnswered: false,
      answer: null,
    },
    {
      id: "participant-3",
      name: "Анна Петрова",
      avatarColor: "#9B59B6",
      role: "Participant",
      hasAnswered: false,
      answer: null,
    },
  ],
  round: {
    id: "mock-round-id",
    roundNumber: 1,
    status: "Voting",
  },
  answeredCount: 2,
  participantsCount: 4,
  myVote: null,
  statistics: {
    roundId: "mock-round-id",
    mode: null,
    median: 6.5,
    average: 6.5,
    minValue: 5,
    maxValue: 8,
    range: 3,
    numericVotesCount: 2,
    cannotEstimateCount: 0,
    needBreakCount: 0,
    noAnswerCount: 2,
    distribution: [
      { value: 5, count: 1 },
      { value: 8, count: 1 },
    ],
  },
  currentTaskNumber: 1,
  totalTasksCount: 5,
  myRole: "Creator",
  upcomingTasks: [
    {
      id: "1",
      externalId: "PP-101",
      title: "Разработка авторизации",
      assignee: "Мария Волкова",
      reporter: "Алексей Смирнов",
      description: "Реализовать вход и регистрацию по электронной почте. Если пользователь открыл ссылку на голосование, после входа он должен попасть в ту же сессию, даже если за это время команда уже начала раунд.",
    },
    {
      id: "2",
      externalId: "PP-102",
      title: "Разработка авторизации",
      assignee: "Мария Волкова",
      reporter: "Алексей Смирнов",
      description: "Реализовать вход и регистрацию по электронной почте. Если пользователь открыл ссылку на голосование, после входа он должен попасть в ту же сессию, даже если за это время команда уже начала раунд.",
    },
    {
      id: "3",
      externalId: "PP-103",
      title: "Разработка авторизации",
      assignee: "Мария Волкова",
      reporter: "Алексей Смирнов",
      description: "Реализовать вход и регистрацию по электронной почте. Если пользователь открыл ссылку на голосование, после входа он должен попасть в ту же сессию, даже если за это время команда уже начала раунд.",
    }
  ]
};

