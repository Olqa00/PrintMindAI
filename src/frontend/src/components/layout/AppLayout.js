import { jsx as _jsx, jsxs as _jsxs, Fragment as _Fragment } from "react/jsx-runtime";
import { useEffect, useRef } from 'react';
import { Box, Menu, X, Sun, Moon, Monitor, ChevronRight } from 'lucide-react';
import { NavLink, useLocation } from 'react-router';
import { pages } from '../../app/pages';
import { useTheme } from '../../app/theme';
function Navigation({ close }) {
    return _jsx("nav", { "aria-label": "Workspace", children: pages.map(({ path, title, icon: Icon }, index) => _jsxs("div", { className: index === 8 ? 'last-link' : undefined, children: [index === 0 && _jsx("div", { className: "label", children: "Workspace" }), index === 6 && _jsx("div", { className: "label", children: "AI tools" }), _jsxs(NavLink, { end: true, to: path, onClick: close, children: [_jsx(Icon, { size: 19, className: index === 6 || index === 7 ? 'ai' : '' }), title] })] }, path)) });
}
function Brand() {
    return _jsxs("div", { className: "brand", children: [_jsx(Box, { size: 29, strokeWidth: 2.2 }), _jsxs("span", { children: ["PrintMind ", _jsx("b", { children: "AI" })] })] });
}
export function AppLayout({ children, status }) {
    const menu = useRef(null);
    const { light, toggle } = useTheme();
    const { pathname } = useLocation();
    const title = pages.find(page => page.path === pathname)?.title ?? 'Page not found';
    useEffect(() => {
        document.title = title + ' · PrintMind AI';
        document.getElementById('content')?.focus({ preventScroll: true });
        document.documentElement.scrollTop = 0;
    }, [title]);
    return _jsxs(_Fragment, { children: [_jsx("a", { className: "skip", href: "#content", children: "Skip to content" }), _jsxs("aside", { children: [_jsx(Brand, {}), _jsx(Navigation, {})] }), _jsxs("dialog", { "aria-label": "Navigation", ref: menu, children: [_jsxs("div", { className: "flex items-center justify-between", children: [_jsx(Brand, {}), _jsx("button", { "aria-label": "Close menu", onClick: () => menu.current?.close(), children: _jsx(X, {}) })] }), _jsx(Navigation, { close: () => menu.current?.close() })] }), _jsxs("div", { className: "workspace", children: [_jsxs("header", { children: [_jsx("button", { className: "mobile", "aria-label": "Open menu", onClick: () => menu.current?.showModal(), children: _jsx(Menu, {}) }), _jsxs("span", { className: "crumb", children: [_jsx(Monitor, { size: 17 }), " Local workspace ", _jsx(ChevronRight, { size: 15 })] }), _jsx("strong", { children: title }), _jsx("div", { className: "ml-auto", children: status }), _jsx("button", { className: "theme", onClick: toggle, "aria-label": light ? 'Switch to dark mode' : 'Switch to light mode', children: light ? _jsx(Moon, { size: 20 }) : _jsx(Sun, { size: 20 }) })] }), _jsx("main", { id: "content", tabIndex: -1, children: children })] })] });
}
