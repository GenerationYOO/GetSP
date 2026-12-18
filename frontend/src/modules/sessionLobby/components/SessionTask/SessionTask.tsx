import { useId, useState } from "react";
import "./SessionTask.css"
import "../../../../shared/styles/taskPriority.css";
import { getPriorityClassName, getPriorityLabel }
  from "../../../../shared/utils/taskPriority";
import type { SessionTaskDto } from "../../models/sessionTask";

type SessionTaskProps = {
  task: SessionTaskDto;
};

function formatSourceDate(value?: string | null): string {
  if (!value) return "—";

  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? value : date.toLocaleDateString("ru-RU");
}

export function SessionTask({ task }: SessionTaskProps) {
  const [isDescriptionOpen, setIsDescriptionOpen] = useState(false);
  const descriptionId = useId();
  const priority = getPriorityLabel(task.priority ?? 0);
  const priorityClass = getPriorityClassName(priority);
  const tags = Array.isArray(task.tags)
    ? task.tags
    : task.tags?.split(",").map((tag) => tag.trim()).filter(Boolean) ?? [];

  function toggleDescription() {
    setIsDescriptionOpen((isOpen) => !isOpen);
  }

  return (
    <div className="sessionTask">
      <header className="sessionTaskHeader">
        <p className="sessionTaskId">{task.externalId || task.id}</p>
        <p className={`taskTablePriority ${priorityClass}`}>{priority}</p>
      </header>
      <h3 className="sessionTaskTitle">{task.title || "Без названия"}</h3>
      <footer>
        <button
          type="button"
          className="sessionTaskDescription"
          onClick={toggleDescription}
        >
          {isDescriptionOpen ? "Скрыть описание" : "Раскрыть описание"}
        </button>
        <button
          type="button"
          className={`sessionTaskToggle${isDescriptionOpen ? " isOpen" : ""}`}
          onClick={toggleDescription}
        >
          <span className="sessionTaskChevron" />
        </button>
      </footer>
      <section
        id={descriptionId}
        className="sessionTaskDetails"
        hidden={!isDescriptionOpen}
      >
        <div className="sessionTaskDetailsSection">
          <h4 className="sessionTaskDetailsTitle">Описание</h4>
          <p className="sessionTaskDescriptionText">
            {task.description || "Описание не указано."}
          </p>
        </div>
        {tags.length > 0 && (
          <div className="sessionTaskDetailsSection">
            <p className="sessionTaskDetailsLabel">Теги</p>
            <div className="sessionTaskTags">
              {tags.map((tag) => <span className="sessionTaskTag" key={tag}>{tag}</span>)}
            </div>
          </div>
        )}
        <dl className="sessionTaskMetadata">
          {task.reporter && (
            <div className="sessionTaskMetadataItem">
              <dt>Заявитель</dt>
              <dd>{task.reporter}</dd>
            </div>
          )}
          {task.assignee && (
            <div className="sessionTaskMetadataItem">
              <dt>Исполнитель</dt>
              <dd>{task.assignee}</dd>
            </div>
          )}
          <div className="sessionTaskMetadataItem">
            <dt>Дата создания</dt>
            <dd>{formatSourceDate(task.createdAtSource)}</dd>
          </div>
          <div className="sessionTaskMetadataItem">
            <dt>Дата обновления</dt>
            <dd>{formatSourceDate(task.updatedAtSource)}</dd>
          </div>
        </dl>
      </section>
    </div>
  )
}