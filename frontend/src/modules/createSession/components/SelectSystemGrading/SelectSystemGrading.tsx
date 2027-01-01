import "./SelectSystemGrading.css"
import { SurfaceCard } from "../../../../shared/components/SurfaceCard/SurfaceCard";
import { ActionButton } from "../../../../shared/components/ActionButton/ActionButton";
import { useNavigate } from "react-router-dom";
import { useState } from "react";

type SelectSystemGradingProps = {
  taskCount?: number;
  onSelect: () => void;
};

const gradingSystems = [
  {
    name: "Базовая Фибоначчи",
    grading: [0, 1, 2, 3, 5, 8, 13, 21, 34, 55, 89]
  },
  {
    name: "Модифицированная Фибоначчи",
    grading: [0, 0.5, 1, 2, 3, 5, 8, 13, 21, 34, 55, 89]
  },
  {
    name: "Степени двойки",
    grading: [0, 1, 2, 4, 8, 16, 32, 64]
  },
  {
    name: "T-shirt",
    grading: ["XS", "S", "M", "L", "XL", "XXL"]
  }
];

export function SelectSystemGrading({ onSelect, taskCount }: SelectSystemGradingProps) {
  const navigate = useNavigate();
  const [selectedSystem, setSelectedSystem] = useState<string | null>(null);

  return (
    <div className="selectSystemGradingOverlay">
      <SurfaceCard className="selectSystemGradingContainer">
        <h2 className="selectSystemGradingTitle" id="selectSystemGradingTitle">
          Система оценивания
        </h2>
        <p className="selectSystemGradingDescription">
          Загружено задач {taskCount}. Выберите набор карт для команды.
        </p>
        <div className="systemGradingButtons">
          {gradingSystems.map((system) => (
            <GradingSystemButton
              key={system.name}
              name={system.name}
              grading={system.grading}
              selected={selectedSystem === system.name}
              onSelect={() => setSelectedSystem(system.name)}
            />
          ))}
        </div>
        <div className="selectSystemGradingInfo">
          <p className="selectSystemGradingInfoText"> <span className="selectSystemGradingInfoIcon">?</span>  Не хватает информации</p>
          <div className="gradingSystemPreviewInfoCoffee">
            <div className="gradingSystemPreviewWrapperCoffee">
              <span className="gradingSystemPreviewValueCup">
                <span className="gradingSystemPreviewValueCardSteam gradingSystemPreviewValueCardSteam--1" />
                <span className="gradingSystemPreviewValueCardSteam gradingSystemPreviewValueCardSteam--2" />
                <span className="gradingSystemPreviewValueCardSteam gradingSystemPreviewValueCardSteam--3" />
                <span className="gradingSystemPreviewValueCardCupBody" />
              </span>
              <p className="selectSystemGradingInfoText">Нужен перерыв</p>
            </div>
          </div>
        </div>
        <footer className="selectSystemGradingFooter">
          <ActionButton
            type="button"
            className="selectSystemGradingButton"
            text="К cозданию сессии"
            variant="outline"
            onClick={() => navigate("/create-session")}
          />
          <ActionButton
            type="button"
            className="selectSystemGradingButton"
            text="Проверить задачи"
            onClick={onSelect}
          />
        </footer>
      </SurfaceCard>
    </div>
  )
}

type GradingSystemButtonProps = {
  name: string;
  grading: (number | string)[];
  selected: boolean;
  onSelect: () => void;
}

function GradingSystemButton({ name, grading, selected, onSelect }: GradingSystemButtonProps) {
  return (
    <button
      type="button"
      onClick={onSelect}
      className={`gradingSystemButton ${selected ? "gradingSystemButton--selected" : ""}`}
    >
      <header className="gradingSystemButtonHeader">
        <h3 className="gradingSystemButtonTitle">{name}</h3>
        <span className="gradingSystemButtonIcon">
          {selected && <span className="gradingSystemButtonIconDot" />}
        </span>
      </header>
      <div className="gradingSystemPreview">
        {grading.map((value, index) => (
          <span
            className="gradingSystemPreviewValue"
            key={index}>{value}</span>
        ))}
        <span className="gradingSystemPreviewValue">?</span>
        <span className="gradingSystemPreviewValue coffee">
          <span className="gradingSystemPreviewValueCup">
            <span className="gradingSystemPreviewValueCardSteam gradingSystemPreviewValueCardSteam--1" />
            <span className="gradingSystemPreviewValueCardSteam gradingSystemPreviewValueCardSteam--2" />
            <span className="gradingSystemPreviewValueCardSteam gradingSystemPreviewValueCardSteam--3" />
            <span className="gradingSystemPreviewValueCardCupBody" />
          </span>
        </span>
      </div>
    </button>
  )
}
