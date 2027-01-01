import "./SelectTaskFromYouTrack.css"
import { useMemo, useState } from "react"
import { SurfaceCard } from "../../../../shared/components/SurfaceCard/SurfaceCard"
import { InputForm } from "../../../../shared/components/InputForm/InputForm"
import { ActionButton } from "../../../../shared/components/ActionButton/ActionButton"
import type { ProjectYouTrack } from "../../models/youTrack"
import { TaskTable } from "../TaskTable/TaskTable";
import type { ImportedTask } from "../../models/createSessionForm"
import { getPriorityLabel } from "../../../../shared/utils/taskPriority"

type SelectTaskFromYouTrackProps = {
  project: ProjectYouTrack;
  tasks: ImportedTask[];
};

export function SelectTaskFromYouTrack({
  project,
  tasks
}: SelectTaskFromYouTrackProps) {
  const [searchQuery, setSearchQuery] = useState("");
  const [rangeStart, setRangeStart] = useState("");
  const [rangeEnd, setRangeEnd] = useState("");
  const [selectedTaskIds, setSelectedTaskIds] = useState<Set<string>>(new Set());

  const filteredTasks = useMemo(() => {
    const query = searchQuery.trim().toLowerCase();
    if (!query) return tasks;

    return tasks.filter((task) =>
      task.externalId.toLowerCase().includes(query) ||
      task.title.toLowerCase().includes(query) ||
      task.description.toLowerCase().includes(query) ||
      task.tags.some((tag) => tag.toLowerCase().includes(query))
    );
  }, [searchQuery, tasks]);

  function toggleTaskSelection(taskId: string, selected: boolean) {
    setSelectedTaskIds((current) => {
      const next = new Set(current);
      if (selected) {
        next.add(taskId);
      } else {
        next.delete(taskId);
      }
      return next;
    });
  }

  function selectAllVisible() {
    setSelectedTaskIds((current) => {
      const next = new Set(current);
      filteredTasks.forEach((task) => next.add(task.externalId));
      return next;
    });
  }

  function clearSelection() {
    setSelectedTaskIds(new Set());
  }

  function selectRange() {
    const normalizedStart = rangeStart.trim().toLowerCase();
    const normalizedEnd = rangeEnd.trim().toLowerCase();

    if (!normalizedStart || !normalizedEnd) return;

    const startIndex = tasks.findIndex(
      (task) => task.externalId.toLowerCase() === normalizedStart
    );
    const endIndex = tasks.findIndex(
      (task) => task.externalId.toLowerCase() === normalizedEnd
    );

    let rangeIds: string[] = [];

    if (startIndex >= 0 && endIndex >= 0) {
      const firstIndex = Math.min(startIndex, endIndex);
      const lastIndex = Math.max(startIndex, endIndex);
      rangeIds = tasks
        .slice(firstIndex, lastIndex + 1)
        .map((task) => task.externalId);
    } else {
      const parseId = (id: string) => {
        const match = id.trim().match(/^(.+?[-_\s]?)(\d+)$/);
        if (!match) return null;
        return {
          prefix: match[1].toLowerCase(),
          number: Number(match[2])
        };
      };

      const start = parseId(normalizedStart);
      const end = parseId(normalizedEnd);

      if (start && end && start.prefix === end.prefix) {
        const firstNumber = Math.min(start.number, end.number);
        const lastNumber = Math.max(start.number, end.number);

        rangeIds = tasks
          .filter((task) => {
            const parsedTask = parseId(task.externalId);
            return parsedTask &&
              parsedTask.prefix === start.prefix &&
              parsedTask.number >= firstNumber &&
              parsedTask.number <= lastNumber;
          })
          .map((task) => task.externalId);
      }
    }

    setSelectedTaskIds((current) => {
      const next = new Set(current);
      rangeIds.forEach((taskId) => next.add(taskId));
      return next;
    });
  }
  return (
    <div className="selectSystemGradingOverlay">
      <SurfaceCard className="selectTaskFromYouTrack">
        <header className="selectTaskFromYouTrackHeader">
          <h2 className="selectTaskFromYouTrackTitle">Выбор задачи</h2>
          <p className="selectTaskFromYouTrackDescription">Отметьте задачи вручную или укажите диапазон ID.</p>
        </header>
        <section className="selectTaskFromYouTrackSearchTask">
          <InputForm
            title="Поиск по задачам"
            type="text"
            placeholder="Номер или название"
            value={searchQuery}
            onChange={setSearchQuery}
          />
          <InputForm
            title="Начальный ID"
            type="text"
            placeholder="GETSP-1"
            value={rangeStart}
            onChange={setRangeStart}
          />
          <InputForm
            title="Конечный ID"
            type="text"
            placeholder="GETSP-100"
            value={rangeEnd}
            onChange={setRangeEnd}
          />
          <ActionButton
            type="button"
            text="Выбрать диапазон"
            onClick={selectRange}
            variant="outline"
            disabled={!rangeStart.trim() || !rangeEnd.trim()}
          />
        </section>
        <div className="selectTaskFromYouTrackList">
          <div className="selectTaskFromYouTrackListHeader">
            <div className="selectTaskFromYouTrackListProjectInfo">
              <span className="selectTaskFromYouTrackListProjectKey">{project.id || "ZOO"}</span>
              <span className="selectTaskFromYouTrackListProjectTitle">{project.name || "ZooZOO"}</span>
            </div>
            <div className="selectTaskFromYouTrackListProjectInfo">
              <button
                type="button"
                className="selectTaskFromYouTrackListSelectButton"
                onClick={selectAllVisible}
              >
                Выбрать все
              </button>
              <button
                type="button"
                className="selectTaskFromYouTrackListSelectButton"
                onClick={clearSelection}
              >
                Снять выбор
              </button>
            </div>
          </div>
          <div className="selectTaskFromYouTrackListBody">
            <TaskTable
              tasks={filteredTasks.map((task) => ({
                id: task.externalId,
                priority: getPriorityLabel(task.priority),
                title: task.title.slice(0, 40)
                  + (task.title.length > 40 ? "..." : ""),
                description: task.description,
                tags: task.tags
              }))}
              selectable
              selectedTaskIds={selectedTaskIds}
              onTaskSelectionChange={toggleTaskSelection}
            />
          </div>
        </div>
        <footer className="selectTaskFromYouTrackFooter">
          <ActionButton
            type="button"
            text="К проектам"
            className="selectTaskFromYouTrackFooterButton"
            variant="outline"
          />
          <div className="selectTaskFromYouTrackFooterRight">
            <p className="selectTaskFromYouTrackTaskSelecterCount">
              Выбрано задач: <span className="selectTaskFromYouTrackTaskSelecterCountValue">{selectedTaskIds.size}</span></p>
            <ActionButton
              type="button"
              className="selectTaskFromYouTrackFooterButton"
              text="К предпросмотру"
            />
          </div>
        </footer>
      </SurfaceCard>
    </div>
  )
}