import React from 'react';

export interface ModalProps {
  open: boolean;
  title?: string;
  children: React.ReactNode;
  onClose?: () => void;
  closeOnBackdrop?: boolean;
}

export const Modal: React.FC<ModalProps> = ({
  open,
  title,
  children,
  onClose,
  closeOnBackdrop = true,
}) => {
  if (!open) return null;

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-4"
      onClick={closeOnBackdrop ? onClose : undefined}
      role="presentation"
    >
      <div
        className="w-full max-w-lg rounded-lg bg-white shadow-xl"
        onClick={(event) => event.stopPropagation()}
        role="dialog"
        aria-modal="true"
        aria-label={title}
      >
        {title ? (
          <div className="flex items-center justify-between border-b px-4 py-3">
            <h2 className="text-base font-semibold text-gray-900">{title}</h2>
            {onClose ? (
              <button
                type="button"
                onClick={onClose}
                className="text-gray-500 hover:text-gray-900"
                aria-label="Close"
              >
                ×
              </button>
            ) : null}
          </div>
        ) : null}
        <div className="px-4 py-3">{children}</div>
      </div>
    </div>
  );
};

export default Modal;