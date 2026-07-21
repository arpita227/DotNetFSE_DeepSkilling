import React from 'react';

// ── ES6 Features Demonstrated ─────────────────────────────────────────────
//  1. Destructuring – split one array into oddPlayers / evenPlayers
//  2. Spread operator (...) – merge two arrays into one
//  3. Arrow functions – used in map()
// ─────────────────────────────────────────────────────────────────────────

const allPlayers = [
  'Rohit Sharma',      // index 0 – even
  'Virat Kohli',       // index 1 – odd
  'Shikhar Dhawan',    // index 2 – even
  'Suryakumar Yadav',  // index 3 – odd
  'Hardik Pandya',     // index 4 – even
  'Rishabh Pant',      // index 5 – odd
  'Ravindra Jadeja',   // index 6 – even
  'Jasprit Bumrah',    // index 7 – odd
  'Mohammed Shami',    // index 8 – even
  'Kuldeep Yadav',     // index 9 – odd
  'Arshdeep Singh',    // index 10 – even
];

// ── Destructuring: separate odd-indexed and even-indexed players ──────────
const [p0, p1, p2, p3, p4, p5, p6, p7, p8, p9, p10] = allPlayers;

const evenPlayers = [p0, p2, p4, p6, p8, p10]; // Even Team (indices 0,2,4,6,8,10)
const oddPlayers  = [p1, p3, p5, p7, p9];       // Odd  Team (indices 1,3,5,7,9)

// ── Two separate squads ───────────────────────────────────────────────────
const T20Players = [
  'Rohit Sharma', 'Virat Kohli', 'Suryakumar Yadav',
  'Hardik Pandya', 'Jasprit Bumrah',
];

const RanjiTrophyPlayers = [
  'Prithvi Shaw', 'Sarfaraz Khan', 'Musheer Khan',
  'Ajinkya Rahane', 'Shivam Dube',
];

// ── Merge using Spread Operator ───────────────────────────────────────────
const mergedPlayers = [...T20Players, ...RanjiTrophyPlayers];

// ── Helper component for rendering a labelled player list ─────────────────
const PlayerList = ({ title, players, color }) => (
  <div style={{ marginBottom: '20px' }}>
    <h3 style={{ color, borderLeft: `4px solid ${color}`, paddingLeft: '10px' }}>
      {title}
    </h3>
    <ol style={styles.list}>
      {players.map((p, i) => (
        <li key={i} style={styles.listItem}>{p}</li>
      ))}
    </ol>
  </div>
);

function IndianPlayers() {
  return (
    <div style={styles.container}>
      <h2 style={styles.mainHeading}>🇮🇳 Indian Players</h2>

      {/* Section 1: Destructuring */}
      <section style={styles.section}>
        <h2 style={styles.sectionHeading}>
          📦 Destructuring – Odd & Even Team Players
        </h2>
        <div style={styles.row}>
          <div style={styles.col}>
            <PlayerList title="Even Team Players" players={evenPlayers} color="#27ae60" />
          </div>
          <div style={styles.col}>
            <PlayerList title="Odd Team Players" players={oddPlayers} color="#8e44ad" />
          </div>
        </div>
      </section>

      {/* Section 2: Spread / Merge */}
      <section style={styles.section}>
        <h2 style={styles.sectionHeading}>
          🔀 Spread Operator – Merged T20 + Ranji Trophy Players
        </h2>
        <div style={styles.row}>
          <div style={styles.col}>
            <PlayerList title="T20 Players" players={T20Players} color="#2980b9" />
          </div>
          <div style={styles.col}>
            <PlayerList title="Ranji Trophy Players" players={RanjiTrophyPlayers} color="#e67e22" />
          </div>
        </div>

        <PlayerList
          title={`Merged Squad (${mergedPlayers.length} players)`}
          players={mergedPlayers}
          color="#c0392b"
        />
      </section>
    </div>
  );
}

const styles = {
  container: {
    fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
    maxWidth: '720px',
    margin: '30px auto',
    padding: '0 20px',
  },
  mainHeading: {
    color: '#2c3e50',
    borderBottom: '3px solid #e74c3c',
    paddingBottom: '8px',
    marginBottom: '24px',
  },
  section: {
    background: '#fff',
    borderRadius: '10px',
    padding: '20px 24px',
    marginBottom: '24px',
    boxShadow: '0 2px 10px rgba(0,0,0,0.07)',
  },
  sectionHeading: {
    color: '#34495e',
    fontSize: '1.1rem',
    marginBottom: '16px',
    borderBottom: '1px solid #ecf0f1',
    paddingBottom: '8px',
  },
  row: {
    display: 'flex',
    gap: '20px',
    flexWrap: 'wrap',
  },
  col: {
    flex: '1',
    minWidth: '200px',
  },
  list: {
    paddingLeft: '20px',
    margin: '4px 0',
  },
  listItem: {
    padding: '4px 0',
    color: '#444',
    fontSize: '0.92rem',
  },
};

export default IndianPlayers;
