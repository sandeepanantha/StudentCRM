import React from 'react';

// Badge Props Interface
export interface BadgeProps {
  variant?: 'default' | 'success' | 'warning' | 'error' | 'info';
  size?: 'sm' | 'md' | 'lg';
  children: React.ReactNode;
}

// Default styles based on variant and size
const badgeVariants = {
  default: 'bg-gray-100 text-gray-800',
  success: 'bg-green-100 text-green-800',
  warning: 'bg-yellow-100 text-yellow-800',
  error: 'bg-red-100 text-red-800',
  info: 'bg-blue-100 text-blue-800'
};

const sizeVariants = {
  sm: 'px-2 py-0.5 text-xs',
  md: 'px-3 py-1 text-sm',
  lg: 'px-4 py-2 text-base'
};

export const Badge: React.FC<BadgeProps> = ({
  variant = 'default',
  size = 'md',
  children
}) => {
  const baseClasses = `inline-flex items-center rounded-full font-medium text-xs px-1 py-0.5`;
  
  // Apply variant styling
  const variantClass = badgeVariants[variant];
  
  // Apply size styling
  const sizeClass = sizeVariants[size];
  
  // Combine all classes
  const classes = [
    baseClasses,
    variantClass,
    sizeClass
  ].filter(Boolean).join(' ');

  return (
    <span className={classes}>
      {children}
    </span>
  );
};

// Export default for React component
export default Badge;