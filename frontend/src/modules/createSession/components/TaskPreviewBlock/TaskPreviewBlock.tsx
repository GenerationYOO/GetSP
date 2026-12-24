import "./TaskPreviewBlock.css"
import "../../../../../src/shared/styles/taskPriority.css"
import "../../../../../src/shared/styles/taskPreviewActions.css"
import { TaskTags } from "../../../../shared/components/TaskTags/TaskTags"
import pencil from "../../../../shared/assets/icons/pencil.svg"
import urn from "../../../../shared/assets/icons/urn.svg"
import { getPriorityClassName } from "../../../../shared/utils/taskPriority"
import ReactMarkdown from "react-markdown"

type TaskPreviewBlockProps = {
  id: string
  priority: string
  title: string
  description: string
  tags: string[]
  onClick?: () => void
  onDelete?: () => void
}


export function TaskPreviewBlock({
  id,
  priority,
  title,
  description,
  tags,
  onClick,
  onDelete
}: TaskPreviewBlockProps) {

  const translatedPriority = getPriorityClassName(priority)

  return (
    <div className="taskPreviewBlock" onClick={onClick}>
      <header className="taskPreviewBlockHeader">
        <span className="taskPreviewBlockId">{id}</span>
        <span className={`taskPreviewBlockPriority ${translatedPriority}`}>
          {priority}
        </span>
      </header>
      <main className="taskPreviewBlockMain">
        <h3 className="taskPreviewBlockTitle">{title}</h3>
        <div className="taskPreviewBlockDescription">
          <ReactMarkdown>{description}</ReactMarkdown>
        </div>
      </main>
      <footer className="taskPreviewBlockFooter">
        <TaskTags
          tags={tags}
        />
        <div className="taskPreviewActions">
          <button className="taskPreviewActionButton">
            <img src={pencil} alt="Edit" />
          </button>
          <button
            type="button"
            className="taskPreviewActionButton"
            aria-label="Удалить задачу"
            onClick={(event) => {
              event.stopPropagation()
              onDelete?.()
            }}
          >
            <img src={urn} alt="Delete" />
          </button>
        </div>
      </footer>
    </div>
  )
}