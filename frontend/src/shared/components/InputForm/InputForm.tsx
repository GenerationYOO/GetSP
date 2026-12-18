import './InputForm.css'
import { useState } from 'react';


type Props = {
  title: string;
  type: string;
  placeholder: string;
  value?: string;
  onChange?: (value: string) => void;
  className?: string;
  leftIcon?: string;
  rightIcon?: string;
  rightIconActive?: string;
  disabled?: boolean;

  rightButtonText?: string;
  onRightButtonClick?: () => void;

  description?: string;
  error?: string;
  onBlur?: () => void;
};

function getInputClassName(type: string, error?: string, leftIcon?: string): string {
  const classes = ['inputField'];

  if (type === 'password') {
    classes.push('passwordInput');
  }

  if (error) {
    classes.push('hasError');
  }

  if (leftIcon) {
    classes.push("hasLeftIcon");
  }

  return classes.join(' ');
}

function getInputType(
  type: string,
  isPasswordVisible: boolean
): string {
  if (type === 'password') {
    return isPasswordVisible ? 'text' : 'password';
  }

  return type;
}

function getInputMessage(
  error?: string,
  description?: string
): React.ReactNode {
  if (error) {
    return <p className="inputError isVisible">{error}</p>;
  }
  if (description) {
    return <p className="inputDescription">{description}</p>;
  }
  return <p className="inputError">
    {'\u00A0'}
  </p>;
}

export function InputForm(props: Props) {
  const [isPasswordVisible, setIsPasswordVisible] = useState(false);
  const inputClassName = getInputClassName(props.type, props.error, props.leftIcon);
  const inputType = getInputType(props.type, isPasswordVisible);
  return (
    <div className={`inputRegisterForm ${props.className ?? ""}`}>
      <h3 className='inputTitle'>{props.title}</h3>
      <div className='inputWrapper'>
        {props.leftIcon && (
          <img
            className="inputLeftIcon"
            src={props.leftIcon}
            alt=""
          />
        )}

        <input
          className={inputClassName}
          type={inputType}
          placeholder={props.placeholder}
          value={props.value}
          disabled={props.disabled}
          onChange={(e) => props.onChange?.(e.target.value)}
          onBlur={props.onBlur}
        />
        {props.rightIcon && (
          <button
            className='inputRightIconButton'
            type="button"
            onClick={() => setIsPasswordVisible(!isPasswordVisible)}>
            <img className='inputRightIcon'
              src={isPasswordVisible ? props.rightIconActive : props.rightIcon}
              alt="right icon" />
          </button>
        )}
        {props.rightButtonText && (
          <button
            className="inputRightButton"
            type="button"
            disabled={props.disabled}
            onClick={props.onRightButtonClick}
          >
            {props.rightButtonText}
          </button>
        )}
      </div>
      <div
        className={`inputMessage ${props.description ? 'hasDescription' : 'hasError'}`}
      >
        {getInputMessage(props.error, props.description)}
      </div>
    </div>
  )
}