import { NavLink } from 'react-router-dom';

export function AuthTabs() {
  return (
    <nav className="dw-tabs" aria-label="Account">
      <NavLink to="/login">Log in</NavLink>
      <NavLink to="/signup">Sign up</NavLink>
    </nav>
  );
}
