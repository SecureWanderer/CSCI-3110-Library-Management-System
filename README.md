# CSCI-3110-Library-Management-System
## Project Proposal

Our web application is a library management system. This system allows users to browse the catalog and check in/out books. It also provides an employee page to view current checkouts, adding/removing/updating books, viewing overdue books, and removing loans from user accounts. It also provides administrators with the ability to add and remove employees.

## Features

### Everyone
- Browse the full catalog without signing in
- Search books by title, author, or ISBN as you type (AJAX)
- Filter by genre, show only available books, and sort by title or release date
- View a book's details (ISBN, authors, genres, location, condition, status) in a popup

### Patrons (signed in)
- Register, sign in, and sign out with ASP.NET Core Identity
- Check out an available book from the catalog without a page reload (AJAX)
- View your account and loan history, with overdue loans highlighted
- Return your own checked-out books
- Edit your first and last name

### Employees
- Employee dashboard with counts of users, employees, books checked out, and overdue loans
- Add books with authors (new authors are created automatically) and genres
- Look up, edit, and remove books by ID
- Manage genres: add and delete without a page reload (AJAX)
- View all books currently checked out, sorted by due date, with overdue loans highlighted
- View every user account and any user's loans

### Administrators
- Promote users to employees
- Remove employee access

### Web API
- REST endpoints for books, authors, genres, loans, and users under `/api/...`
- Reads are public; changes require the Employee role and an anti-forgery token

### Accessibility
- **Semantic Structure:** Pages use HTML tags correctly (header, nav, main, h1), which helps screen readers navigate the page.
- **Text Contrast:** The text has good contrast with the page background, making it easy to read.
- **aria-hidden:** The decorative logo icon is hidden from screen readers with aria-hidden.
- **Bootstrap:** Bootstrap components like modals have accessibility built in, such as closing with Escape and keeping keyboard focus inside the modal.
- **Labeled Forms:** Each input has a label.
- **Screen Reader Roles:** role="alert" and role="status" let screen readers announce error and success messages.

## AI Disclosure

AI was used in the making of this project. The code and logic in most areas were made by us, however, we did use AI to help when we were unsure of what to do or when errors occurred.
Some examples of how AI helped are:
- After getting an error "A possible object cycle was detected", AI was used to figure out the solution, which was utilizing DTOs in order prevent the Json encoder from looping between the navigation properties.
- General bug fixing.
- Generate better or new comments.
- Generating Seed Data to populate the database.
- AI was heavily used to style the project with it generating/modifying CSS and HTML. This was done because the main focus of this project was not on the website's design but the actual logic.
