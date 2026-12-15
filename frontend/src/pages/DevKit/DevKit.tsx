import "./DevKit.css"
import { ActionButton } from "../../shared/components/ActionButton/ActionButton"
import { AuthSwitch } from "../../shared/components/AuthSwitch/AuthSwitch"
import { Checkbox } from "../../shared/components/Checkbox/Checkbox"
import { InputForm } from "../../shared/components/InputForm/InputForm"
import { Header } from "../../shared/components/Header/Header"
import { FormContainer } from "../../shared/components/FormContainer/FormContainer"
import { HomePageButton } from "../../shared/components/HomePageButton/HomePageButton"
import { PageLayout } from "../../shared/components/PageLayout/PageLayout"
import { SpreadsheetUploader } from "../../shared/components/SpreadsheetUploader/SpreadsheetUploader"
import { SurfaceCard } from "../../shared/components/SurfaceCard/SurfaceCard"
import { TaskPreviewBlock } from "../../modules/createSession/components/TaskPreviewBlock/TaskPreviewBlock"
import { TaskTable } from "../../modules/createSession/components/TaskTable/TaskTable"
import { TaskTags } from "../../shared/components/TaskTags/TaskTags"
import { ThemeToggle } from "../../shared/components/ThemeToggle/ThemeToggle"
import { UploadButton } from "../../shared/components/UploadButton/UploadButton"
import eyeIcon from "../../shared/assets/icons/eye.svg"
import createSessionIcon from "../../shared/assets/icons/createSession.svg"
import { useState } from "react"
import { TaskEditModal } from "../../modules/createSession/components/TaskEditModal/TaskEditModal"
import { MOCK_TASK_PREVIEW } from "../../modules/createSession/models/mockTaskPreview"
import type { ImportedTask } from "../../modules/createSession/models/createSessionForm"
import { SessionParticipant } from "../../modules/sessionLobby/components/SessionParticipant/SessionParticipant"

