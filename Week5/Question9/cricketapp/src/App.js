import React from 'react';
import ListofPlayers from './ListofPlayers';
import IndianPlayers from './IndianPlayers';

// ── Toggle this flag to switch between the two components ─────────────────
//    flag = true  → renders ListofPlayers
//    flag = false → renders IndianPlayers
// ─────────────────────────────────────────────────────────────────────────
const flag = true;

function App() {
  return (
    <div style={appStyle}>
      <header style={headerStyle}>
        <h1 style={titleStyle}>🏏 Cricket App – ES6 Features Demo</h1>
        <p style={subtitleStyle}>
          Current view: <strong>{flag ? 'ListofPlayers (flag = true)' : 'IndianPlayers (flag = false)'}</strong>
        </p>
      </header>

      {/* Simple if-else via ternary using flag variable */}
      {flag ? <ListofPlayers /> : <IndianPlayers />}
    </div>
  );
}

const appStyle = {
  minHeight: '100vh',
  backgroundColor: '#f0f4f8',
  paddingBottom: '40px',
};

const headerStyle = {
  background: 'linear-gradient(135deg, #1a3c5e 0%, #2980b9 100%)',
  color: '#fff',
  padding: '24px 40px',
  marginBottom: '10px',
  boxShadow: '0 2px 12px rgba(0,0,0,0.15)',
};

const titleStyle = {
  margin: 0,
  fontSize: '1.8rem',
  fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
};

const subtitleStyle = {
  margin: '8px 0 0',
  fontSize: '0.95rem',
  opacity: 0.9,
  fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
};

export default App;
