import "./TaskVoteStatistic.css";
import { VoteChart } from "../VoteChart/VoteChart";
import type { RoundStatistics } from "../../models/VotingModels";

interface TaskVoteStatisticProps {
  statistics: RoundStatistics;
}

export function TaskVoteStatistic({ statistics }: TaskVoteStatisticProps) {
  return (
    <div className="sessionVotingStatisticContentWrapper">
      <span className="sessionVotingDeviderTask" />
      <div className="sessionVotingTaskDescriptionHeader">
        <h3 className="sessionVotingTaskDescriptionTitle">Статистика раунда</h3>
        <p className="sessionVotingTaskStatisticInfo">{statistics.numericVotesCount} числовых оценок</p>
      </div>
      <div className="sessionVoteStatisticContentWrapper">
        <div className="sessionVoteStatisticContent">
          <span className="sessionVoteStatisticLabel">Мода</span>
          <span className="sessionVoteStatisticValue">{statistics.mode} SP</span>
        </div>
        <div className="sessionVoteStatisticContent">
          <span className="sessionVoteStatisticLabel">Медиана</span>
          <span className="sessionVoteStatisticValue">{statistics.median} SP</span>
        </div>
        <div className="sessionVoteStatisticContent">
          <span className="sessionVoteStatisticLabel">Среднее</span>
          <span className="sessionVoteStatisticValue">{statistics.average} SP</span>
        </div>
        <div className="sessionVoteStatisticContent">
          <span className="sessionVoteStatisticLabel">Минимум</span>
          <span className="sessionVoteStatisticValue">{statistics.minValue} SP</span>
        </div>
        <div className="sessionVoteStatisticContent">
          <span className="sessionVoteStatisticLabel">Максимум</span>
          <span className="sessionVoteStatisticValue">{statistics.maxValue} SP</span>
        </div>
        <div className="sessionVoteStatisticContent">
          <span className="sessionVoteStatisticLabel">Размах</span>
          <span className="sessionVoteStatisticValue">{statistics.range} SP</span>
        </div>
      </div>
      <div className="sessionVotingTaskDescriptionHeader">
        <h3 className="sessionVotingTaskDescriptionTitle">Распределение оценок</h3>
      </div>
      <div className="sessionVoteStatisticDistributionContentWrapper">
        <VoteChart votes={statistics.distribution} />
        <div className="sessionVoteStatisticNoVote">
          <p className="sessionVoteStatisticNoVoteLabel">Не могу оценить 
            <span className="sessionVoteStatisticNoVoteValue">{statistics.noAnswerCount}</span></p>
          <p className="sessionVoteStatisticNoVoteLabel">Нужен перерыв 
            <span className="sessionVoteStatisticNoVoteValue">{statistics.needBreakCount}</span></p>
          <p className="sessionVoteStatisticNoVoteLabel">Не ответили 
            <span className="sessionVoteStatisticNoVoteValue">{statistics.noAnswerCount}</span></p>
        </div>
      </div>
    </div >
  )
}