import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import { useState } from 'react';
import { Button } from '../../components/ui';
import { designs, sources, statuses } from './projectsApi';
export function options(values) {
    return Object.entries(values).map(([key, text]) => _jsx("option", { value: key, children: text }, key));
}
export function ProjectForm({ initial, save, busy, close }) {
    const [design, setDesign] = useState(initial?.design ?? 'MyDesign');
    function submit(event) {
        event.preventDefault();
        const form = new FormData(event.currentTarget);
        const text = (key) => String(form.get(key) ?? '').trim();
        save({
            title: text('title'), design, status: text('status'),
            description: text('description') || null, license: text('license') || null,
            author: text('author') || null, source: (text('source') || null),
            modelUrl: text('modelUrl') || null, originalUrl: text('originalUrl') || null,
            attachmentNames: text('files').split('\n').map(n => n.trim()).filter(Boolean),
        });
    }
    return _jsxs("form", { onSubmit: submit, children: [_jsxs("fieldset", { disabled: busy, children: [_jsxs("label", { className: "wide", children: ["Title", _jsx("input", { name: "title", required: true, maxLength: 160, defaultValue: initial?.title })] }), _jsxs("label", { children: ["Status", _jsx("select", { name: "status", defaultValue: initial?.status, children: options(statuses) })] }), _jsxs("label", { children: ["Design", _jsx("select", { name: "design", value: design, onChange: e => setDesign(e.target.value), children: options(designs) })] }), _jsxs("label", { className: "wide", children: ["Description", _jsx("textarea", { name: "description", rows: 3, maxLength: 4000, defaultValue: initial?.description ?? '' })] }), _jsxs("label", { children: ["Author", _jsx("input", { name: "author", maxLength: 160, defaultValue: initial?.author ?? '' })] }), _jsxs("label", { children: ["License", _jsx("input", { name: "license", maxLength: 200, defaultValue: initial?.license ?? '' })] }), _jsxs("label", { className: "wide", children: ["Source", _jsxs("select", { name: "source", defaultValue: initial?.modelUrl ? '' : initial?.source ?? '', children: [_jsx("option", { value: "", children: "Detect from link" }), options(sources)] })] }), _jsxs("label", { className: "wide", children: ["Model URL", _jsx("input", { type: "url", name: "modelUrl", placeholder: "https://", maxLength: 2048, defaultValue: initial?.modelUrl ?? '' })] }), design === 'Remix' && _jsxs("label", { className: "wide", children: ["Original model URL", _jsx("input", { type: "url", name: "originalUrl", placeholder: "https://", maxLength: 2048, defaultValue: initial?.originalUrl ?? '' })] }), _jsxs("label", { className: "wide", children: ["Attachment names", _jsx("textarea", { name: "files", placeholder: "One filename per line", defaultValue: initial?.attachmentNames.join('\n') })] }), _jsx("small", { className: "wide", children: "Up to 20 names only. No files are uploaded or downloaded." })] }), _jsxs("div", { className: "project-actions", children: [_jsx(Button, { type: "button", disabled: busy, onClick: close, children: "Cancel" }), _jsx(Button, { type: "submit", disabled: busy, className: "save", children: "Save project" })] })] });
}
