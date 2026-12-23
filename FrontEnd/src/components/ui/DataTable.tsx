import React from 'react';

export interface DataTableColumn<T> {
  key: keyof T;
  header: string;
  render?: (row: T) => React.ReactNode;
}

export interface DataTableProps<T> {
  columns: DataTableColumn<T>[];
  rows: T[];
  emptyMessage?: string;
  className?: string;
}

export function DataTable<T extends Record<string, unknown>>({
  columns,
  rows,
  emptyMessage = 'No records found.',
  className = '',
}: DataTableProps<T>) {
  if (rows.length === 0) {
    return <p className="py-4 text-center text-sm text-gray-500">{emptyMessage}</p>;
  }

  return (
    <div className={`overflow-x-auto ${className}`.trim()}>
      <table className="w-full text-sm">
        <thead>
          <tr className="border-b border-gray-200 text-left text-gray-600">
            {columns.map((column) => (
              <th key={String(column.key)} className="px-3 py-2 font-medium">{
                column.header
              }</th>
            ))}
          </tr>
        </thead>
        <tbody>
          {rows.map((row, index) => (
            <tr
              key={index}
              className="border-b border-gray-100 text-gray-900 last:border-0"
            >
              {columns.map((column) => (
                <td key={String(column.key)} className="px-3 py-2">
                  {column.render ? column.render(row) : String(row[column.key] ?? '')}
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default DataTable;