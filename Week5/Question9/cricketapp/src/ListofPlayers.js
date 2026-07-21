import React from 'react';

// ── ES6 Features Demonstrated ──────────────────────────────────────────────
//  1. Array of objects (player data)
//  2. map()  – render each player's name + score
//  3. Arrow functions – used in map() and filter()
//  4. filter() – pick players whose score is below 70
// ──────────────────────────────────────────────────────────────────────────

const players = [
  { name: 'Rohit Sharma',    score: 83 },
  { name: 'Shikhar Dhawan',  score: 45 },
  { name: 'Virat Kohli',     score: 95 },
  { name: 'Suryakumar Yadav',score: 62 },
  { name: 'Hardik Pandya',   score: 78 },
  { name: 'Rishabh Pant',    score: 55 },
  { name: 'Ravindra Jadeja', score: 40 },
  { name: 'Jasprit Bumrah',  score: 18 },
  { name: 'Mohammed Shami',  score: 22 },
  { name: 'Kuldeep Yadav',   score: 30 },
  { name: 'Arshdeep Singh',  score: 15 },
];

// Arrow function – filter players with score below 70
const lowScorers = players.filter(player => player.score < 70);

function ListofPlayers() {
  return (
    <div style={styles.container}>
      <h2 style={styles.heading}>🏏 List of Players (All 11)</h2>

      {/* map() with arrow function to render all players */}
      <table style={styles.table}>
        <thead>
          <tr style={styles.theadRow}>
            <th style={styles.th}>#</th>
            <th style={styles.th}>Player Name</th>
            <th style={styles.th}>Score</th>
          </tr>
        </thead>
        <tbody>
          {players.map((player, index) => (
            <tr key={index} style={index % 2 === 0 ? styles.evenRow : styles.oddRow}>
              <td style={styles.td}>{index + 1}</td>
              <td style={styles.td}>{player.name}</td>
              <td style={{ ...styles.td, color: player.score < 70 ? '#e74c3c' : '#27ae60', fontWeight: 600 }}>
                {player.score}
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      <h2 style={{ ...styles.heading, marginTop: '30px' }}>
        ⚠️ Players with Score Below 70 (Arrow Function + filter)
      </h2>
      <table style={styles.table}>
        <thead>
          <tr style={styles.theadRow}>
            <th style={styles.th}>#</th>
            <th style={styles.th}>Player Name</th>
            <th style={styles.th}>Score</th>
          </tr>
        </thead>
        <tbody>
          {lowScorers.map((player, index) => (
            <tr key={index} style={styles.evenRow}>
              <td style={styles.td}>{index + 1}</td>
              <td style={styles.td}>{player.name}</td>
              <td style={{ ...styles.td, color: '#e74c3c', fontWeight: 600 }}>{player.score}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

const styles = {
  container: {
    fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
    maxWidth: '640px',
    margin: '30px auto',
    padding: '0 20px',
  },
  heading: {
    color: '#2c3e50',
    borderBottom: '2px solid #3498db',
    paddingBottom: '8px',
  },
  table: {
    width: '100%',
    borderCollapse: 'collapse',
    marginTop: '12px',
    boxShadow: '0 2px 8px rgba(0,0,0,0.08)',
    borderRadius: '8px',
    overflow: 'hidden',
  },
  theadRow: {
    backgroundColor: '#2980b9',
    color: '#fff',
  },
  th: {
    padding: '10px 16px',
    textAlign: 'left',
    fontSize: '0.9rem',
    letterSpacing: '0.5px',
  },
  td: {
    padding: '9px 16px',
    fontSize: '0.9rem',
    color: '#333',
  },
  evenRow: { backgroundColor: '#f4f8fb' },
  oddRow:  { backgroundColor: '#ffffff' },
};

export default ListofPlayers;
