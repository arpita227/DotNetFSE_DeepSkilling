import React, { Component } from 'react';

// ── BookDetails ────────────────────────────────────────────────────────────
// Conditional Rendering Technique: IF-ELSE (Element Variable)
// Shows a list of books. Uses an element variable to decide the "status"
// badge based on stock availability.
// Also demonstrates: key prop on list items, map() to render the list.
// ──────────────────────────────────────────────────────────────────────────

const books = [
  { id: 1, title: 'Clean Code',                 author: 'Robert C. Martin',  genre: 'Programming', inStock: true  },
  { id: 2, title: 'The Pragmatic Programmer',   author: 'Andrew Hunt',       genre: 'Programming', inStock: false },
  { id: 3, title: 'Design Patterns',            author: 'Gang of Four',      genre: 'Architecture',inStock: true  },
  { id: 4, title: 'You Don\'t Know JS',         author: 'Kyle Simpson',      genre: 'JavaScript',  inStock: false },
  { id: 5, title: 'Refactoring',                author: 'Martin Fowler',     genre: 'Programming', inStock: true  },
];

class BookDetails extends Component {

  constructor(props) {
    super(props);
    this.state = { showAll: true };  // toggle between inStock only / all
    this.toggle = this.toggle.bind(this);
  }

  toggle() {
    this.setState(prev => ({ showAll: !prev.showAll }));
  }

  render() {
    const { showAll } = this.state;

    // ── Technique 1: if-else + Element Variable ────────────────────────
    let toggleLabel;
    if (showAll) {
      toggleLabel = 'Show In-Stock Only';
    } else {
      toggleLabel = 'Show All Books';
    }

    // filter list using element variable logic
    const displayBooks = showAll ? books : books.filter(b => b.inStock);

    return (
      <div style={s.card}>
        <div style={s.cardHeader('#8e44ad')}>
          <h2 style={s.cardTitle}>📚 Book Details</h2>
          <span style={s.technique}>Technique: if-else · Element Variable · map() · key</span>
        </div>

        <div style={s.cardBody}>
          <button style={s.toggleBtn('#8e44ad')} onClick={this.toggle}>
            {toggleLabel}
          </button>

          {/* map() with key prop to render list */}
          <ul style={s.list}>
            {displayBooks.map(book => {

              // ── Element Variable for stock badge ─────────────────────
              let badge;
              if (book.inStock) {
                badge = <span style={s.badgeGreen}>In Stock</span>;
              } else {
                badge = <span style={s.badgeRed}>Out of Stock</span>;
              }

              return (
                <li key={book.id} style={s.listItem}>
                  <div style={s.itemMain}>
                    <strong style={s.itemTitle}>{book.title}</strong>
                    <span style={s.itemSub}>{book.author} · {book.genre}</span>
                  </div>
                  {badge}
                </li>
              );
            })}
          </ul>

          {/* ── Technique: && short-circuit – only shows when filtered ── */}
          {!showAll && (
            <p style={s.hint}>✅ Showing {displayBooks.length} in-stock books only.</p>
          )}
        </div>
      </div>
    );
  }
}

// ── BlogDetails ────────────────────────────────────────────────────────────
// Conditional Rendering Technique: TERNARY OPERATOR + && SHORT-CIRCUIT
// Shows blog posts. Ternary decides full post vs. preview. && shows a
// "No posts" message when the list is empty.
// ──────────────────────────────────────────────────────────────────────────

