import "./VoteChart.css";
import type { VoteDistribution } from "../../models/VotingModels";

export function VoteChart({ votes }: { votes: VoteDistribution[] }) {
  const maxCount = Math.max(...votes.map(v => v.count), 1);

  return (
    <div className="sessionVoteChart">
      {votes.map(vote => (
        <div className="sessionVoteStatisticItem" key={vote.value}>
          <div className="sessionVoteBarContainer">
            <span className="sessionVoteBarCount">
              {vote.count}
            </span>
            <div className="sessionVoteBar" style={{
              height: `${(vote.count / maxCount) * 100}%`,
            }} />
          </div>
          <span className="sessionVoteBarLabel">
            {vote.value}
          </span>
        </div>
      ))}
      <span
       className="sessionVoteChartDevider" 
      />
    </div>
  )
}