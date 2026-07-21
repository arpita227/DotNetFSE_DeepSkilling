import React, { Component } from 'react';

// ── React Events Demonstrated ──────────────────────────────────────────────
//  1. Counter with Increment / Decrement buttons
//     - Increment calls MULTIPLE methods: increment() + sayHello()
//  2. "Say Welcome" button – passes argument to handler
//  3. Synthetic event OnPress – accesses event.target info
//  4. this keyword usage in class component
// ──────────────────────────────────────────────────────────────────────────

class EventExamples extends Component {

  constructor(props) {
    super(props);
    this.state = {
      counter: 0,
      message: '',
    };

    // Bind all handlers to 'this'
    this.increment   = this.increment.bind(this);
    this.decrement   = this.decrement.bind(this);
    this.sayHello    = this.sayHello.bind(this);
    this.handleIncrement = this.handleIncrement.bind(this);
    this.sayWelcome  = this.sayWelcome.bind(this);
    this.onPress     = this.onPress.bind(this);
  }

  // ── Method 1: increment counter ─────────────────────────────────────────
  increment() {
    this.setState(prevState => ({ counter: prevState.counter + 1 }));
  }

  // ── Method 2: say hello with static message ──────────────────────────────
  sayHello() {
    this.setState({ message: 'Hello! Welcome to React Event Handling!' });
  }

  // ── Increment button invokes MULTIPLE methods ────────────────────────────
  handleIncrement() {
    this.increment();
    this.sayHello();
  }

  // ── Decrement counter ────────────────────────────────────────────────────
  decrement() {
    this.setState(prevState => ({
      counter: prevState.counter - 1,
      message: '',
    }));
  }

  // ── Passing argument to event handler ────────────────────────────────────
  sayWelcome(greeting) {
    this.setState({ message: `${greeting} – Thanks for clicking the button!` });
  }

  // ── Synthetic Event handler ──────────────────────────────────────────────
  onPress(event) {
    // 'event' is React's SyntheticEvent wrapper around native DOM event
    this.setState({
      message: `I was clicked! (Button: "${event.target.innerText}" | Type: ${event.type})`,
    });
  }

  render() {
    return (
      <div style={s.card}>
        <h2 style={s.cardTitle}>⚡ React Event Handling Examples</h2>

        {/* ── Counter Display ───────────────────────────────────────── */}
        <div style={s.counterBox}>
          <span style={s.counterLabel}>Counter:</span>
          <span style={s.counterValue}>{this.state.counter}</span>
        </div>

        {/* ── 1. Increment – multiple methods ───────────────────────── */}
        <div style={s.row}>
          <button style={s.btnGreen} onClick={this.handleIncrement}>
            ▲ Increment
          </button>
          <button style={s.btnRed} onClick={this.decrement}>
            ▼ Decrement
          </button>
        </div>

        {/* ── 2. Argument to handler via arrow function ─────────────── */}
        <div style={s.row}>
          <button
            style={s.btnBlue}
            onClick={() => this.sayWelcome('Welcome')}
          >
            Say Welcome
          </button>
        </div>

        {/* ── 3. Synthetic Event – OnPress ─────────────────────────── */}
        <div style={s.row}>
          <button style={s.btnOrange} onClick={this.onPress}>
            OnPress – Synthetic Event
          </button>
        </div>

        {/* ── Message output ────────────────────────────────────────── */}
        {this.state.message && (
          <div style={s.messageBox}>
            💬 {this.state.message}
          </div>
        )}
      </div>
    );
  }
}

const s = {
  card: {
    background: '#fff',
    borderRadius: '12px',
    padding: '30px',
    boxShadow: '0 4px 16px rgba(0,0,0,0.08)',
    marginBottom: '30px',
  },
  cardTitle: {
    color: '#2c3e50',
    borderBottom: '2px solid #3498db',
    paddingBottom: '10px',
    marginBottom: '24px',
  },
  counterBox: {
    display: 'flex',
    alignItems: 'center',
    gap: '16px',
    marginBottom: '20px',
    background: '#f0f4f8',
    borderRadius: '8px',
    padding: '14px 20px',
  },
  counterLabel: {
    fontSize: '1.1rem',
    color: '#555',
    fontWeight: 600,
  },
  counterValue: {
    fontSize: '2rem',
    fontWeight: 800,
    color: '#2980b9',
  },
  row: {
    display: 'flex',
    gap: '12px',
    marginBottom: '14px',
  },
  btnGreen:  { ...btnBase, background: '#27ae60' },
  btnRed:    { ...btnBase, background: '#e74c3c' },
  btnBlue:   { ...btnBase, background: '#2980b9' },
  btnOrange: { ...btnBase, background: '#e67e22' },
  messageBox: {
    marginTop: '20px',
    background: '#eafaf1',
    border: '1px solid #27ae60',
    borderRadius: '8px',
    padding: '14px 18px',
    color: '#1e8449',
    fontWeight: 500,
    fontSize: '0.95rem',
  },
};

// Shared button base style
const btnBase = {
  color: '#fff',
  border: 'none',
  borderRadius: '7px',
  padding: '10px 22px',
  fontSize: '0.95rem',
  fontWeight: 600,
  cursor: 'pointer',
  letterSpacing: '0.3px',
};

export default EventExamples;