const blogs = [
  { id: 1, title: 'Getting Started with React',        author: 'Alice',   date: '10-Jan-2025', excerpt: 'React is a powerful JavaScript library...', content: 'React makes it painless to create interactive UIs. Design simple views for each state in your application, and React will efficiently update and render just the right components when your data changes.', published: true  },
  { id: 2, title: 'Understanding React Hooks',          author: 'Bob',     date: '18-Feb-2025', excerpt: 'Hooks are a new addition in React 16.8...', content: 'Hooks let you use state and other React features without writing a class. They were introduced to solve some problems with class components.', published: true  },
  { id: 3, title: 'State Management with Redux',        author: 'Carol',   date: '05-Mar-2025', excerpt: 'Redux is a predictable state container...', content: 'Redux helps you write applications that behave consistently, run in different environments, and are easy to test.', published: false },
  { id: 4, title: 'React Router v6 Deep Dive',          author: 'Dave',    date: '22-Apr-2025', excerpt: 'React Router v6 brings major changes...', content: 'React Router v6 uses nested routes, relative links, and greatly simplifies how you think about routing in React applications.', published: true  },
];

class BlogDetails extends Component {
  constructor(props) {
    super(props);
    // Track which blog ID is expanded
    this.state = { expandedId: null, publishedOnly: true };
    this.toggleExpand  = this.toggleExpand.bind(this);
    this.toggleFilter  = this.toggleFilter.bind(this);
  }

  toggleExpand(id) {
    this.setState(prev => ({ expandedId: prev.expandedId === id ? null : id }));
  }

  toggleFilter() {
    this.setState(prev => ({ publishedOnly: !prev.publishedOnly, expandedId: null }));
  }

  render() {
    const { expandedId, publishedOnly } = this.state;
    const displayed = publishedOnly ? blogs.filter(b => b.published) : blogs;

    return (
      <div style={s.card}>
        <div style={s.cardHeader('#2980b9')}>
          <h2 style={s.cardTitle}>📝 Blog Details</h2>
          <span style={s.technique}>Technique: Ternary · && short-circuit · map() · key</span>
        </div>

        <div style={s.cardBody}>
          <button style={s.toggleBtn('#2980b9')} onClick={this.toggleFilter}>
            {/* ── Ternary for button label ──────────────────────────── */}
            {publishedOnly ? 'Show All (incl. Drafts)' : 'Show Published Only'}
          </button>

          {/* ── && short-circuit: only show count when filtering ──────── */}
          {publishedOnly && (
            <p style={s.hint}>📢 Showing {displayed.length} published posts.</p>
          )}

          {/* ── && short-circuit: show "No posts" when list empty ─────── */}
          {displayed.length === 0 && (
            <p style={{ ...s.hint, color: '#e74c3c' }}>No posts available.</p>
          )}

          <ul style={s.list}>
            {displayed.map(blog => (
              <li key={blog.id} style={s.listItem}>
                <div style={s.itemMain}>
                  <strong style={s.itemTitle}>{blog.title}</strong>
                  <span style={s.itemSub}>{blog.author} · {blog.date}</span>

                  {/* ── Ternary: show full content or excerpt ─────────── */}
                  <p style={{ margin: '6px 0 0', fontSize: '0.88rem', color: '#555', lineHeight: '1.5' }}>
                    {expandedId === blog.id ? blog.content : blog.excerpt}
                  </p>

                  <button
                    style={s.readMoreBtn}
                    onClick={() => this.toggleExpand(blog.id)}
                  >
                    {expandedId === blog.id ? 'Read Less ▲' : 'Read More ▼'}
                  </button>
                </div>

                {/* ── Ternary badge: Published vs Draft ─────────────── */}
                {blog.published
                  ? <span style={s.badgeGreen}>Published</span>
                  : <span style={s.badgeYellow}>Draft</span>}
              </li>
            ))}
          </ul>
        </div>
      </div>
    );
  }
}

// ── CourseDetails ──────────────────────────────────────────────────────────
// Conditional Rendering Techniques:
//   1. SWITCH STATEMENT – to render different enrollment status
//   2. PREVENT RENDERING (return null) – hide component based on prop
//   3. TERNARY + && – for badge/label logic
// ──────────────────────────────────────────────────────────────────────────

