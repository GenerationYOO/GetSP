import "./TaskVoteInfo.css";
import { useState } from "react";
import { getPriorityClassName, getPriorityLabel } from "../../../../shared/utils/taskPriority";
import ReactMarkdown from "react-markdown";

export function TaskVoteInfo() {
  const [isDetailsOpen, setIsDetailsOpen] = useState(false);

  return (
    <div className="sessionVotingTaskContentWrapper">
      <span className="sessionVotingDeviderTask" />
      <div className="sessionVotingTaskDescriptionHeader">
        <h3 className="sessionVotingTaskDescriptionTitle">Описание</h3>
        <button
          onClick={() => setIsDetailsOpen(!isDetailsOpen)}
          className={`sessionVotingTaskDetailsButton ${isDetailsOpen ? "sessionVotingTaskDetailsButton--open" : ""}`}>
          {isDetailsOpen ? "Скрыть подробности" : "Раскрыть подробности"}
        </button>
      </div>
      <div className={`sessionVotingTaskContent ${isDetailsOpen ? "sessionVotingTaskContent--detailsOpen" : ""}`}>
        <div className="sessionVotingTaskDescription">
          <div className="sessionVotingTaskDescriptionText">
            <ReactMarkdown>
              Реализовать вход и регистрацию по электронной почте. Если пользователь открыл
              ссылку на голосование, после входа он должен попасть в ту же сессию, даже если за
              это время команда уже начала раунд.
              Переход по приглашению

              · До начала голосования открыть лобби со списком участников.

              · Если раунд уже идёт, показать текущую задачу и колоду для оценки.

              Ошибки при входе
              Если почта или пароль неверны, показать сообщение под формой. Оставить адрес в
              поле, чтобы пользователь мог исправить опечатку.
              Если во время входа пропала связь, предложить повторить попытку. Сохранить код
              приглашения, чтобы не пришлось заново открывать ссылку.
              Регистрация нового участника
              При переходе с формы входа к регистрации перенести введённый адрес почты.
            </ReactMarkdown>
          </div>
        </div>
        <div
          className={`sessionVotingTaskDetails ${isDetailsOpen ? "sessionVotingTaskDetails--open" : ""}`}
          aria-hidden={!isDetailsOpen}
        >
          <div className="sessionVotingTaskDetailsSection">
            <h3 className="sessionVotingTaskDetailsTitle">Приоритет</h3>
            <p
              className={`sessionVotingTaskPriority ${getPriorityClassName("Обычная")}`}>
              {getPriorityLabel(0)}
            </p>
          </div>
          <div className="sessionVotingTaskDetailsSection">
            <h3 className="sessionVotingTaskDetailsTitle">Теги</h3>
            <div className="sessionVotingTaskTags">
              <span className="sessionVotingTaskTag">Backend</span>
              <span className="sessionVotingTaskTag">Auth</span>
            </div>
          </div>
          <div className="sessionVotingTaskDetailsSection">
            <h3 className="sessionVotingTaskDetailsTitle">Заявитель</h3>
            <p
              className="sessionVotingTaskApplicant">
              Алексей Смирнов
            </p>
          </div>
          <div className="sessionVotingTaskDetailsSection">
            <h3 className="sessionVotingTaskDetailsTitle">Исполнитель</h3>
            <p
              className="sessionVotingTaskApplicant">
              Мария Волкова
            </p>
          </div>
        </div>
      </div>
    </div>
  )
}