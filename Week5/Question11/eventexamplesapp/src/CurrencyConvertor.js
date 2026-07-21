import React, { Component } from 'react';

// ── CurrencyConvertor Component ────────────────────────────────────────────
//  Converts Indian Rupees (INR) to Euro (EUR)
//  1 EUR = approx. 90 INR (fixed rate for demo)
//  Handles:
//    - onChange event on the input field (controlled component)
//    - onClick event on Convert button → handleSubmit()
// ──────────────────────────────────────────────────────────────────────────

const INR_TO_EUR_RATE = 90; // 1 EUR = 90 INR

class CurrencyConvertor extends Component {

  constructor(props) {
    super(props);
    this.state = {
      rupees:      '',
      euros:       null,
      errorMsg:    '',
    };

    this.handleChange = this.handleChange.bind(this);
    this.handleSubmit = this.handleSubmit.bind(this);
    this.handleReset  = this.handleReset.bind(this);
  }

  // onChange – controlled input
  handleChange(event) {
    this.setState({ rupees: event.target.value, euros: null, errorMsg: '' });
  }

  // onClick (Convert button) – handleSubmit performs conversion
  handleSubmit(event) {
    event.preventDefault();

    const amount = parseFloat(this.state.rupees);

    if (isNaN(amount) || amount <= 0) {
      this.setState({ errorMsg: '⚠️ Please enter a valid positive amount in Rupees.' });
      return;
    }

    const converted = (amount / INR_TO_EUR_RATE).toFixed(4);
    this.setState({ euros: converted, errorMsg: '' });
  }

  handleReset() {
    this.setState({ rupees: '', euros: null, errorMsg: '' });
  }

  render() {
    const { rupees, euros, errorMsg } = this.state;

    return (
      <div style={s.card}>
        <h2 style={s.cardTitle}>💱 Currency Convertor – INR → EUR</h2>
        <p style={s.rateNote}>Exchange Rate: 1 EUR = ₹{INR_TO_EUR_RATE}</p>

        <form onSubmit={this.handleSubmit}>

          {/* ── Controlled Input ───────────────────────────────────── */}
          <div style={s.formGroup}>
            <label style={s.label} htmlFor="rupees">Amount in Indian Rupees (₹)</label>
            <input
              id="rupees"
              type="number"
              min="1"
              placeholder="e.g. 10000"
              value={rupees}
              onChange={this.handleChange}
              style={s.input}
            />
          </div>

          {/* ── Buttons ───────────────────────────────────────────── */}
          <div style={s.btnRow}>
            <button type="submit" style={s.btnConvert}>
              Convert to Euro
            </button>
            <button type="button" style={s.btnReset} onClick={this.handleReset}>
              Reset
            </button>
          </div>

        </form>

        {/* ── Error Message ─────────────────────────────────────── */}
        {errorMsg && (
          <div style={s.error}>{errorMsg}</div>
        )}

        {/* ── Result ────────────────────────────────────────────── */}
        {euros !== null && !errorMsg && (
          <div style={s.result}>
            <span style={s.resultLabel}>₹ {parseFloat(rupees).toLocaleString('en-IN')}</span>
            <span style={s.arrow}>→</span>
            <span style={s.resultValue}>€ {euros}</span>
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
  },
  cardTitle: {
    color: '#2c3e50',
    borderBottom: '2px solid #f39c12',
    paddingBottom: '10px',
    marginBottom: '6px',
  },
  rateNote: {
    color: '#7f8c8d',
    fontSize: '0.85rem',
    marginBottom: '20px',
  },
  formGroup: {
    marginBottom: '18px',
  },
  label: {
    display: 'block',
    fontWeight: 600,
    color: '#34495e',
    marginBottom: '8px',
    fontSize: '0.95rem',
  },
  input: {
    width: '100%',
    padding: '11px 14px',
    border: '1.5px solid #bdc3c7',
    borderRadius: '7px',
    fontSize: '1rem',
    outline: 'none',
    boxSizing: 'border-box',
    transition: 'border-color 0.2s',
  },
  btnRow: {
    display: 'flex',
    gap: '12px',
  },
  btnConvert: {
    background: '#f39c12',
    color: '#fff',
    border: 'none',
    borderRadius: '7px',
    padding: '11px 26px',
    fontSize: '0.95rem',
    fontWeight: 700,
    cursor: 'pointer',
  },
  btnReset: {
    background: '#ecf0f1',
    color: '#555',
    border: '1px solid #bdc3c7',
    borderRadius: '7px',
    padding: '11px 20px',
    fontSize: '0.95rem',
    fontWeight: 600,
    cursor: 'pointer',
  },
  error: {
    marginTop: '16px',
    background: '#fdecea',
    border: '1px solid #e74c3c',
    borderRadius: '7px',
    padding: '12px 16px',
    color: '#c0392b',
    fontSize: '0.9rem',
  },
  result: {
    marginTop: '20px',
    display: 'flex',
    alignItems: 'center',
    gap: '16px',
    background: '#eafaf1',
    border: '1px solid #27ae60',
    borderRadius: '10px',
    padding: '18px 24px',
  },
  resultLabel: {
    fontSize: '1.4rem',
    fontWeight: 700,
    color: '#2c3e50',
  },
  arrow: {
    fontSize: '1.6rem',
    color: '#7f8c8d',
  },
  resultValue: {
    fontSize: '1.8rem',
    fontWeight: 800,
    color: '#27ae60',
  },
};

export default CurrencyConvertor;
