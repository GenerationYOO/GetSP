import "./SimilarTask.css"
import { useState } from "react";
import { SurfaceCard } from "../../../../shared/components/SurfaceCard/SurfaceCard";
import ReactMarkdown from "react-markdown";

type SimilarTaskProps = {
  id: string;
  title: string;
  sp: string;
  description: string;
}

export function SimilarTask({ id, title, sp, description }: SimilarTaskProps) {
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
      <section
        className={`similarTaskDetailsSection ${isDetailsOpen ? "similarTaskDetailsSection--open" : ""}`}
      >
        <div className="sessionTaskDetailsSection">
          <h4 className="sessionTaskDetailsTitle">Описание</h4>
          <div className="sessionTaskDescriptionText">
            <ReactMarkdown>
              {description || "Описание не указано."}
            </ReactMarkdown>
          </div>
        </div>
      </section>
    </SurfaceCard>
  )
}