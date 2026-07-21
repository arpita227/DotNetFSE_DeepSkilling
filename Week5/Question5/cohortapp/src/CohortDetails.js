import React, { Component } from 'react';

// Step 8: Import the CSS Module
import styles from './CohortDetails.module.css';

class CohortDetails extends Component {
  render() {
    const { cohort } = this.props;

    // Step 10: green for "ongoing", blue for all other statuses
    const titleColor = cohort.status.toLowerCase() === 'ongoing' ? 'green' : 'blue';

    return (
      // Step 9: Apply the .box class from the CSS Module
      <div className={styles.box}>

        {/* Step 10: h3 uses inline style for dynamic color */}
        <h3 style={{ color: titleColor }}>{cohort.name}</h3>

        <dl>
          <dt>Trainer</dt>
          <dd>{cohort.trainer}</dd>

          <dt>Start Date</dt>
          <dd>{cohort.startDate}</dd>

          <dt>End Date</dt>
          <dd>{cohort.endDate}</dd>

          <dt>Status</dt>
          <dd>{cohort.status}</dd>

          <dt>Participants</dt>
          <dd>{cohort.participants}</dd>
        </dl>
      </div>
    );
  }
}

export default CohortDetails;
