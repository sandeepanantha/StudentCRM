import React from 'react';
import ReactDOM from 'react-dom/client';
import { ThemeProvider } from '@mui/material';
import CssBaseline from '@mui/material/CssBaseline';
import { BrowserRouter } from 'react-router-dom';
import { Auth0Provider } from '@auth0/auth0-react';
import App from './App';
import { AuthProvider } from './auth/AuthContext';
import { Auth0SessionBridge } from './auth/Auth0Session';
import { getAuth0Config } from './api/auth0Api';
import { theme } from './theme';
import './index.css';

const auth0Config = getAuth0Config();

function Root() {
  if (auth0Config) {
    return (
      <Auth0Provider
        domain={auth0Config.domain}
        clientId={auth0Config.clientId}
        authorizationParams={{
          audience: auth0Config.audience || undefined,
          scope: 'openid profile email',
        }}
      >
        <Auth0SessionBridge>
          <AuthProvider>
            <App />
          </AuthProvider>
        </Auth0SessionBridge>
      </Auth0Provider>
    );
  }
  return (
    <AuthProvider>
      <App />
    </AuthProvider>
  );
}

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <BrowserRouter>
        <Root />
      </BrowserRouter>
    </ThemeProvider>
  </React.StrictMode>,
);
