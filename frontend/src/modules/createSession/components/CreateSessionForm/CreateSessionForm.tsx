import "./CreateSessionForm.css"
import { FormContainer } from "../../../../shared/components/FormContainer/FormContainer";
import { InputForm } from "../../../../shared/components/InputForm/InputForm";
import { SpreadsheetUploader } from "../../../../shared/components/SpreadsheetUploader/SpreadsheetUploader";
import { ActionButton } from "../../../../shared/components/ActionButton/ActionButton";
import { useCreateSessionForm } from "../../hooks/useCreateSessionForm";
import { GuestProfileModal } from "../../../../shared/components/GuestProfileModal/GuestProfileModal";

export function CreateSessionForm() {
  const {
    sessionName,
    file,
    youTrackLink,
    errors,
    formError,
    canImport,
    handleImport,
    isImporting,
    handleSessionNameChange,
    handleFileSelect,
    handleYouTrackLinkChange,
    continueAsGuest,
    isGuestModalOpen,
    setIsGuestModalOpen,
  } = useCreateSessionForm();

  return !isImporting ? (
    <div className="createSessionForm">
      <h2 className="createSessionTitle">Создание сессии</h2>
      <p className="createSessionFormDescription">Добавьте название и задачи для оценки.</p>
      <FormContainer onSubmit={handleImport}>
        <InputForm
          title="Название сессии"
          type="text"
          placeholder="Введите название сессии"
          value={sessionName}
          onChange={handleSessionNameChange}
          error={errors.name}
        />
        <SpreadsheetUploader
          title="Файл Excel или CSV"
          disabled={Boolean(youTrackLink.trim())}
          onFileSelect={handleFileSelect}
          error={errors.file}
          selectedFile={file}
          helpText={`Выгрузите задачи из таск трекера и загрузите файл с задачами в формате Excel или CSV.
           Файл обязательно должен содержать столбцы: 'ID задачи', 'Заголовок'.
           Дополнительно можно добавить столбцы: 'Описание', 'Приоритет', 'Проект', 'Теги', 'Заявитель', 
           'Тип', 'Состояние', 'Исполнитель', 'Original estimation', 'Story points',
           'Создана', 'Обновлена', 'Завершенная'.`}
        />
        <div className="divider">
          <span>или</span>
        </div>
        <InputForm
          title="Ссылка на YouTrack"
          type="text"
          placeholder="Добавьте ссылку на задачи"
          value={youTrackLink}
          disabled={true}
          onChange={handleYouTrackLinkChange}
          error={errors.youTrackLink}
          description="Импорт из YouTrack пока не поддерживается. Загрузите файл Excel или CSV."
        />
        <ActionButton
          text="Импорт"
          disabled={!canImport || isImporting}
          type="submit"
        />
        {formError && (
          <p className="createSessionFormError">
            {formError}
          </p>
        )}
      </FormContainer>
      {isGuestModalOpen && (
        <GuestProfileModal
          onCancel={() => setIsGuestModalOpen(false)}
          onContinue={(profile) => {
            void continueAsGuest(profile);
          }}
        />
      )}
    </div>
  ) : (
    <div className="importProgress">
      <h2 className="createSessionTitle">Создание сессии</h2>
      <p className="createSessionFormDescription">{sessionName}</p>

      <div className="progressInfo">
        <div className="importProgressSpinner" aria-hidden="true" />
        <h3 className="progressInfoTitle">Импортируем задачи…</h3>
        <p className="progressInfoDescription">Получаем и обрабатываем данные. Это может занять некоторое время.</p>
        <p className="progressInfoDescription">Источник: {file ? file.name : 'Неизвестен'}</p>
      </div>

      <ActionButton
          text="Импортируем"
          disabled={!canImport || isImporting}
          type="submit"
        />
    </div>
  )
}