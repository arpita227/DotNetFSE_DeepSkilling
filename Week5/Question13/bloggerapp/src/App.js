import React, { Component } from 'react';
import { BookDetails, BlogDetails, CourseDetails } from './Components';

// ── App – Root component ───────────────────────────────────────────────────
// Renders all 3 components.
// Also demonstrates: SWITCH-based tab navigation to show one at a time
// as an extra conditional rendering example at the App level.
// ──────────────────────────────────────────────────────────────────────────

class App extends Component {

  constructor(props) {
    super(props);
    // 'all' shows all three; 'books' | 'blogs' | 'courses' shows one
    this.state = { activeTab: 'all' };
    this.setTab = this.setTab.bind(this);
  }

  setTab(tab) { this.setState({ activeTab: tab }); }

  render() {
    const { activeTab } = this.state;
    const tabs = ['all', 'books', 'blogs', 'courses'];

    // ── SWITCH: choose which components to render based on activeTab ──────
    let content;
    switch (activeTab) {
      case 'books':
        content = <BookDetails />;
        break;
      case 'blogs':
        content = <BlogDetails />;
        break;
      case 'courses':
        content = <CourseDetails />;
        break;
      case 'all':
      default:
        content = (
          <>
            <BookDetails />
            <BlogDetails />
            <CourseDetails />
          </>
        );
    }

    return (
      <div style={styles.app}>

        {/* ── Header ──────────────────────────────────────────────────── */}
        <header style={styles.header}>
          <h1 style={styles.title}>📰 Blogger App</h1>
          <p style={styles.subtitle}>
            Conditional Rendering Demo — Books · Blogs · Courses
          </p>
        </header>

        {/* ── Tab Navigation ──────────────────────────────────────────── */}
        <nav style={styles.nav}>
          {tabs.map(tab => (
            <button
              key={tab}
              style={{
                ...styles.tab,
                background: activeTab === tab ? '#2980b9' : '#ecf0f1',
                color:      activeTab === tab ? '#fff'    : '#444',
                borderBottom: activeTab === tab ? '3px solid #1a5276' : '3px solid transparent',
              }}
              onClick={() => this.setTab(tab)}
            >
              {tab === 'all'     ? '📋 All'     : ''}
              {tab === 'books'   ? '📚 Books'   : ''}
              {tab === 'blogs'   ? '📝 Blogs'   : ''}
              {tab === 'courses' ? '🎓 Courses' : ''}
            </button>
          ))}
        </nav>

        {/* ── Main Content – rendered via switch ─────────────────────── */}
        <main style={styles.main}>
          {content}
        </main>

        <footer style={styles.footer}>
          Conditional Rendering Techniques: if-else · Element Variable · Ternary · && short-circuit · switch · return null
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
  },
  header: {
    background: 'linear-gradient(135deg, #1a3c5e 0%, #2980b9 100%)',
    color: '#fff',
    padding: '28px 40px',
    textAlign: 'center',
  },
  title: {
    margin: 0,
    fontSize: '2rem',
  },
  subtitle: {
    margin: '8px 0 0',
    opacity: 0.85,
    fontSize: '0.95rem',
  },
  nav: {
    display: 'flex',
    justifyContent: 'center',
    gap: '8px',
    padding: '16px 20px',
    background: '#fff',
    boxShadow: '0 2px 8px rgba(0,0,0,0.06)',
  },
  tab: {
    border: 'none',
    borderRadius: '7px 7px 0 0',
    padding: '10px 24px',
    fontSize: '0.9rem',
    fontWeight: 700,
    cursor: 'pointer',
    transition: 'all 0.2s ease',
  },
  main: {
    maxWidth: '900px',
    margin: '30px auto',
    padding: '0 20px',
  },
  footer: {
    textAlign: 'center',
    padding: '16px',
    color: '#7f8c8d',
    fontSize: '0.78rem',
    borderTop: '1px solid #dde',
    background: '#fff',
  },
};

export default App;
