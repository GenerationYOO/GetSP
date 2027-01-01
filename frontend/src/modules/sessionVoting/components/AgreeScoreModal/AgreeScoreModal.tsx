import "./AgreeScoreModal.css";
import { SurfaceCard } from "../../../../shared/components/SurfaceCard/SurfaceCard";
import { useState } from "react";
import { ActionButton } from "../../../../shared/components/ActionButton/ActionButton";

type AgreeScoreModalProps = {
  cardScores: string[];
  taskId: string;
  taskTitle: string;
  handleFinalScoreChange: (score: string) => void;
  onClose: () => void;
}

export function AgreeScoreModal({ cardScores, taskId, taskTitle, handleFinalScoreChange, onClose }: AgreeScoreModalProps) {
  const [selectedScore, setSelectedScore] = useState<string | null>(null);

  return (
    <div className="agreeScoreModalOverlay"
      onClick={(e) => {
        if (e.target === e.currentTarget) onClose();
      }}
    >
      <SurfaceCard className="agreeScoreModal">
        <header className="agreeScoreModalHeader">
          <span className="agreeScoreModalTaskId">{taskId}</span>
          <span className="agreeScoreModalTaskTitle">{taskTitle}</span>
        </header>
        <div className="agreeScoreModalContent">
          <h3 className="agreeScoreModalContentTitle">Согласованная оценка</h3>
          <p className="agreeScoreModalContentDescription">Выберите результат обсуждения в Story Points. Личные голоса останутся в истории раунда.</p>
          <div className="agreeScoreModalContentScores">
            {cardScores.map((score, index) => (
              <button
                key={index}
                onClick={() => setSelectedScore(score)}
                className="agreeScoreModalContentScore">
                {score}
              </button>
            ))}
          </div>
          <div className={`agreeScoreModalContentData ${selectedScore ? 'selected' : ''}`}>
            <h4 className="agreeScoreModalContentDataTitle">Итог команды</h4>
            <div className="agreeScoreModalContentDataValueContainer">
              <span className={`agreeScoreModalContentDataValue ${selectedScore ? 'selected' : ''}`}>
                {selectedScore ? (`${selectedScore}`) : "Не выбран"}
              </span>
              {selectedScore && (
                <span className="agreeScoreModalContentDataValueSP">SP</span>
              )}
            </div>
          </div>
        </div>
        <footer className="agreeScoreModalFooter">
          <ActionButton
            className="agreeScoreModalFooterBackButton"
            variant="outline"
            text="Вернуться к задаче"
            onClick={onClose}
          />
          <ActionButton
            className="agreeScoreModalFooterSaveButton"
            text="Сохранить оценку"
            disabled={!selectedScore}
            onClick={() => {
              if (selectedScore !== null) {
                handleFinalScoreChange(selectedScore);
                onClose();
              }
            }}
          />
        </footer>
      </SurfaceCard>
    </div>
  );
}