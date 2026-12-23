import React from 'react';

export interface SpinnerProps {
  size?: 'sm' | 'md' | 'lg';
  label?: string;
  className?: string;
}

const sizeClasses = {
  sm: 'h-4 w-4 border-2',
  md: 'h-6 w-6 border-2',
  lg: 'h-8 w-8 border-4',
};

export const Spinner: React.FC<SpinnerProps> = ({
  size = 'md',
  label = 'Loading',
  className = '',
}) => {
  return (
    <div className={`flex items-center gap-2 ${className}`}
    >
      <span
        className={`inline-block animate-spin rounded-full border-gray-300 border-t-blue-600 ${sizeClasses[size]}`}
        aria-label={label}
        role="status"
      />
      {label ? <span className="text-sm text-gray-700">{label}</span> : null}
    </div>
  );
};

export default Spinner;