const courses = [
  { id: 1, title: 'React Fundamentals',       instructor: 'John',  duration: '30 hrs', status: 'enrolled',   rating: 4.8 },
  { id: 2, title: '.NET Core Web API',         instructor: 'Sarah', duration: '40 hrs', status: 'completed',  rating: 4.6 },
  { id: 3, title: 'SQL & Database Design',     instructor: 'Mike',  duration: '25 hrs', status: 'available',  rating: 4.5 },
  { id: 4, title: 'Azure Cloud Fundamentals',  instructor: 'Lisa',  duration: '35 hrs', status: 'waitlisted', rating: 4.7 },
  { id: 5, title: 'DevOps with Docker',        instructor: 'Tom',   duration: '28 hrs', status: 'available',  rating: 4.9 },
];

// ── Helper: uses SWITCH for status badge ──────────────────────────────────
function StatusBadge({ status }) {
  // Technique: switch statement
  switch (status) {
    case 'enrolled':   return <span style={s.badgeBlue}>Enrolled</span>;
    case 'completed':  return <span style={s.badgeGreen}>Completed ✓</span>;
    case 'waitlisted': return <span style={s.badgeYellow}>Waitlisted</span>;
    case 'available':  return <span style={s.badgeGray}>Available</span>;
    default:           return <span style={s.badgeGray}>Unknown</span>;
  }
}

class CourseDetails extends Component {
  constructor(props) {
    super(props);
    this.state = { visible: true, filterStatus: 'all' };
    this.toggleVisibility = this.toggleVisibility.bind(this);
    this.setFilter        = this.setFilter.bind(this);
  }

  toggleVisibility() {
    this.setState(prev => ({ visible: !prev.visible }));
  }

  setFilter(status) {
    this.setState({ filterStatus: status });
  }

  render() {
    const { visible, filterStatus } = this.state;

    return (
      <div style={s.card}>
        <div style={s.cardHeader('#27ae60')}>
          <h2 style={s.cardTitle}>🎓 Course Details</h2>
          <span style={s.technique}>Technique: switch · return null · ternary · &&</span>
        </div>

        <div style={s.cardBody}>
          {/* ── Button to hide/show component (prevent rendering) ────── */}
          <button style={s.toggleBtn('#27ae60')} onClick={this.toggleVisibility}>
            {visible ? 'Hide Course List ▲' : 'Show Course List ▼'}
          </button>

          {/* ── Technique: PREVENT RENDERING – return null if not visible  */}
          {/* We simulate it inline; the component conditionally renders: */}
          {visible ? (
            <CourseList courses={courses} filterStatus={filterStatus} onFilter={this.setFilter} />
          ) : null /* returning null hides the content completely */}
        </div>
      </div>
    );
  }
}

// CourseList uses PREVENT RENDERING (return null) when list is empty
function CourseList({ courses, filterStatus, onFilter }) {
  const statuses = ['all', 'enrolled', 'completed', 'available', 'waitlisted'];

  const filtered = filterStatus === 'all'
    ? courses
    : courses.filter(c => c.status === filterStatus);

  // ── Technique: PREVENT RENDERING – return null for empty list ─────────
  if (filtered.length === 0) return null;

  return (
    <>
      {/* Filter tabs */}
      <div style={{ display: 'flex', gap: '8px', flexWrap: 'wrap', marginBottom: '14px' }}>
        {statuses.map(st => (
          <button
            key={st}
            style={{
              ...s.filterTab,
              background: filterStatus === st ? '#27ae60' : '#ecf0f1',
              color:      filterStatus === st ? '#fff'    : '#444',
            }}
            onClick={() => onFilter(st)}
          >
            {st.charAt(0).toUpperCase() + st.slice(1)}
          </button>
        ))}
      </div>

      <ul style={s.list}>
        {filtered.map(course => (
          <li key={course.id} style={s.listItem}>
            <div style={s.itemMain}>
              <strong style={s.itemTitle}>{course.title}</strong>
              <span style={s.itemSub}>
                {course.instructor} · {course.duration} · ⭐ {course.rating}
              </span>
              {/* && short-circuit: only show rating badge for highly-rated courses */}
              {course.rating >= 4.8 && (
                <span style={{ ...s.badgeBlue, marginLeft: 0, marginTop: '4px', display: 'inline-block' }}>
                  🏆 Top Rated
                </span>
              )}
            </div>
            {/* Switch statement badge */}
            <StatusBadge status={course.status} />
          </li>
        ))}
      </ul>
    </>
  );
}

