import { useId, useState } from "react";
import "./SessionTask.css"
import "../../../../shared/styles/taskPriority.css";
import { getPriorityClassName, getPriorityLabel }
  from "../../../../shared/utils/taskPriority";

export function SessionTask() {
  const [isDescriptionOpen, setIsDescriptionOpen] = useState(false);
  const descriptionId = useId();
  const priority = getPriorityLabel(0);
  const priorityClass = getPriorityClassName(priority);

  function toggleDescription() {
    setIsDescriptionOpen((isOpen) => !isOpen);
  }

  return (
    <div className="sessionTask">
      <header className="sessionTaskHeader">
        <p className="sessionTaskId">PP-101</p>
        <p className={`taskTablePriority ${priorityClass}`}>{priority}</p>
      </header>
      <h3 className="sessionTaskTitle">Задача 1</h3>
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
            Реализовать регистрацию и вход пользователей в систему.
            Предусмотреть валидацию полей, обработку ошибок и сохранение
            авторизации.
          </p>
        </div>
        <div className="sessionTaskDetailsSection">
          <p className="sessionTaskDetailsLabel">Теги</p>
          <div className="sessionTaskTags">
            <span className="sessionTaskTag">Backend</span>
            <span className="sessionTaskTag">Auth</span>
          </div>
        </div>
        <dl className="sessionTaskMetadata">
          <div className="sessionTaskMetadataItem">
            <dt>Заявитель</dt>
            <dd>Алексей Смирнов</dd>
          </div>
          <div className="sessionTaskMetadataItem">
            <dt>Исполнитель</dt>
            <dd>Дмитрий Орлов</dd>
          </div>
          <div className="sessionTaskMetadataItem">
            <dt>Дата создания</dt>
            <dd>04.12.2026</dd>
          </div>
          <div className="sessionTaskMetadataItem">
            <dt>Дата обновления</dt>
            <dd>07.12.2026</dd>
          </div>
        </dl>
      </section>
    </div>
  )
}