import React from 'react';

export interface CardProps {
  title?: string;
  children: React.ReactNode;
  footer?: React.ReactNode;
  className?: string;
}

export const Card: React.FC<CardProps> = ({
  title,
  children,
  footer,
  className = '',
}) => {
  return (
    <div className={`rounded-lg border border-gray-200 bg-white shadow-sm ${className}`.trim()}>
      {title ? (
        <div className="border-b px-4 py-3">
          <h3 className="text-sm font-semibold text-gray-900">{title}</h3>
        </div>
      ) : null}
      <div className="px-4 py-3">{children}</div>
      {footer ? <div className="border-t px-4 py-3">{footer}</div> : null}
    </div>
  );
};

export default Card;