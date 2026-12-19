import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import { useEffect, useState } from 'react';
import { Box, FolderOpen, Plus } from 'lucide-react';
import { Button, Card } from '../../components/ui';
import { PageHeader } from '../../components/shared/States';
import { ProjectPanel } from './ProjectPanel';
import { designs, listProjects, sources, statuses } from './projectsApi';
import './projects.css';
export function ProjectsPage() {
    const [panel, setPanel] = useState();
    const [version, setVersion] = useState(0);
    const [data, setData] = useState();
    const [failed, setFailed] = useState(false);
    function refresh() {
        setFailed(false);
        setData(undefined);
        setVersion(v => v + 1);
    }
    useEffect(() => {
        let current = true;
        listProjects(false).then(items => { if (current)
            setData(items); })
            .catch(() => { if (current)
            setFailed(true); });
        return () => { current = false; };
    }, [version]);
    return _jsxs("div", { className: "projects", children: [_jsxs("div", { className: "flex items-center justify-between flex-wrap gap-4 mb-5", children: [_jsx(PageHeader, { title: "Projects", subtitle: "Organize your designs, remixes and model links." }), _jsxs(Button, { className: "save", onClick: () => setPanel({ action: 'add' }), children: [_jsx(Plus, { size: 17 }), "Add project"] })] }), failed ? _jsxs(Card, { className: "placeholder", children: [_jsx("p", { role: "alert", children: "Could not load projects." }), _jsx(Button, { onClick: refresh, children: "Retry" })] }) : !data ? _jsx("p", { role: "status", children: "Loading projects\u2026" }) :
                !data.length ? _jsxs(Card, { className: "placeholder", children: [_jsx(FolderOpen, { size: 42 }), _jsx("h2", { children: "No projects yet" }), _jsx("p", { children: "Add your first design or a model you want to print." })] }) :
                    _jsx("div", { className: "project-grid", children: data.map(project => {
                            const d = project.details;
                            return _jsxs(Card, { className: "project-card", children: [_jsxs("div", { className: "model-preview", children: [_jsx(Box, { size: 48, strokeWidth: 1.3 }), _jsx("span", { children: d.status === 'Archived' ? d.status : statuses[d.status] })] }), _jsxs("small", { children: [designs[d.design], d.source && ' · ' + sources[d.source]] }), _jsx("h2", { children: d.title }), d.author && _jsxs("p", { children: ["By ", d.author] }), _jsxs("div", { className: "project-actions", children: [_jsx(Button, { onClick: () => setPanel({ action: 'details', project }), children: "Details" }), _jsx(Button, { onClick: () => setPanel({ action: 'edit', project }), children: "Edit" })] })] }, project.id);
                        }) }), panel && _jsx(ProjectPanel, { panel: panel, close: () => setPanel(undefined), saved: () => {
                    setPanel(undefined);
                    refresh();
                } })] });
}
