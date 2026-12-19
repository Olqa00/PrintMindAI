import { jsx as _jsx, jsxs as _jsxs, Fragment as _Fragment } from "react/jsx-runtime";
import { useEffect, useRef, useState } from 'react';
import { ExternalLink, X } from 'lucide-react';
import { Button } from '../../components/ui';
import { ProjectForm } from './ProjectForm';
import { request, designs, sources, statuses } from './projectsApi';
function ExternalModel({ url, label }) {
    if (!url || !URL.canParse(url))
        return null;
    const link = new URL(url);
    if (link.protocol !== 'https:' || link.username || link.password)
        return null;
    return _jsxs("a", { target: "_blank", rel: "noopener noreferrer", href: link.href, children: [label, " \u00B7 ", link.hostname, " ", _jsx(ExternalLink, { size: 15 })] });
}
function Facts({ details: d }) {
    return _jsxs("div", { className: "grid gap-3", children: [_jsxs("p", { children: [designs[d.design], " \u00B7 ", d.status === 'Archived' ? d.status : statuses[d.status]] }), d.description && _jsx("p", { className: "whitespace-pre-wrap", children: d.description }), _jsx("dl", { children: [['Author', d.author], ['License', d.license], ['Source', d.source && sources[d.source]]]
                    .map(([label, value]) => _jsxs("div", { className: "flex justify-between gap-4 py-1", children: [_jsx("dt", { children: label }), _jsx("dd", { children: value || 'Unspecified' })] }, label)) }), _jsx(ExternalModel, { url: d.modelUrl, label: "Open publication" }), _jsx(ExternalModel, { url: d.originalUrl, label: "Open original" }), !!d.attachmentNames.length && _jsxs("div", { children: [_jsx("h3", { children: "Attachment names" }), d.attachmentNames.map(name => _jsx("p", { children: name }, name))] })] });
}
export function ProjectPanel({ panel, close, saved }) {
    const ref = useRef(null);
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState('');
    useEffect(() => {
        const dialog = ref.current;
        dialog.showModal();
        return () => dialog.close();
    }, []);
    const { action, project } = panel;
    async function submit(data) {
        setBusy(true);
        setError('');
        try {
            if (action === 'archive')
                await request('/' + project.id + '/archive', 'POST');
            else if (project)
                await request('/' + project.id, 'PUT', data);
            else
                await request('', 'POST', data);
            saved();
        }
        catch (e) {
            setError(e instanceof Error && e.name === 'Error' ? e.message : 'Check the catalog before retrying.');
            setBusy(false);
        }
    }
    const titles = { add: 'Add project', edit: 'Edit project', details: project?.details.title, archive: 'Archive project?' };
    return _jsxs("dialog", { ref: ref, "aria-labelledby": "project-title", onCancel: e => { e.preventDefault(); if (!busy)
            close(); }, children: [_jsxs("div", { className: "flex items-center justify-between mb-4", children: [_jsx("h2", { id: "project-title", children: titles[action] }), _jsx(Button, { disabled: busy, onClick: close, "aria-label": "Close", children: _jsx(X, { size: 18 }) })] }), action === 'details' ? _jsx(Facts, { details: project.details }) : action === 'archive' ? _jsxs(_Fragment, { children: [_jsxs("p", { children: ["Move \u201C", project.details.title, "\u201D to the archive? Archived projects are read-only."] }), _jsxs("div", { className: "project-actions", children: [_jsx(Button, { disabled: busy, onClick: close, children: "Cancel" }), _jsx(Button, { className: "save", disabled: busy, onClick: () => submit(), children: "Archive project" })] })] }) : _jsx(ProjectForm, { initial: project?.details, save: submit, close: close, busy: busy }), error && _jsx("p", { role: "alert", children: error })] });
}
