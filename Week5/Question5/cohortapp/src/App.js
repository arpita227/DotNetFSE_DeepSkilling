import React from 'react';
import CohortDetails from './CohortDetails';

// Sample cohort data — mix of ongoing and completed cohorts
const cohorts = [
  {
    id: 1,
    name: 'React Fundamentals - Batch A',
    trainer: 'Alice Johnson',
    startDate: '01-Mar-2025',
    endDate: '30-Apr-2025',
    status: 'Ongoing',
    participants: 25
  },
  {
    id: 2,
    name: 'Full Stack .NET - Batch B',
    trainer: 'Bob Williams',
    startDate: '15-Jan-2025',
    endDate: '15-Mar-2025',
    status: 'Completed',
    participants: 30
  },
  {
    id: 3,
    name: 'Cloud & DevOps - Batch C',
    trainer: 'Carol Smith',
    startDate: '10-Apr-2025',
    endDate: '10-Jun-2025',
    status: 'Ongoing',
    participants: 20
  },
  {
    id: 4,
    name: 'Data Science - Batch D',
    trainer: 'David Brown',
    startDate: '05-Nov-2024',
    endDate: '05-Feb-2025',
    status: 'Completed',
    participants: 18
  },
  {
    id: 5,
    name: 'Microservices - Batch E',
    trainer: 'Eva Martinez',
    startDate: '20-May-2025',
    endDate: '20-Jul-2025',
    status: 'Ongoing',
    participants: 22
  }
];

function App() {
  return (
    <div style={pageStyle}>
      <h1 style={headingStyle}>My Academy – Cohort Dashboard</h1>

      <section>
        <h2 style={sectionHeadingStyle}>🟢 Ongoing Cohorts</h2>
        <div>
          {cohorts
            .filter(c => c.status.toLowerCase() === 'ongoing')
            .map(c => <CohortDetails key={c.id} cohort={c} />)}
        </div>
      </section>

      <section style={{ marginTop: '30px' }}>
        <h2 style={sectionHeadingStyle}>🔵 Completed Cohorts</h2>
        <div>
          {cohorts
            .filter(c => c.status.toLowerCase() === 'completed')
            .map(c => <CohortDetails key={c.id} cohort={c} />)}
        </div>
      </section>
    </div>
  );
}

const pageStyle = {
  fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
  backgroundColor: '#f4f6f9',
  minHeight: '100vh',
  padding: '30px 40px'
};

const headingStyle = {
  color: '#2c3e50',
  borderBottom: '2px solid #3498db',
  paddingBottom: '10px',
  marginBottom: '24px'
};

const sectionHeadingStyle = {
  color: '#444',
  fontSize: '1.2rem',
  marginBottom: '12px'
};

export default App;
