import { jsx as _jsx } from "react/jsx-runtime";
import { useEffect, useState } from 'react';
import { BrowserRouter } from 'react-router';
import { WorkspaceRoutes } from './app/router';
import { AppLayout } from './components/layout/AppLayout';
import { ErrorState, LoadingState } from './components/shared/States';
import { checkApi } from './api/healthApi';
function ApiStatus() {
    const [connected, setConnected] = useState();
    const [attempt, setAttempt] = useState(0);
    useEffect(() => {
        let current = true;
        const refresh = () => checkApi().then(ok => { if (current)
            setConnected(ok); });
        void refresh();
        const timer = setInterval(refresh, 30000);
        return () => { current = false; clearInterval(timer); };
    }, [attempt]);
    if (connected === undefined)
        return _jsx(LoadingState, {});
    if (!connected)
        return _jsx(ErrorState, { retry: () => {
                setConnected(undefined);
                setAttempt(a => a + 1);
            } });
    return _jsx("span", { role: "status", className: "status", title: "API connected", children: "API connected" });
}
export function App() {
    return _jsx(BrowserRouter, { children: _jsx(AppLayout, { status: _jsx(ApiStatus, {}), children: _jsx(WorkspaceRoutes, {}) }) });
}
