import "./TaskTable.css";
import { TaskTableRow } from "./TaskTableRow";
import type { TaskTableRowData } from "../../models/taskTable.types";

type TaskTableProps = {
  tasks: TaskTableRowData[];
  onTaskClick?: (task: TaskTableRowData) => void;
  onTaskDelete?: (task: TaskTableRowData) => void;
};

export function TaskTable({ tasks, onTaskClick, onTaskDelete }: TaskTableProps) {
  return (
    <div className="taskTableWrapper">
      <table className="taskTable">
        <colgroup>
          <col className="taskTableIdColumn" />
          <col className="taskTableTitleColumn" />
          <col className="taskTableDescriptionColumn" />
          <col className="taskTablePriorityColumn" />
          <col className="taskTableActionsColumn" />
        </colgroup>
        <thead>
          <tr className="taskTableHeader">
            <th>ID</th>
            <th>Название и теги</th>
            <th>Описание</th>
            <th>Приоритет</th>
            <th>Действия</th>
          </tr>
        </thead>
        <tbody>
          {tasks.map((task) => (
            <TaskTableRow
              key={task.id}
              task={task}
              onTaskClick={onTaskClick}
              onTaskDelete={onTaskDelete}
            />
          ))}
        </tbody>
      </table>
    </div>
  );
}