import "./CreateSessionForm.css"
import { FormContainer } from "../../../../shared/components/FormContainer/FormContainer";
import { InputForm } from "../../../../shared/components/InputForm/InputForm";
import { SpreadsheetUploader } from "../../../../shared/components/SpreadsheetUploader/SpreadsheetUploader";
import { ActionButton } from "../../../../shared/components/ActionButton/ActionButton";
import { useCreateSessionForm } from "../../hooks/useCreateSessionForm";
import { GuestProfileModal } from "../../../../shared/components/GuestProfileModal/GuestProfileModal";
import eyeIcon from "../../../../shared/assets/icons/eye.svg";
import eyeSlashIcon from "../../../../shared/assets/icons/eyeOff.svg";

export function CreateSessionForm() {
  const {
    sessionName,
    file,
    youTrackLink,
    errors,
    sourceType,
    formError,
    youTrackToken,
    canImport,
    handleImport,
    isImporting,
    handleSessionNameChange,
    handleFileSelect,
    handleYouTrackLinkChange,
    handleSourceTypeChange,
    handleYouTrackTokenChange,
    continueAsGuest,
    isGuestModalOpen,
    setIsGuestModalOpen,
  } = useCreateSessionForm();

  return (
    <>
      {!isImporting ? (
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
            <div className="createSessionFormSource">
              <h2 className="createSessionFormSubtitle">Источник задач</h2>
              <div className="createSessionFormSourceSwitcher">
                <button
                  type="button"
                  className={`createSessionFormSourceSwitcherButton ${sourceType === "file" ? 'active' : ''}`}
                  onClick={() => handleSourceTypeChange("file")}
                >
                  Excel или CSV
                </button>
                <button
                  type="button"
                  className={`createSessionFormSourceSwitcherButton ${sourceType === "youtrack" ? 'active' : ''}`}
                  onClick={() => handleSourceTypeChange("youtrack")}
                >
                  YouTrack
                </button>
              </div>
            </div>
            {sourceType === "file" ? (
              <SpreadsheetUploader
                title="Файл Excel или CSV"
                disabled={Boolean(youTrackLink.trim())}
                onFileSelect={handleFileSelect}
                error={errors.file}
                selectedFile={file}
                helpText={true}
              />
            ) : (
              <div>
                <InputForm
                  title="Ссылка на YouTrack"
                  type="text"
                  placeholder="https://organization.youtrack.cloud"
                  value={youTrackLink}
                  onChange={handleYouTrackLinkChange}
                  error={errors.youTrackLink}
                />
                <InputForm
                  title="Токен доступа"
                  type="password"
                  placeholder="perm:..."
                  value={youTrackToken}
                  rightIcon={eyeIcon}
                  rightIconActive={eyeSlashIcon}
                  onChange={handleYouTrackTokenChange}
                  error={errors.youTrackToken}
                  description="Токену нужен доступ на чтение задач проекта.
                 Он не сохраняется на сервере и используется только для импорта задач."
                />
              </div>
            )}
            <ActionButton
              className="createSessionFormImportButton"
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
        </div>
      ) : (
        <ImportProgress
          sessionName={sessionName}
          file={file}
          sourceType={sourceType}
          youTrackLink={youTrackLink}
          canImport={canImport}
          isImporting={isImporting}
        />
      )}
      {isGuestModalOpen && (
        <GuestProfileModal
          onCancel={() => setIsGuestModalOpen(false)}
          onContinue={continueAsGuest}
        />
      )}
    </>
  );
}

type ImportProgressProps = {
  sessionName: string;
  file: File | null;
  canImport: boolean;
  isImporting: boolean;
  youTrackLink?: string;
  sourceType: "file" | "youtrack";
};

function ImportProgress({ sessionName, file, youTrackLink, canImport, sourceType, isImporting }: ImportProgressProps) {
  return (
    <>
      {sourceType === "file" ? (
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
      ) : (
        <div className="importProgress">
          <h2 className="createSessionTitle">Создание сессии</h2>
          <p className="createSessionFormDescription">{sessionName}</p>

          <div className="progressInfo">
            <div className="importProgressSpinner" aria-hidden="true" />
            <h3 className="progressInfoTitle">Подключаем YouTrack</h3>
            <p className="progressInfoDescription">Проверяем токен и получаем список проектов.</p>
            <p className="progressInfoDescription">{youTrackLink}</p>
          </div>

          <ActionButton
            text="Импортируем"
            disabled={!canImport || isImporting}
            type="submit"
          />
        </div>
      )}
    </>
  )
}