// ── Shared Styles ──────────────────────────────────────────────────────────
const s = {
  card: {
    background: '#fff',
    borderRadius: '12px',
    marginBottom: '28px',
    boxShadow: '0 3px 14px rgba(0,0,0,0.08)',
    overflow: 'hidden',
  },
  cardHeader: (color) => ({
    background: color,
    padding: '16px 24px',
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    flexWrap: 'wrap',
    gap: '8px',
  }),
  cardTitle: {
    color: '#fff',
    margin: 0,
    fontSize: '1.2rem',
  },
  technique: {
    background: 'rgba(255,255,255,0.2)',
    color: '#fff',
    borderRadius: '20px',
    padding: '3px 12px',
    fontSize: '0.75rem',
    fontWeight: 600,
  },
  cardBody: {
    padding: '20px 24px',
  },
  toggleBtn: (color) => ({
    background: color,
    color: '#fff',
    border: 'none',
    borderRadius: '7px',
    padding: '9px 20px',
    fontSize: '0.88rem',
    fontWeight: 700,
    cursor: 'pointer',
    marginBottom: '14px',
  }),
  filterTab: {
    border: 'none',
    borderRadius: '20px',
    padding: '5px 14px',
    fontSize: '0.82rem',
    fontWeight: 600,
    cursor: 'pointer',
  },
  list: {
    listStyle: 'none',
    padding: 0,
    margin: 0,
  },
  listItem: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'flex-start',
    padding: '12px 0',
    borderBottom: '1px solid #ecf0f1',
    gap: '12px',
  },
  itemMain: {
    display: 'flex',
    flexDirection: 'column',
    gap: '3px',
    flex: 1,
  },
  itemTitle: {
    color: '#2c3e50',
    fontSize: '0.95rem',
  },
  itemSub: {
    color: '#7f8c8d',
    fontSize: '0.82rem',
  },
  hint: {
    color: '#27ae60',
    fontSize: '0.85rem',
    margin: '0 0 12px',
  },
  readMoreBtn: {
    background: 'none',
    border: 'none',
    color: '#2980b9',
    cursor: 'pointer',
    fontSize: '0.82rem',
    padding: '2px 0',
    fontWeight: 600,
  },
  badgeGreen:  { background: '#d4edda', color: '#155724', borderRadius: '20px', padding: '3px 10px', fontSize: '0.78rem', fontWeight: 700, whiteSpace: 'nowrap' },
  badgeRed:    { background: '#f8d7da', color: '#721c24', borderRadius: '20px', padding: '3px 10px', fontSize: '0.78rem', fontWeight: 700, whiteSpace: 'nowrap' },
  badgeBlue:   { background: '#cce5ff', color: '#004085', borderRadius: '20px', padding: '3px 10px', fontSize: '0.78rem', fontWeight: 700, whiteSpace: 'nowrap' },
  badgeYellow: { background: '#fff3cd', color: '#856404', borderRadius: '20px', padding: '3px 10px', fontSize: '0.78rem', fontWeight: 700, whiteSpace: 'nowrap' },
  badgeGray:   { background: '#e2e3e5', color: '#383d41', borderRadius: '20px', padding: '3px 10px', fontSize: '0.78rem', fontWeight: 700, whiteSpace: 'nowrap' },
};

export { BookDetails, BlogDetails, CourseDetails };
