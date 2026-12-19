import "./FAQModal.css"
import { SurfaceCard } from "../SurfaceCard/SurfaceCard";
import { useState } from "react";

type FAQModalProps = {
  onClose: () => void;
}

export function FAQModal({ onClose }: FAQModalProps) {


  return (
    <div className="faqModal"
      onClick={(event) => {
        if (event.type === "click" && event.target === event.currentTarget) {
          onClose();
        }
      }}
    >
      <SurfaceCard className="faqModalContent">
        <header className="faqModalHeader">
          <h2 className="faqModalTitle">Часто задаваемые вопросы</h2>
          <button onClick={onClose} className="faqModalCloseButton" aria-label="Close modal">
            ×
          </button>
        </header>

        <FAQModalElement
          question="Что такое GetSP?"
          answer="GetSP — сервис для командной оценки трудоёмкости задач по методологии Planning Poker."
        />
        <FAQModalElement
          question="Что такое Planning Poker?"
          answer="GetSP — сервис для командной оценки трудоёмкости задач по методологии Planning Poker."
        />
        <FAQModalElement
          question="Как создать сессию?"
          answer="GetSP — сервис для командной оценки трудоёмкости задач по методологии Planning Poker."
        />
        <FAQModalElement
          question="Как присоединиться к сессии?"
          answer="GetSP — сервис для командной оценки трудоёмкости задач по методологии Planning Poker."
        />
        <FAQModalElement
          question="Видят ли участники оценки друг друга во время голосования?"
          answer="GetSP — сервис для командной оценки трудоёмкости задач по методологии Planning Poker."
        />
        <FAQModalElement
          question="Можно ли изменить свою оценку?"
          answer="GetSP — сервис для командной оценки трудоёмкости задач по методологии Planning Poker."
        />
      </SurfaceCard>
    </div>

  );
}

type FAQModalElementProps = {
  question: string;
  answer: string;
}

export function FAQModalElement({ question, answer }: FAQModalElementProps) {
  const [isOpen, setIsOpen] = useState(false);

  return (
    <div className="faqModalElement">
      <span className="faqDivider" />
      <button
        className={`faqToggle${isOpen ? " isOpen" : ""}`}
        onClick={() => setIsOpen(!isOpen)}
      >
        <h3 className={`faqModalElementTitle${isOpen ? " isOpen" : ""}`}>{question}</h3>
        <span className="faqChevron" />
      </button>

      {isOpen && <p className="faqModalElementAnswer">{answer}</p>}
    </div>
  );
}