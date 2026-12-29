import "./TaskVoteInfo.css";
import { useState } from "react";
import { getPriorityClassName, getPriorityLabel } from "../../../../shared/utils/taskPriority";
import ReactMarkdown from "react-markdown";
import type { Task } from "../../models/VotingModels";

export function TaskVoteInfo({ task }: { task: Task | null }) {
  const [isDetailsOpen, setIsDetailsOpen] = useState(false);

  return (
    <div className="sessionVotingTaskContentWrapper">
      <span className="sessionVotingDeviderTask" />
      <div className="sessionVotingTaskDescriptionHeader">
        <h3 className="sessionVotingTaskDescriptionTitle">Описание</h3>
        <button
          onClick={() => setIsDetailsOpen(!isDetailsOpen)}
          className={`sessionVotingTaskDetailsButton ${isDetailsOpen ? "sessionVotingTaskDetailsButton--open" : ""}`}>
          {isDetailsOpen ? "Скрыть подробности" : "Раскрыть подробности"}
        </button>
      </div>
      <div className={`sessionVotingTaskContent ${isDetailsOpen ? "sessionVotingTaskContent--detailsOpen" : ""}`}>
        <div className="sessionVotingTaskDescription">
          <div className="sessionVotingTaskDescriptionText">
            <ReactMarkdown>
              {task?.description || "Описание задачи отсутствует."}
            </ReactMarkdown>
          </div>
        </div>
        <div
          className={`sessionVotingTaskDetails ${isDetailsOpen ? "sessionVotingTaskDetails--open" : ""}`}
          aria-hidden={!isDetailsOpen}
        >
          <div className="sessionVotingTaskDetailsSection">
            <h3 className="sessionVotingTaskDetailsTitle">Приоритет</h3>
            <p
              className={`sessionVotingTaskPriority ${getPriorityClassName(getPriorityLabel(task?.priority || 0))}`}>
              {getPriorityLabel(task?.priority || 0)}
            </p>
          </div>
          <div className="sessionVotingTaskDetailsSection">
            <h3 className="sessionVotingTaskDetailsTitle">Теги</h3>
            <div className="sessionVotingTaskTags">
              {task?.tags && task.tags.length > 0 ? (
                task.tags.map((tag, index) => (
                  <span key={index} className="sessionVotingTaskTag">{tag}</span>
                ))
              ) : (
                <span className="sessionVotingTaskTag">Нет тегов</span>
              )}
            </div>
          </div>
          <div className="sessionVotingTaskDetailsSection">
            <h3 className="sessionVotingTaskDetailsTitle">Заявитель</h3>
            <p
              className="sessionVotingTaskApplicant">
              {task?.reporter || "Не указан"}
            </p>
          </div>
          <div className="sessionVotingTaskDetailsSection">
            <h3 className="sessionVotingTaskDetailsTitle">Исполнитель</h3>
            <p
              className="sessionVotingTaskApplicant">
              {task?.assignee || "Не указан"}
            </p>
          </div>
        </div>
      </div>
    </div>
  )
}