export function DevKit() {
  const [selectedFile, setSelectedFile] = useState<File | null>(null)
  const [uploadedFile, setUploadedFile] = useState<File | null>(null)
  const [demoTask, setDemoTask] = useState<ImportedTask>(
    MOCK_TASK_PREVIEW.tasks[0]
  )
  const [isTaskEditModalOpen, setIsTaskEditModalOpen] = useState(false)

  const demoTasks = [
    {
      id: "TSK-101",
      priority: "Обычная",
      title: "Настроить DevKit",
      description: "Добавить демонстрацию всех общих компонентов.",
      tags: ["Frontend", "UI"],
    },
  ]

  return (
    <main className="devkit">
      <section className="devkitSection">
        <h2 className="devkitSectionTitle">Buttons</h2>

        <div className="devkitGrid">
          <article className="devkitCard">
            <h3 className="devkitCardTitle">AuthButton</h3>
            <ActionButton text="AuthButton" onClick={() => { }} />
          </article>

          <article className="devkitCard">
            <h3 className="devkitCardTitle">AuthSwitch</h3>
            <AuthSwitch
              text="AuthSwitch"
              onClick={() => { }} />
          </article>

          <article className="devkitCard">
            <h3 className="devkitCardTitle">HomePageButton</h3>
            <HomePageButton
              leftIcon={createSessionIcon}
              title="Создать сессию"
              description="Начать новую работу"
              onClick={() => { }}
            />
          </article>

          <article className="devkitCard">
            <h3 className="devkitCardTitle">UploadButton</h3>
            <UploadButton
              title="Выберите файл"
              onFileSelect={setUploadedFile}
            />
            {uploadedFile && (
              <p className="devkitCaption">Выбран: {uploadedFile.name}</p>
            )}
          </article>

          <article className="devkitCard">
            <h3 className="devkitCardTitle">ThemeToggle</h3>
            <ThemeToggle />
          </article>
        </div>
      </section>

      <section className="devkitSection">
        <h2 className="devkitSectionTitle">Form controls</h2>

        <div className="devkitGrid">
          <article className="devkitCard">
            <h3 className="devkitCardTitle">Checkbox</h3>
            <Checkbox />
          </article>

          <article className="devkitCard">
            <h3 className="devkitCardTitle">InputRegisterForm</h3>
            <InputForm
              title="InputRegisterForm"
              type="text"
              placeholder="Placeholder"
              leftIcon={eyeIcon}
              description="Description"
              error="Error"
            />
          </article>
        </div>
      </section>

      <section className="devkitSection">
        <h2 className="devkitSectionTitle">Navigation</h2>

        <article className="devkitCard devkitCardWide">
          <h3 className="devkitCardTitle">Header</h3>
          <div className="devkitHeaderPreview">
            <Header />
          </div>
        </article>
      </section>

      <section className="devkitSection">
        <h2 className="devkitSectionTitle">Layouts</h2>

        <div className="devkitGrid">
          <article className="devkitCard">
            <h3 className="devkitCardTitle">PageLayout</h3>
            <PageLayout className="devkitPageLayoutPreview">
              <SurfaceCard className="devkitSurfaceCardPreview">
                Содержимое страницы
              </SurfaceCard>
            </PageLayout>
          </article>

          <article className="devkitCard">
            <h3 className="devkitCardTitle">FormContainer</h3>
            <FormContainer
              className="devkitFormContainerPreview"
              onSubmit={(event) => event.preventDefault()}
            >
              <InputForm
                title="Название"
                type="text"
                placeholder="Введите значение"
                leftIcon={eyeIcon}
              />
              <ActionButton text="Сохранить" onClick={() => { }} />
            </FormContainer>
          </article>

          <article className="devkitCard">
            <h3 className="devkitCardTitle">SurfaceCard</h3>
            <SurfaceCard className="devkitSurfaceCardPreview">
              Поверхность с содержимым
            </SurfaceCard>
          </article>
        </div>
      </section>

      <section className="devkitSection">
        <h2 className="devkitSectionTitle">Upload</h2>

        <article className="devkitCard devkitCardWide">
          <h3 className="devkitCardTitle">SpreadsheetUploader</h3>
          <SpreadsheetUploader
            title="Загрузите таблицу"
            selectedFile={selectedFile}
            onFileSelect={setSelectedFile}
          />
        </article>
      </section>

      <section className="devkitSection">
        <h2 className="devkitSectionTitle">Tasks</h2>

        <div className="devkitGrid">
          <article className="devkitCard">
            <h3 className="devkitCardTitle">TaskPreviewBlock</h3>
            <TaskPreviewBlock
              id="TSK-101"
              priority="Обычная"
              title="Настроить DevKit"
              description="Добавить демонстрацию общих компонентов."
              tags={["Frontend", "UI"]}
            />
          </article>

          <article className="devkitCard">
            <h3 className="devkitCardTitle">TaskTags</h3>
            <TaskTags tags={["Frontend", "UI", "Components"]} />
          </article>

          <article className="devkitCard">
            <h3 className="devkitCardTitle">TaskEditModal</h3>
            <p className="devkitCaption">
              Откройте окно редактирования на демо-задаче.
            </p>
            <ActionButton
              type="button"
              text="Открыть окно"
              onClick={() => setIsTaskEditModalOpen(true)}
            />
          </article>
        </div>

        <article className="devkitCard devkitCardWide devkitTaskTableCard">
          <h3 className="devkitCardTitle">TaskTable</h3>
          <TaskTable tasks={demoTasks} />
        </article>

        <article className="devkitCard devkitCardWide devkitTaskTableCard">
          <h3 className="devkitCardTitle">SessionParticipant</h3>
          <SessionParticipant
            name="Иван Иванов"
            color="#FF5733"
            isCreator={true}
            isYou={false}
          />
        </article>
      </section>

      {isTaskEditModalOpen && (
        <TaskEditModal
          task={demoTask}
          onClose={() => setIsTaskEditModalOpen(false)}
          onSave={(updatedTask) => {
            setDemoTask(updatedTask)
            setIsTaskEditModalOpen(false)
          }}
        />
      )}
    </main>
  )
}