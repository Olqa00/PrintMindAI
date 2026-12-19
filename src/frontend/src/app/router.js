import { jsx as _jsx, Fragment as _Fragment, jsxs as _jsxs } from "react/jsx-runtime";
import { Link, Route, Routes } from 'react-router';
import { ProjectsPage } from '../features/projects/ProjectsPage';
import { FilamentsPage } from '../features/filaments/FilamentsPage';
import { PrintersPage } from '../features/printers/PrintersPage';
import { pages } from './pages';
import { Dashboard } from '../features/dashboard/Dashboard';
export function WorkspaceRoutes() {
    return _jsxs(Routes, { children: [_jsx(Route, { path: "/", element: _jsx(Dashboard, {}) }), _jsx(Route, { path: "/printers", element: _jsx(PrintersPage, {}) }), _jsx(Route, { path: "/projects", element: _jsx(ProjectsPage, {}) }), _jsx(Route, { path: "/filaments", element: _jsx(FilamentsPage, {}) }), pages.slice(1).filter(page => !['/printers', '/filaments', '/projects'].includes(page.path)).map(({ path, title, description, icon: Icon }) => _jsx(Route, { path: path, element: _jsxs(_Fragment, { children: [_jsx("h1", { children: title }), _jsxs("section", { className: "card placeholder", children: [_jsx(Icon, { size: 38 }), path === '/settings' ? _jsxs(_Fragment, { children: [_jsx("h2", { children: "Appearance" }), _jsx("p", { children: "Use the theme switch in the top bar. Your choice is saved in this browser when local storage is available." })] }) : _jsxs(_Fragment, { children: [_jsx("h2", { children: "Planned feature" }), _jsx("p", { children: description })] }), _jsx(Link, { to: "/", children: "Back to dashboard" })] })] }) }, path)), _jsx(Route, { path: "*", element: _jsxs("section", { className: "card placeholder", children: [_jsx("h1", { children: "Page not found" }), _jsx(Link, { to: "/", children: "Back to dashboard" })] }) })] });
}
