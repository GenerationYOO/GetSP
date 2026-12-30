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
          answer="Planning Poker — это метод командной оценки трудоёмкости задач в Story Points (SP).
            Каждый участник самостоятельно выбирает оценку, а затем команда обсуждает различия и приходит к общей оценке задачи."
        />
        <FAQModalElement
          question="Как создать сессию?"
          answer="Нажмите кнопку создания сессии, после чего вы 
            получите уникальный код, которым можно поделиться с участниками команды."
        />
        <FAQModalElement
          question="Как присоединиться к сессии?"
          answer="Введите полученный от организатора код или перейдите по 
            QR-коду, укажите своё имя и выберите цвет аватара."
        />
        <FAQModalElement
          question="Видят ли участники оценки друг друга во время голосования?"
          answer="Нет, оценки остаются скрытыми до тех пор, 
            пока организатор не откроет результаты голосования."
        />
        <FAQModalElement
          question="Можно ли изменить свою оценку?"
          answer="Да, до открытия результатов вы можете изменить свой ответ, выбрав другую карту."
        />
        <FAQModalElement
          question="Что делать, если я не могу оценить задачу?"
          answer="Выберите карту «?», если вам недостаточно информации или вы не можете определить сложность задачи."
        />
        <FAQModalElement
          question="Что означает карта с чашкой кофе?"
          answer="Эта карта сообщает команде, что вам нужен небольшой перерыв."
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