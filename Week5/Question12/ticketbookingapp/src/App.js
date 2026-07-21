import React, { Component } from 'react';
import { GuestPage, UserPage } from './Pages';

// ── App – Root component with login state ──────────────────────────────────
//
// Conditional Rendering Techniques used:
//   1. Element Variable  – store JSX in a variable (page), render it once
//   2. if-else block     – decide which page to assign to the variable
//   3. Prevent rendering – returning null from a component hides it
//
// isLoggedIn state toggles between GuestPage and UserPage
// ──────────────────────────────────────────────────────────────────────────

class App extends Component {

  constructor(props) {
    super(props);
    this.state = {
      isLoggedIn: false,   // start as guest
    };
    this.handleLogin  = this.handleLogin.bind(this);
    this.handleLogout = this.handleLogout.bind(this);
  }

  handleLogin()  { this.setState({ isLoggedIn: true  }); }
  handleLogout() { this.setState({ isLoggedIn: false }); }

  render() {
    const { isLoggedIn } = this.state;

    // ── Element Variable: decide which page component to render ───────────
    let page;
    if (isLoggedIn) {
      page = <UserPage  onLogout={this.handleLogout} />;
    } else {
      page = <GuestPage onLogin={this.handleLogin}  />;
    }
    // ─────────────────────────────────────────────────────────────────────

    return (
      <div style={styles.app}>

        {/* ── Header ─────────────────────────────────────────────────── */}
        <header style={styles.header}>
          <div style={styles.logo}>✈️ SkyTicket</div>
          <div style={styles.headerRight}>
            {/* Conditional: show user status text */}
            <span style={styles.statusTag}>
              {isLoggedIn ? '🟢 Logged In' : '🔴 Guest'}
            </span>
          </div>
        </header>

        {/* ── Render Element Variable ─────────────────────────────────── */}
        <main style={styles.main}>
          {page}
        </main>

        <footer style={styles.footer}>
          © 2025 SkyTicket – React Conditional Rendering Demo
        </footer>
      </div>
    );
  }
}

const styles = {
  app: {
    minHeight: '100vh',
    backgroundColor: '#f0f4f8',
    fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
    display: 'flex',
    flexDirection: 'column',
  },
  header: {
    background: 'linear-gradient(135deg, #1a3c5e 0%, #2980b9 100%)',
    color: '#fff',
    padding: '16px 32px',
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    boxShadow: '0 2px 12px rgba(0,0,0,0.18)',
  },
  logo: {
    fontSize: '1.6rem',
    fontWeight: 800,
    letterSpacing: '0.5px',
  },
  headerRight: {
    display: 'flex',
    alignItems: 'center',
    gap: '12px',
  },
  statusTag: {
    background: 'rgba(255,255,255,0.15)',
    borderRadius: '20px',
    padding: '4px 14px',
    fontSize: '0.85rem',
    fontWeight: 600,
  },
  main: {
    flex: 1,
    maxWidth: '1100px',
    width: '100%',
    margin: '0 auto',
    padding: '10px 0',
  },
  footer: {
    textAlign: 'center',
    padding: '16px',
    color: '#7f8c8d',
    fontSize: '0.82rem',
    borderTop: '1px solid #dde',
  },
};

export default App;
