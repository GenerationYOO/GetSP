import "./TaskDeleteModal.css"
import { SurfaceCard } from "../../../../shared/components/SurfaceCard/SurfaceCard"
import type { ImportedTask } from "../../models/createSessionForm"
import { ActionButton } from "../../../../shared/components/ActionButton/ActionButton"

type TaskDeleteModalProps = {
  task: ImportedTask;
  onCancel: () => void;
  onConfirm: () => void;
};

export function TaskDeleteModal({ task, onCancel, onConfirm }: TaskDeleteModalProps) {
  return (
    <div className="taskDeleteModalOverlay"
      onClick={(event) => event.stopPropagation()}>
      <SurfaceCard className="taskDeleteModalContent">
        <header className="taskDeleteModalHeader">
          <div className="taskDeleteModalHeaderTop">
            <h2 className="taskDeleteModalTitle">Исключить задачу?</h2>
            <button onClick={onCancel} className="taskDeleteModalCloseButton" aria-label="Close modal">
              ×
            </button>
          </div>
          <span className="taskDeleteModalTaskId">{task.externalId} · {task.title}</span>
        </header>
        <div className="taskDeleteModalBody">
          <p className="taskDeleteModalMessage">
            Задача будет исключена из колоды текущей сессии.
          </p>
        </div>

        <footer className="taskDeleteModalActions">
          <ActionButton
            type="button"
            className="taskDeleteModalCancel"
            text="Отмена"
            onClick={onCancel}
          />
          <ActionButton
            type="button"
            className="taskDeleteModalConfirm"
            text="Исключить"
            onClick={onConfirm}
          />
        </footer>
      </SurfaceCard>
    </div>
  )
}