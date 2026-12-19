import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import { FolderOpen, RefreshCw } from 'lucide-react';
import { Button } from '../ui';
export function LoadingState() {
    return _jsx("span", { role: "status", className: "status", title: "Checking API", children: "Checking API\u2026" });
}
export function ErrorState({ retry }) {
    return _jsxs("div", { className: "status offline", role: "status", title: "API unavailable", children: ["API unavailable", _jsx(Button, { "aria-label": "Retry API connection", onClick: retry, children: _jsx(RefreshCw, { size: 16 }) })] });
}
export function EmptyState({ title, message }) {
    return _jsxs("div", { className: "empty", children: [_jsx(FolderOpen, { size: 32 }), _jsx("h3", { children: title }), _jsx("p", { children: message })] });
}
export function PageHeader({ title, subtitle }) {
    return _jsxs("div", { className: "page-title", children: [_jsx("h1", { children: title }), _jsx("p", { children: subtitle })] });
}
