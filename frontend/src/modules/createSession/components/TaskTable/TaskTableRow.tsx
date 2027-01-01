import "./TaskTableRow.css";
import "../../../../../src/shared/styles/taskPriority.css"
import "../../../../../src/shared/styles/taskPreviewActions.css"
import type { TaskTableRowData } from "../../models/taskTable.types";
import { TaskTags } from "../../../../shared/components/TaskTags/TaskTags"
import pencil from "../../../../shared/assets/icons/pencil.svg"
import urn from "../../../../shared/assets/icons/urn.svg"
import { getPriorityClassName } from "../../../../shared/utils/taskPriority";
import ReactMarkdown from "react-markdown";

type TaskTableRowProps = {
  task: TaskTableRowData;
  onTaskClick?: (task: TaskTableRowData) => void;
  onTaskDelete?: (task: TaskTableRowData) => void;
  selectable?: boolean;
  selected?: boolean;
  onTaskSelectionChange?: (taskId: string, selected: boolean) => void;
}

export function TaskTableRow({
  task,
  onTaskClick,
  onTaskDelete,
  selectable = false,
  selected = false,
  onTaskSelectionChange
}: TaskTableRowProps) {
  const priorityClassName = getPriorityClassName(task.priority);
  return (
    <tr className="taskTableRow" onClick={() => onTaskClick?.(task)}>
      <td className="taskTableId">{task.id}</td>
      <td>
        <div className="taskTableTitleAndTags">
          <p className="taskTableTitle">{task.title}</p>
          <TaskTags
            tags={task.tags}
          />
        </div>
      </td>
      <td>
        <div className="taskTableDescription">
          <ReactMarkdown>{task.description}</ReactMarkdown>
        </div>
      </td>
      <td className="taskTablePriorityCell">
        <span className={`taskTablePriority ${priorityClassName}`}>
          {task.priority}
        </span>
      </td>
      <td>
        {selectable ? (
          <label
            className="taskTableSelection"
            onClick={(event) => event.stopPropagation()}
          >
            <input
              type="checkbox"
              className="taskTableSelectionCheckbox"
              checked={selected}
              aria-label={`Выбрать задачу ${task.id}`}
              onChange={(event) =>
                onTaskSelectionChange?.(task.id, event.target.checked)
              }
            />
          </label>
        ) : (
          <div className="taskPreviewActions">
            <button className="taskPreviewActionButton">
              <img src={pencil} alt="Edit" />
            </button>
            <button
              className="taskPreviewActionButton"
              aria-label="Удалить задачу"
              onClick={(event) => {
                event.stopPropagation();
                onTaskDelete?.(task);
              }}
            >
              <img src={urn} alt="Delete" />
            </button>
          </div>
        )}
      </td>
    </tr>
  );
}