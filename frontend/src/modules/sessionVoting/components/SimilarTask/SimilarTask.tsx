import "./SimilarTask.css"
import { useState } from "react";
import { SurfaceCard } from "../../../../shared/components/SurfaceCard/SurfaceCard";

type SimilarTaskProps = {
  id: string;
  title: string;
  sp: string;
}

export function SimilarTask({ id, title, sp }: SimilarTaskProps) {
  const [isDetailsOpen, setIsDetailsOpen] = useState(false);


  return (
    <SurfaceCard className="similarTask">
      <p className="similarTaskId">{id}</p>
      <h3 className="similarTaskTitle">{title}</h3>
      <div className="similarTaskSpContainer">
        <p className="similarTaskSpDescription">Согласованная оценка</p>
        <span className="similarTaskSp">{sp} SP</span>
      </div>
      <button
        onClick={() => setIsDetailsOpen(!isDetailsOpen)}
        className={`sessionVotingTaskDetailsButton 
        ${isDetailsOpen ? "sessionVotingTaskDetailsButton--open" : ""} similarTaskDetailsButton`}>
        {isDetailsOpen ? "Скрыть подробности" : "Подробнее"}
      </button>
    </SurfaceCard>
  )
}