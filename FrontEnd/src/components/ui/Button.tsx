import React from 'react';

export interface ButtonProps
  extends Omit<
    React.ButtonHTMLAttributes<HTMLButtonElement>,
    'onClick' | 'type' | 'children'
  > {
  variant?: 'primary' | 'secondary' | 'danger' | 'ghost';
  size?: 'sm' | 'md' | 'lg';
  disabled?: boolean;
  loading?: boolean;
  type?: 'button' | 'submit' | 'reset';
  onClick?: React.MouseEventHandler<HTMLButtonElement>;
  children: React.ReactNode;
  className?: string;
}

const buttonVariants = {
  primary: 'bg-blue-600 hover:bg-blue-700 text-white',
  secondary: 'bg-gray-200 hover:bg-gray-300 text-gray-800',
  danger: 'bg-red-600 hover:bg-red-700 text-white',
  ghost: 'text-gray-700 hover:text-gray-900',
};

const sizeVariants = {
  sm: 'px-3 py-1 text-sm',
  md: 'px-4 py-2 text-base',
  lg: 'px-6 py-3 text-lg',
};

export const Button: React.FC<ButtonProps> = ({
  variant = 'primary',
  size = 'md',
  disabled = false,
  loading = false,
  type = 'button',
  onClick,
  children,
  className = '',
  ...rest
}) => {
  const baseClasses = `flex items-center justify-center rounded font-medium transition-colors duration-200 ${sizeVariants[size]}`;
  const classes = [
    baseClasses,
    buttonVariants[variant],
    disabled || loading ? 'opacity-50 cursor-not-allowed' : '',
    loading ? 'flex items-center gap-1' : '',
    className,
  ]
    .filter(Boolean)
    .join(' ');

  return (
    <button type={type} onClick={onClick} disabled={disabled || loading} className={classes} {...rest}>
      {loading ? <span className="mr-1 animate-spin">●</span> : null}
      {children}
    </button>
  );
};

export default Button;