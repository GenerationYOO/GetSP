import "./TaskAddModal.css"
import { SurfaceCard } from "../../../../shared/components/SurfaceCard/SurfaceCard";
import { InputForm } from "../../../../shared/components/InputForm/InputForm";
import { TaskEditTextArea } from "../../../createSession";
import { TaskEditPriority } from "../../../createSession";
import { TaskEditTag } from "../../../createSession";
import type { Task } from "../../models/VotingModels";
import { useState } from "react";
import { ActionButton } from "../../../../shared/components/ActionButton/ActionButton";

type TaskAddModalProps = {
  onClose: () => void;
  onSave?: (task: Task) => void;
};

export function TaskAddModal({ onClose }: TaskAddModalProps) {
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [priority, setPriority] = useState("");
  const [tags, setTags] = useState<string[]>([]);
  const [tagInput, setTagInput] = useState("");

  function handleAddTag() {
    const tag = tagInput.trim().replace(/^#/, "");

    if (!tag || tags.includes(tag)) {
      return;
    }

    setTags((currentTags) => [...currentTags, tag]);
    setTagInput("");
  }

  function handleRemoveTag(index: number) {
    setTags((currentTags) =>
      currentTags.filter((_, tagIndex) => tagIndex !== index)
    );
  }

  return (
    <div className="taskAddModalOverlay" onClick={(event) => {
      if (event.target === event.currentTarget) {
        onClose();
      }
    }}>
      <SurfaceCard className="taskAddModalContent">
        <header className="taskAddModalHeader">
          <h2 className="taskAddModalTitle">Добавление задачи</h2>
          <button onClick={onClose} className="taskEditModalCloseButton" aria-label="Close modal">
            ×
          </button>
        </header>
        <div className="taskAddModalBody">
          <p>Создайте новую задачу для оценки в текущей сессии</p>
          <InputForm
            title="Название задачи"
            type="text"
            placeholder="Введите название задачи"
            value={title}
            onChange={(value) => setTitle(value)}
          />
          <TaskEditTextArea
            title="Описание задачи"
            placeholder="Введите описание задачи"
            value={description}
            onChange={() => setDescription(description)}
          />
          <TaskEditPriority
            value={priority}
            onChange={(priority) => setPriority(priority)}
          />
          <div className="taskAddModalTagsAndExecutor">
            <TaskEditTag
              title="Теги"
              tags={tags}
              tagInput={tagInput}
              setTagInput={setTagInput}
              addTag={handleAddTag}
              onRemoveTag={(index) =>
                handleRemoveTag(index)
              }
            />
            <InputForm
              title="Исполнитель"
              type="text"
              placeholder="Введите имя"
            />
          </div>
        </div>
        <footer className="taskAddModalFooter">
          <ActionButton
            className="taskAddModalFooterButton"
            variant="outline"
            text="Отмена"
            onClick={() => onClose()}
          />
          <ActionButton
            className="taskAddModalFooterButton"
            text="Добавить задачу"
          />
        </footer>
      </SurfaceCard>
    </div>
  )
}