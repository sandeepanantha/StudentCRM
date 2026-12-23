import React from 'react';

export interface EmptyStateProps {
  title?: string;
  message?: string;
  action?: React.ReactNode;
  className?: string;
}

export const EmptyState: React.FC<EmptyStateProps> = ({
  title = 'No records found',
  message,
  action,
  className = '',
}):
  React.JSX.Element => {
  return (
    <div className={`py-8 text-center ${className}`.trim()}>
      <p className="text-base font-medium text-gray-900">{title}</p>
      {message ? <p className="mt-1 text-sm text-gray-500">{message}</p> : null}
      {action ? <div className="mt-4">{action}</div> : null}
    </div>
  );
};

export default EmptyState;