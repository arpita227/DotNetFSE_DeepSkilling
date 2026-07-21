import React from 'react';
import '../Stylesheets/mystyle.css';

// Function component that accepts Name, School, Total, and Goal as props
// and calculates the average score percentage.
function CalculateScore(props) {
  const { Name, School, Total, Goal } = props;

  // Average score as a percentage of the total marks
  const averageScore = ((Goal / Total) * 100).toFixed(2);

  // Simple grade logic
  let grade = '';
  if (averageScore >= 90) grade = 'Grade: A+';
  else if (averageScore >= 75) grade = 'Grade: A';
  else if (averageScore >= 60) grade = 'Grade: B';
  else if (averageScore >= 50) grade = 'Grade: C';
  else grade = 'Grade: F';

  return (
    <div className="container">
      <h2>Student Score Calculator</h2>

      <div className="info-row">
        <span>Student Name</span>
        <span>{Name}</span>
      </div>

      <div className="info-row">
        <span>School</span>
        <span>{School}</span>
      </div>

      <div className="info-row">
        <span>Total Marks</span>
        <span>{Total}</span>
      </div>

      <div className="info-row">
        <span>Score Obtained</span>
        <span>{Goal}</span>
      </div>

      <div className="score-result">
        Average Score: {averageScore}%
        <div className="grade">{grade}</div>
      </div>
    </div>
  );
}

export default CalculateScore;
