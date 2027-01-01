import "./TaskPreviewWorkspace.css";
import { TaskPreviewBlock } from "../TaskPreviewBlock/TaskPreviewBlock";
import { TaskTable } from "../TaskTable/TaskTable";
import { ActionButton } from "../../../../shared/components/ActionButton/ActionButton";
import { getPriorityLabel } from "../../../../shared/utils/taskPriority";
import { TaskEditModal } from "../TaskEditModal/TaskEditModal";
import { useTaskPreview } from "../../hooks/useTaskPreview";
import { TaskDeleteModal } from "../TaskDeleteModal/TaskDeleteModal";
import { SelectSystemGrading } from "../SelectSystemGrading/SelectSystemGrading";
import { YouTrackProject } from "../YouTrackProject/YouTrackProject";
import { SelectTaskFromYouTrack } from "../SelectTaskFromYouTrack/SelectTaskFromYouTrack";
import type { ProjectYouTrack } from "../../models/youTrack";

export function TaskPreviewWorkspace() {
  const {
    viewMode,
    state,
    data,
    formError,
    sessionName,
    selectedTask,
    isSelectSystemGrading,
    taskToDelete,
    isYouTrackImport,
    isSelectTaskYouTrack,
    handleSelectTaskYouTrack,
    cancelDelete,
    requestDelete,
    confirmDelete,
    switchViewMode,
    handleSelectSystemGrading,
    openTask,
    closeTask,
    saveTask,
    goBack,
    handleCreateSession
  } = useTaskPreview();

  if (state === null) {
    return (
      <p>Данные предпросмотра задач недоступны</p>
    )
  }

  if (isSelectSystemGrading) {
    return <SelectSystemGrading
      taskCount={data.tasks.length}
      onSelect={handleSelectSystemGrading} 
      />;
  }

  if(isYouTrackImport) {
    return (
      <YouTrackProject onSelect={handleSelectTaskYouTrack} />
    )
  }

  const project: ProjectYouTrack = {
    id: "ZOO",
    name: "ZooZOO"
  };

  if(isSelectTaskYouTrack) {
    return (
      <SelectTaskFromYouTrack
        project={project}
        tasks={data.tasks}
      />
    )
  }

  return (
    <div className="taskPreviewWorkspace">
      <header className="taskPreviewHeader">
        <div className="taskPreviewHeaderTop">
          <div className="taskPreviewHeaderLeft">
            <p className="taskPreviewHeaderSubtitle">Создание сессии / Шаг 2</p>
            <h3 className="taskPreviewHeaderTitleMain">Предпросмотр задач</h3>
            <p className="taskPreviewHeaderTitleSub">{state?.sessionName}</p>
          </div>
          <div className="taskPreviewHeaderRight">
            <p className="taskPreviewHeaderSubtitle">Источник задач</p>
            <p className="taskPreviewHeaderSource">{state?.importSource === "file" ? "Файл" : "YouTrack"}</p>
          </div>
        </div>
        <div className="taskPreviewHeaderBottom">
          <h3 className="taskPreviewHeaderTaskCountText">
            Загружено задач: {data.tasks.length}
          </h3>
          <div className="taskPreviewSwitcherButtons">
            <ActionButton
              type="button"
              className={`taskPreviewSwitcherButton
                 ${viewMode === "cards" ? "isActive" : "isInactive"}`}
              text="Карточки"
              onClick={() => switchViewMode("cards")}
            />
            <ActionButton
              type="button"
              className={`taskPreviewSwitcherButton 
                ${viewMode === "table" ? "isActive" : "isInactive"}`}
              text="Таблица"
              onClick={() => switchViewMode("table")}
            />
          </div>
        </div>
      </header>
      <div className=
        {`taskPreviewContent ${viewMode === "cards"
          ? "taskPreviewContentCards" : "taskPreviewContentTable"}`}>
        {viewMode === "cards" ? (
          <div className="cards">
            {data.tasks.map((task) => (
              <TaskPreviewBlock
                key={task.externalId}
                onClick={() => openTask(task)}
                id={task.externalId}
                priority={getPriorityLabel(task.priority)}
                title={task.title.slice(0, 40)
                  + (task.title.length > 40 ? "..." : "")}
                description={task.description}
                tags={task.tags}
                onDelete={() => requestDelete(task)}
              />
            ))}
          </div>
        ) : (
          <TaskTable
            tasks={data.tasks.map((task) => ({
              id: task.externalId,
              priority: getPriorityLabel(task.priority),
              title: task.title.slice(0, 40)
                + (task.title.length > 40 ? "..." : ""),
              description: task.description,
              tags: task.tags
            }))}
            onTaskClick={(task) => {
              const originalTask = data.tasks.find((item) =>
                item.externalId === task.id
              );

              if (originalTask) {
                openTask(originalTask);
              }
            }}
            onTaskDelete={(row) => {
              const task = data.tasks.find((item) => item.externalId === row.id);
              if (task) requestDelete(task);
            }}
          />
        )}

      </div>
      <footer className="taskPreviewFooter">
        <ActionButton
          type="button"
          className="taskPreviewFooterBackButton"
          variant="outline"
          text="Назад"
          onClick={() => goBack()}
        />
        <ActionButton
          type="button"
          className="taskPreviewFooterStartButton"
          text="Начать сессию"
          onClick={() => handleCreateSession(sessionName)}
        />
      </footer>
      {formError && (
        <p className="taskPreviewError" role="alert">
          {formError}
        </p>
      )}
      {selectedTask && (
        <TaskEditModal
          task={selectedTask}
          onClose={() => closeTask()}
          onSave={(updatedTask) => saveTask(updatedTask)}
        />
      )}

      {taskToDelete && (
        <TaskDeleteModal
          task={taskToDelete}
          onCancel={cancelDelete}
          onConfirm={confirmDelete}
        />
      )}
    </div>
  );
}