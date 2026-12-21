import { Link, Route, Routes, useLocation } from 'react-router'
import { Evaluations } from '../features/ai/Evaluations'
import { Diagnostics } from '../features/ai/Diagnostics'
import { CreatorStudio } from '../features/creator-studio/CreatorStudio'
import { PrintDoctor } from '../features/doctor/PrintDoctor'
import { PricingPage } from '../features/pricing/PricingPage'
import { JobsPage } from '../features/jobs/JobsPage'
import { ProjectsPage } from '../features/projects/ProjectsPage'
import { FilamentsPage } from '../features/filaments/FilamentsPage'
import { PrintersPage } from '../features/printers/PrintersPage'
import { pages } from './pages'
import { Dashboard } from '../features/dashboard/Dashboard'

export function WorkspaceRoutes() {
  const create = useLocation().state?.create === true
  return <Routes>
    {import.meta.env.DEV && <Route path="/ai-evaluation" element={<Evaluations />} />}
    {import.meta.env.DEV && <Route path="/ai-diagnostics" element={<Diagnostics />} />}
    <Route path="/" element={<Dashboard />} />
    <Route path="/printers" element={<PrintersPage create={create} />} />
    <Route path="/creator-studio" element={<CreatorStudio />} />
    <Route path="/cost-calculator" element={<PricingPage />} />
    <Route path="/print-doctor" element={<PrintDoctor />} />
    <Route path="/print-jobs" element={<JobsPage create={create} />} />
    <Route path="/projects" element={<ProjectsPage create={create} />} />
    <Route path="/filaments" element={<FilamentsPage create={create} />} />
    {pages.slice(1).filter(page => !['/print-doctor', '/creator-studio', '/cost-calculator', '/print-jobs', '/printers', '/filaments', '/projects'].includes(page.path)).map(({ path, title, description, icon: Icon }) =>
      <Route key={path} path={path} element={<>
        <h1>{title}</h1>
        <section className="card placeholder">
          <Icon size={38} />
          {path === '/settings' ? <>
            <h2>Appearance</h2>
            {import.meta.env.DEV && <Link to="/ai-evaluation">AI Evaluation · Development</Link>}
            {import.meta.env.DEV && <Link to="/ai-diagnostics">AI diagnostics · Development</Link>}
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
