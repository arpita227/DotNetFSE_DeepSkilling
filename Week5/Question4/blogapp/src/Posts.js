import React, { Component } from 'react';
import Post from './Post';

class Posts extends Component {

  // Step 5: Initialize state with an empty list of Post objects
  constructor(props) {
    super(props);
    this.state = {
      posts: []
    };
  }

  // Step 6: loadPosts() – Fetch posts from JSONPlaceholder API and update state
  loadPosts() {
    fetch('https://jsonplaceholder.typicode.com/posts')
      .then(response => response.json())
      .then(data => {
        const posts = data.map(
          item => new Post(item.userId, item.id, item.title, item.body)
        );
        this.setState({ posts });
      })
      .catch(error => {
        alert('Error fetching posts: ' + error.message);
      });
  }

  // Step 7: componentDidMount() – Called after the component is mounted to the DOM
  componentDidMount() {
    this.loadPosts();
  }

  // Step 9: componentDidCatch() – Catches errors in child component tree
  componentDidCatch(error, info) {
    alert('An error occurred: ' + error.message);
    console.error('Error caught by componentDidCatch:', error, info);
  }

  // Step 8: render() – Display each post's title (h2) and body (p)
  render() {
    return (
      <div style={styles.container}>
        <h1 style={styles.heading}>Blog Posts</h1>
        {this.state.posts.length === 0 ? (
          <p style={styles.loading}>Loading posts...</p>
        ) : (
          this.state.posts.map(post => (
            <div key={post.id} style={styles.card}>
              <h2 style={styles.title}>{post.title}</h2>
              <p style={styles.body}>{post.body}</p>
            </div>
          ))
        )}
      </div>
    );
  }
}

// Inline styles for a clean layout
const styles = {
  container: {
    maxWidth: '760px',
    margin: '40px auto',
    fontFamily: "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif",
    padding: '0 20px'
  },
  heading: {
    textAlign: 'center',
    color: '#2c3e50',
    marginBottom: '30px',
    fontSize: '2rem'
  },
  loading: {
    textAlign: 'center',
    color: '#7f8c8d',
    fontSize: '1.1rem'
  },
  card: {
    background: '#ffffff',
    borderRadius: '10px',
    boxShadow: '0 2px 12px rgba(0,0,0,0.08)',
    padding: '20px 28px',
    marginBottom: '20px',
    borderLeft: '5px solid #3498db'
  },
  title: {
    fontSize: '1.1rem',
    color: '#2980b9',
    textTransform: 'capitalize',
    marginBottom: '8px'
  },
  body: {
    fontSize: '0.95rem',
    color: '#555',
    lineHeight: '1.6'
  }
};

export default Posts;
