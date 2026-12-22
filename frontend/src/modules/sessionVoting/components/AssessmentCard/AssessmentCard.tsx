import "./AssessmentCard.css"

export function AssessmentCard({
  score,
  isSelected = false,
  onSelect = () => {},
  coffee = false,
}: {
  score?: string | number;
  coffee?: boolean;
  isSelected?: boolean;
  onSelect?: () => void;
}) {
  return (
    <button className={`assessmentCard ${isSelected ? "assessmentCard--selected" : ""}`}
      onClick={onSelect}
    >
      {coffee ? (
        <div className="assessmentCardCup" aria-label="Чашка кофе">
          <span className="assessmentCardSteam assessmentCardSteam--1" />
          <span className="assessmentCardSteam assessmentCardSteam--2" />
          <span className="assessmentCardSteam assessmentCardSteam--3" />
          <span className="assessmentCardCupBody" />
        </div>
      ) : (
        <h4 className="assessmentCardScore">{score}</h4>
      )}
    </button>
  );
}