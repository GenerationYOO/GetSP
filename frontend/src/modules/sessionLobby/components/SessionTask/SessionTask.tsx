import "./SessionTask.css"
import "../../../../shared/styles/taskPriority.css";
import { getPriorityClassName, getPriorityLabel }
  from "../../../../shared/utils/taskPriority";

export function SessionTask() {
  const priority = getPriorityLabel(0);
  const priorityClass = getPriorityClassName(priority);

  return (
    <div className="sessionTask">
      <header className="sessionTaskHeader">
        <p className="sessionTaskId">PP-101</p>
        <p className={`taskTablePriority ${priorityClass}`}>{priority}</p>
      </header>
      <h3 className="sessionTaskTitle">Задача 1</h3>
      <button className="sessionTaskDescription">
        Раскрыть описание
      </button>
    </div>
  )
}