import { Link, Route, Routes } from 'react-router'
import { pages } from './pages'
import { Dashboard } from '../features/dashboard/Dashboard'

export function WorkspaceRoutes() {
  return <Routes>
    <Route path="/" element={<Dashboard />} />
    {pages.slice(1).map(({ path, title, description, icon: Icon }) =>
      <Route key={path} path={path} element={<>
        <h1>{title}</h1>
        <section className="card placeholder">
          <Icon size={38} />
          {path === '/settings' ? <>
            <h2>Appearance</h2>
            <p>Use the theme switch in the top bar. Your choice is saved in this browser when local storage is available.</p>
          </> : <>
            <h2>Planned feature</h2>
            <p>{description}</p>
          </>}
          <Link to="/">Back to dashboard</Link>
        </section>
      </>} />)}
    <Route path="*" element={<section className="card placeholder">
      <h1>Page not found</h1><Link to="/">Back to dashboard</Link>
    </section>} />
  </Routes>
}
