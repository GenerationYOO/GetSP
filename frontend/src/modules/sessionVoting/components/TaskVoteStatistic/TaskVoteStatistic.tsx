import "./TaskVoteStatistic.css";
import { VoteChart } from "../VoteChart/VoteChart";

export function TaskVoteStatistic() {
  return (
    <div className="sessionVotingStatisticContentWrapper">
      <span className="sessionVotingDeviderTask" />
      <div className="sessionVotingTaskDescriptionHeader">
        <h3 className="sessionVotingTaskDescriptionTitle">Статистика раунда</h3>
        <p className="sessionVotingTaskStatisticInfo">17 числовых оценок</p>
      </div>
      <div className="sessionVoteStatisticContentWrapper">
        <div className="sessionVoteStatisticContent">
          <span className="sessionVoteStatisticLabel">Мода</span>
          <span className="sessionVoteStatisticValue">5 SP</span>
        </div>
        <div className="sessionVoteStatisticContent">
          <span className="sessionVoteStatisticLabel">Медиана</span>
          <span className="sessionVoteStatisticValue">5 SP</span>
        </div>
        <div className="sessionVoteStatisticContent">
          <span className="sessionVoteStatisticLabel">Среднее</span>
          <span className="sessionVoteStatisticValue">4.4 SP</span>
        </div>
        <div className="sessionVoteStatisticContent">
          <span className="sessionVoteStatisticLabel">Минимум</span>
          <span className="sessionVoteStatisticValue">0.5 SP</span>
        </div>
        <div className="sessionVoteStatisticContent">
          <span className="sessionVoteStatisticLabel">Максимум</span>
          <span className="sessionVoteStatisticValue">13 SP</span>
        </div>
        <div className="sessionVoteStatisticContent">
          <span className="sessionVoteStatisticLabel">Размах</span>
          <span className="sessionVoteStatisticValue">12.5 SP</span>
        </div>
      </div>
      <div className="sessionVotingTaskDescriptionHeader">
        <h3 className="sessionVotingTaskDescriptionTitle">Распределение оценок</h3>
      </div>
      <div className="sessionVoteStatisticDistributionContentWrapper">
        <VoteChart votes={[
          { value: "0.5", count: 1 },
          { value: "1", count: 2 },
          { value: "2", count: 2 },
          { value: "3", count: 3 },
          { value: "5", count: 6 },
          { value: "8", count: 2 },
          { value: "13", count: 1 },
          { value: "21", count: 0 },
          { value: "34", count: 0 },
          { value: "55", count: 0 },
          { value: "89", count: 0 },
        ]} />
        <div className="sessionVoteStatisticNoVote">
          <p className="sessionVoteStatisticNoVoteLabel">Не могу оценить <span className="sessionVoteStatisticNoVoteValue">1</span></p>
          <p className="sessionVoteStatisticNoVoteLabel">Нужен перерыв <span className="sessionVoteStatisticNoVoteValue">1</span></p>
          <p className="sessionVoteStatisticNoVoteLabel">Не ответили <span className="sessionVoteStatisticNoVoteValue">0</span></p>
        </div>
      </div>
    </div >
  )
}