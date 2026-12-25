import "./SpreadsheetUploader.css";
import UploadSpreadsheetIcon from "../../assets/icons/document-upload.svg";
import { UploadButton } from "../UploadButton/UploadButton";
import type { DragEvent } from "react";
import { useState } from "react";

type SpreadsheetUploaderProps = {
  title: string;
  disabled?: boolean;
  onFileSelect: (file: File | null) => void;
  error?: string;
  selectedFile: File | null;
  helpText?: boolean;
}
const allowedExtensions = [".xlsx", ".xls", ".csv"];

function isValidFileType(file: File): boolean {
  return allowedExtensions.some((ext) => file.name.toLowerCase().endsWith(ext));
}

export function SpreadsheetUploader(props: SpreadsheetUploaderProps) {
  const [isDragging, setIsDragging] = useState(false);
  const hasError = Boolean(props.error);

  function sectionClassName() {
    return `spreadsheetUploaderDropzone ${isDragging && !hasError ? "isDragging" : ""} ${hasError ? "hasError" : ""}`;
  }

  function handleDrop(event: DragEvent<HTMLDivElement>) {
    event.preventDefault();
    setIsDragging(false);

    if (props.disabled) {
      return;
    }

    handleFileSelect(event.dataTransfer.files[0] ?? null);
  }

  function handleDragOver(event: DragEvent<HTMLDivElement>) {
    event.preventDefault();
    if (!props.disabled) {
      setIsDragging(true);
    }
  }

  function handleFileSelect(file: File | null) {
    if (!file || !isValidFileType(file)) {
      props.onFileSelect(null);
      return;
    }
    props.onFileSelect(file);
  }


  function getSelectedFileName() {
    return `${props.selectedFile!.name.slice(0, 16)}${props.selectedFile!.name.length > 16 ? "..." : ""}`;
  }
  return (
    <div className="spreadsheetUploader">
      <h3 className="spreadsheetUploaderTitle">
        {props.title}

        {props.helpText && (
          <span className="spreadsheetUploaderHelpText">
            <span className="spreadsheetUploaderTooltip">
              Выгрузите задачи из таск-трекера и загрузите файл с задачами в формате Excel или CSV.

              <br /><br />
              Файл обязательно должен содержать столбцы:
              <strong> ID задачи, Заголовок.</strong>

              <br /><br />
              Дополнительно можно добавить столбцы:
              Описание, Приоритет, Проект, Теги, Заявитель,
              Тип, Состояние, Исполнитель, Original estimation,
              Story points, Создана, Обновлена, Завершенная.
            </span>
          </span>
        )}
      </h3>
      <section
        className={sectionClassName()}
        onDrop={handleDrop}
        onDragOver={handleDragOver}
        onDragLeave={() => setIsDragging(false)}
      >
        {hasError ? (
          <div className="spreadsheetUploaderErrorIcon">
            <img src={UploadSpreadsheetIcon} alt="" />
          </div>
        ) : (
          <img
            className="spreadsheetUploaderIcon"
            src={UploadSpreadsheetIcon}
            alt="upload spreadsheet icon"
          />
        )}
        {hasError ? (
          <>
            <p className="spreadsheetUploaderErrorTitle">
              Не удалось загрузить файл
            </p>
            <p className="spreadsheetUploaderError">{props.error}</p>
          </>
        ) : props.selectedFile ? (
          <p className="spreadsheetUploaderDescription">
            Выбран файл: {getSelectedFileName()}
          </p>
        ) : (
          <p className="spreadsheetUploaderDescription">
            Перетащите файл сюда
          </p>
        )}
        {!hasError && (
          <span className="spreadsheetUploaderFileTypes">
            Excel или CSV
          </span>
        )}
        <UploadButton className="spreadsheetUploaderButton"
          title={hasError ? "Выбрать другой файл" : "Выбрать файл"}
          disabled={props.disabled}
          onFileSelect={handleFileSelect}
        />
      </section>
    </div>
  )
}