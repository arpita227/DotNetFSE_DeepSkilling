import React from 'react';

// Sample flight data shown to all users (guest + logged-in)
const flights = [
  { id: 1, from: 'Delhi (DEL)',   to: 'Mumbai (BOM)',   dep: '06:00', arr: '08:10', airline: 'IndiGo',     seats: 42, price: 4500 },
  { id: 2, from: 'Mumbai (BOM)', to: 'Bangalore (BLR)', dep: '09:30', arr: '11:00', airline: 'Air India',   seats: 15, price: 3800 },
  { id: 3, from: 'Chennai (MAA)',  to: 'Kolkata (CCU)',  dep: '13:15', arr: '15:45', airline: 'SpiceJet',    seats: 8,  price: 5200 },
  { id: 4, from: 'Hyderabad (HYD)',to: 'Delhi (DEL)',   dep: '17:00', arr: '19:30', airline: 'Vistara',     seats: 30, price: 6100 },
  { id: 5, from: 'Pune (PNQ)',    to: 'Goa (GOI)',      dep: '20:45', arr: '21:50', airline: 'Go First',    seats: 3,  price: 2900 },
];

// ── GuestPage ──────────────────────────────────────────────────────────────
// Shown when isLoggedIn = false
// Displays flight table but Book button is DISABLED with a login prompt
// ──────────────────────────────────────────────────────────────────────────
function GuestPage({ onLogin }) {
  return (
    <div style={s.page}>
      {/* Guest Banner */}
      <div style={s.guestBanner}>
        <span>👤 You are browsing as a <strong>Guest</strong>. Login to book tickets.</span>
        <button style={s.loginBtn} onClick={onLogin}>Login</button>
      </div>

      <h2 style={s.sectionTitle}>✈️ Available Flights</h2>
      <FlightTable isLoggedIn={false} />
    </div>
  );
}

// ── UserPage ───────────────────────────────────────────────────────────────
// Shown when isLoggedIn = true
// Same flight table but Book button is ENABLED
// ──────────────────────────────────────────────────────────────────────────
function UserPage({ onLogout }) {
  return (
    <div style={s.page}>
      {/* User Welcome Banner */}
      <div style={s.userBanner}>
        <span>👋 Welcome back, <strong>User!</strong> You can now book tickets.</span>
        <button style={s.logoutBtn} onClick={onLogout}>Logout</button>
      </div>

      <h2 style={s.sectionTitle}>✈️ Available Flights – Book Your Seat</h2>
      <FlightTable isLoggedIn={true} />
    </div>
  );
}

// ── FlightTable ────────────────────────────────────────────────────────────
// Shared table – Book button enabled only for logged-in users
// ──────────────────────────────────────────────────────────────────────────
function FlightTable({ isLoggedIn }) {
  function handleBook(flight) {
    alert(`🎫 Ticket Booked!\n\nFlight : ${flight.airline}\nFrom   : ${flight.from}\nTo     : ${flight.to}\nPrice  : ₹${flight.price}`);
  }

  return (
    <div style={s.tableWrapper}>
      <table style={s.table}>
        <thead>
          <tr style={s.thead}>
            <th style={s.th}>#</th>
            <th style={s.th}>Airline</th>
            <th style={s.th}>From</th>
            <th style={s.th}>To</th>
            <th style={s.th}>Departure</th>
            <th style={s.th}>Arrival</th>
            <th style={s.th}>Seats</th>
            <th style={s.th}>Price (₹)</th>
            <th style={s.th}>Action</th>
          </tr>
        </thead>
        <tbody>
          {flights.map((f, i) => (
            <tr key={f.id} style={i % 2 === 0 ? s.rowEven : s.rowOdd}>
              <td style={s.td}>{f.id}</td>
              <td style={s.td}>{f.airline}</td>
              <td style={s.td}>{f.from}</td>
              <td style={s.td}>{f.to}</td>
              <td style={s.td}>{f.dep}</td>
              <td style={s.td}>{f.arr}</td>
              <td style={{ ...s.td, color: f.seats <= 5 ? '#e74c3c' : '#27ae60', fontWeight: 700 }}>
                {f.seats}
              </td>
              <td style={{ ...s.td, fontWeight: 700 }}>₹{f.price.toLocaleString('en-IN')}</td>
              <td style={s.td}>
                {/* ── Conditional Rendering: button state depends on isLoggedIn ── */}
                {isLoggedIn ? (
                  <button style={s.bookBtn} onClick={() => handleBook(f)}>
                    Book Now
                  </button>
                ) : (
                  <button style={s.disabledBtn} disabled title="Please login to book">
                    Login to Book
                  </button>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

// ── Shared Styles ────────────────────────────────────────────────────────
const s = {
  page: {
    fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
    padding: '24px 30px',
  },
  guestBanner: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    background: '#fff3cd',
    border: '1px solid #ffc107',
    borderRadius: '8px',
    padding: '14px 20px',
    marginBottom: '24px',
    color: '#856404',
    fontSize: '0.95rem',
  },
  userBanner: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    background: '#d4edda',
    border: '1px solid #28a745',
    borderRadius: '8px',
    padding: '14px 20px',
    marginBottom: '24px',
    color: '#155724',
    fontSize: '0.95rem',
  },
  loginBtn: {
    background: '#2980b9',
    color: '#fff',
    border: 'none',
    borderRadius: '6px',
    padding: '8px 22px',
    fontSize: '0.9rem',
    fontWeight: 700,
    cursor: 'pointer',
  },
  logoutBtn: {
    background: '#e74c3c',
    color: '#fff',
    border: 'none',
    borderRadius: '6px',
    padding: '8px 22px',
    fontSize: '0.9rem',
    fontWeight: 700,
    cursor: 'pointer',
  },
  sectionTitle: {
    color: '#2c3e50',
    borderLeft: '4px solid #2980b9',
    paddingLeft: '12px',
    marginBottom: '16px',
  },
  tableWrapper: {
    overflowX: 'auto',
    borderRadius: '10px',
    boxShadow: '0 2px 12px rgba(0,0,0,0.08)',
  },
  table: {
    width: '100%',
    borderCollapse: 'collapse',
    background: '#fff',
    borderRadius: '10px',
    overflow: 'hidden',
  },
  thead: {
    background: 'linear-gradient(90deg, #1a3c5e, #2980b9)',
    color: '#fff',
  },
  th: {
    padding: '12px 14px',
    textAlign: 'left',
    fontSize: '0.85rem',
    fontWeight: 600,
    letterSpacing: '0.4px',
    whiteSpace: 'nowrap',
  },
  td: {
    padding: '11px 14px',
    fontSize: '0.88rem',
    color: '#333',
    whiteSpace: 'nowrap',
  },
  rowEven: { background: '#f4f8fb' },
  rowOdd:  { background: '#ffffff' },
  bookBtn: {
    background: '#27ae60',
    color: '#fff',
    border: 'none',
    borderRadius: '6px',
    padding: '7px 16px',
    fontSize: '0.82rem',
    fontWeight: 700,
    cursor: 'pointer',
  },
  disabledBtn: {
    background: '#bdc3c7',
    color: '#7f8c8d',
    border: 'none',
    borderRadius: '6px',
    padding: '7px 16px',
    fontSize: '0.82rem',
    fontWeight: 600,
    cursor: 'not-allowed',
  },
};

export { GuestPage, UserPage };
