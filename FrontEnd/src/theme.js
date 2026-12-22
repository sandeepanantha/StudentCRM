import { createTheme } from '@mui/material';
export const theme = createTheme({
    palette: {
        primary: { main: '#1a56db' },
        secondary: { main: '#00b3a6' },
        background: { default: '#f4f6fa' },
    },
    typography: { fontFamily: '"Inter", system-ui, -apple-system, sans-serif' },
    shape: { borderRadius: 10 },
    components: {
        MuiPaper: { styleOverrides: { root: { borderRadius: 10 } } },
        MuiTextField: { defaultProps: { variant: 'outlined', size: 'small' } },
        MuiButton: { defaultProps: { size: 'small' } },
    },
});
