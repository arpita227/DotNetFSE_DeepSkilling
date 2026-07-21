import React from 'react';
import CalculateScore from './Components/CalculateScore';

function App() {
  return (
    <div>
      <CalculateScore
        Name="John Smith"
        School="Springfield High School"
        Total={500}
        Goal={425}
      />
    </div>
  );
}

export default App;
