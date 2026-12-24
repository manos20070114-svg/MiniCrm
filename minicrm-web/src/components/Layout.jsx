import { NavLink, Outlet } from 'react-router-dom'
import Icon from './Icon.jsx'

const NAV = [
  { to: '/', label: 'Dashboard', icon: 'dashboard', end: true },
  { to: '/contacts', label: 'Contacts', icon: 'users' },
  { to: '/send', label: 'Send notification', icon: 'send' },
]

// The frame around every page: sidebar on the left, the page (<Outlet />) on the right.
export default function Layout() {
  return (
    <div className="shell">
      <nav className="sidebar" aria-label="Main">
        <div className="brand">
          <span className="brand-mark">M</span>
          minicrm
        </div>
        {NAV.map((item) => (
          <NavLink key={item.to} to={item.to} end={item.end}
            className={({ isActive }) => `nav-link${isActive ? ' active' : ''}`}>
            <Icon name={item.icon} />
            <span>{item.label}</span>
          </NavLink>
        ))}
      </nav>
      <main className="content">
        <Outlet />
      </main>
    </div>
  )
}
