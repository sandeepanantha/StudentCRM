import React from 'react';

export interface ErrorBannerProps {
  message: string;
  onDismiss?: () => void;
  className?: string;
}

export const ErrorBanner: React.FC<ErrorBannerProps> = ({
  message,
  onDismiss,
  className = '',
}) => {
  return (
    <div
      className={`flex items-center justify-between gap-3 rounded border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700 ${className}`}
      role="alert"
    >
      <p>{message}</p>
      {onDismiss ? (
        <button
          type="button"
          onClick={onDismiss}
          className="text-red-700 hover:text-red-900"
          aria-label="Dismiss error"
        >
          x
        </button>
      ) : null}
    </div>
  );
};

export default ErrorBanner;