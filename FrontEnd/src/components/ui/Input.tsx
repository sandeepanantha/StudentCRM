import React from 'react';

export interface InputProps
  extends Omit<
    React.InputHTMLAttributes<HTMLInputElement>,
    'value' | 'onChange' | 'type'
  > {
  label?: string;
  error?: string;
  type?: 'text' | 'number' | 'email' | 'password' | 'tel' | 'url' | 'date' | 'search';
  value?: string | number;
  onChange?: React.ChangeEventHandler<HTMLInputElement>;
  disabled?: boolean;
  placeholder?: string;
  className?: string;
}

export const Input: React.FC<InputProps> = ({
  label,
  error,
  type = 'text',
  value,
  onChange,
  disabled = false,
  placeholder,
  className = '',
  id,
  name,
  ...rest
}) => {
  const inputId = id || name;
  const inputClasses = [
    'w-full rounded border px-3 py-2 text-sm text-gray-900 shadow-sm focus:outline-none focus:ring-2 focus:ring-blue-500',
    error ? 'border-red-500' : 'border-gray-300',
    disabled ? 'bg-gray-100 text-gray-500 cursor-not-allowed' : 'bg-white',
    className,
  ]
    .filter(Boolean)
    .join(' ');

  return (
    <div className="flex flex-col gap-1">
      {label ? (
        <label htmlFor={inputId} className="text-sm font-medium text-gray-700">{label}</label>
      ) : null}
      <input
        id={inputId}
        name={name}
        type={type}
        value={value}
        onChange={onChange}
        disabled={disabled}
        placeholder={placeholder}
        className={inputClasses}
        {...rest}
      />
      {error ? <p className="text-xs text-red-600">{error}</p> : null}
    </div>
  );
};

export default Input;