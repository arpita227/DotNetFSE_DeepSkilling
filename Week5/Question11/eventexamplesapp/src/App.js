import React from 'react';
import EventExamples from './EventExamples';
import CurrencyConvertor from './CurrencyConvertor';

function App() {
  return (
    <div style={pageStyle}>
      <header style={headerStyle}>
        <h1 style={titleStyle}>⚡ Event Examples App</h1>
        <p style={subtitleStyle}>React Event Handling — Synthetic Events, this keyword, Arguments</p>
      </header>

      <main style={mainStyle}>
        <EventExamples />
        <CurrencyConvertor />
      </main>
    </div>
  );
}

const pageStyle = {
  minHeight: '100vh',
  backgroundColor: '#f0f4f8',
  fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
  paddingBottom: '40px',
};

const headerStyle = {
  background: 'linear-gradient(135deg, #1a3c5e 0%, #8e44ad 100%)',
  color: '#fff',
  padding: '28px 40px',
  marginBottom: '10px',
  boxShadow: '0 2px 12px rgba(0,0,0,0.15)',
};

const titleStyle = {
  margin: 0,
  fontSize: '1.9rem',
};

const subtitleStyle = {
  margin: '8px 0 0',
  fontSize: '0.95rem',
  opacity: 0.85,
};

const mainStyle = {
  maxWidth: '680px',
  margin: '30px auto',
  padding: '0 20px',
};

export default App;
