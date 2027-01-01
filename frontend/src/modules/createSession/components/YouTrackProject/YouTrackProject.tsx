import "./YouTrackProject.css"
import { SurfaceCard } from "../../../../shared/components/SurfaceCard/SurfaceCard"
import { InputForm } from "../../../../shared/components/InputForm/InputForm"
import { useState } from "react";
import { ActionButton } from "../../../../shared/components/ActionButton/ActionButton";
import type { ProjectYouTrack } from "../../models/youTrack";

const MOCK_YOUTRACK_PROJECTS: ProjectYouTrack[] = [
  { id: "ZOO", name: "ZooZOO" },
  { id: "YOO", name: "YOO" },
  { id: "DEMO", name: "Демопроект" },
];

export function YouTrackProject({ onSelect }: { onSelect: () => void }) {
  const [selectedProjectKey, setSelectedProjectKey] = useState<string | null>(null);

  return (
    <div className="selectSystemGradingOverlay">
      <SurfaceCard
        className="youTrackProject"
      >
        <header className="youTrackProjectHeader">
          <h2 className="youTrackProjectTitle">Выбор проекта</h2>
          <p className="youTrackProjectDescription">Выберите проект на yoo.youtrack.cloud для импорта задач.</p>
        </header>
        <div className="youTrackProjectBody">
          <InputForm
            title="Поиск проекта"
            type="text"
            placeholder="Введите ключ проекта" />
          <div className="youTrackProjectList">
            {MOCK_YOUTRACK_PROJECTS.map((project) => (
              <YouTrackProjectItem
                key={project.id}
                projectKey={project.id}
                title={project.name}
                isSelected={selectedProjectKey === project.id}
                onClick={() => setSelectedProjectKey(project.id)}
              />
            ))}
          </div>
        </div>
        <footer className="youTrackProjectFooter">
          <ActionButton
            type="button"
            text="Назад"
            className="youTrackProjectButton"
            variant="outline"
            />
          <ActionButton 
            type="button"
            className="youTrackProjectButton"
            text="К задачам"
            onClick={onSelect}
          />
        </footer>
      </SurfaceCard>
    </div >
  )
}

type YouTrackProjectItemProps = {
  title: string;
  projectKey: string;
  isSelected: boolean;
  onClick: () => void;
};

function YouTrackProjectItem({
  title,
  projectKey,
  isSelected,
  onClick
}: YouTrackProjectItemProps) {
  return (
    <button
      type="button"
      className={`youTrackProjectItem ${isSelected ? "selected" : ""
        }`}
      onClick={onClick}
    >
      <div className="youTrackProjectItemContent">
        <span className="youTrackProjectItemKey">
          {projectKey}
        </span>

        <h3 className="youTrackProjectItemTitle">
          {title}
        </h3>
      </div>

      <span className="youTrackProjectItemIcon">
        <span />
      </span>
    </button>
  );
}