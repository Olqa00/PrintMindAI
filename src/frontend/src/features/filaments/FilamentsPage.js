import { jsx as _jsx, jsxs as _jsxs, Fragment as _Fragment } from "react/jsx-runtime";
import { useEffect, useRef, useState } from 'react';
import { Disc3, Plus, X } from 'lucide-react';
import { Button, Card } from '../../components/ui';
import { PageHeader } from '../../components/shared/States';
import { archiveSpool, listSpools, saveSpool } from './filamentsApi';
import { InventoryList } from './InventoryList';
import { SpoolFacts } from './SpoolCard';
import { SpoolForm } from './SpoolForm';
import './filaments.css';
function SpoolPanel({ panel, close, saved }) {
    const ref = useRef(null);
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState('');
    useEffect(() => {
        const dialog = ref.current;
        dialog.showModal();
        return () => dialog.close();
    }, []);
    async function run(action) {
        setBusy(true);
        setError('');
        try {
            await action();
            saved();
        }
        catch (e) {
            setError(e instanceof Error && e.name === 'Error' ? e.message :
                'Could not confirm the change. Check your inventory before retrying.');
            setBusy(false);
        }
    }
    const titles = { add: 'Add spool', edit: 'Edit spool', archive: 'Archive spool?', details: 'Spool details' };
    return _jsxs("dialog", { ref: ref, className: "spool-panel", "aria-labelledby": "spool-title", onCancel: event => { event.preventDefault(); if (!busy)
            close(); }, children: [_jsxs("div", { className: "flex items-center justify-between mb-4", children: [_jsx("h2", { id: "spool-title", children: titles[panel.action] }), _jsx(Button, { "aria-label": "Close", disabled: busy, onClick: close, children: _jsx(X, { size: 20 }) })] }), panel.spool && _jsxs("h3", { className: "mb-3", children: [panel.spool.details.manufacturer, " \u00B7 ", panel.spool.details.materialType, " ", panel.spool.details.productLine, " \u00B7 ", panel.spool.details.colorName] }), panel.action === 'details' ? _jsx(SpoolFacts, { spool: panel.spool }) :
                panel.action === 'archive' ? _jsxs(_Fragment, { children: [_jsxs("p", { children: ["Remove spool #", panel.spool.id.slice(0, 8), " from active inventory? Its ", panel.spool.remainingWeightGrams, " g will be excluded from active totals. Archived spools are read-only."] }), _jsxs("div", { className: "spool-actions", children: [_jsx(Button, { disabled: busy, onClick: close, children: "Cancel" }), _jsx(Button, { className: "save", disabled: busy, onClick: () => run(() => archiveSpool(panel.spool.id)), children: "Archive spool" })] })] }) : _jsx(SpoolForm, { spool: panel.spool, save: input => run(() => saveSpool(input, panel.spool?.id)), close: close, busy: busy }), error && _jsx("p", { role: "alert", children: error })] });
}
export function FilamentsPage() {
    const [panel, setPanel] = useState();
    const [archived, setArchived] = useState(false);
    const [version, setVersion] = useState(0);
    const [data, setData] = useState();
    const [failed, setFailed] = useState(false);
    const [notice, setNotice] = useState('');
    function refresh(next) {
        setData(undefined);
        setFailed(false);
        setNotice('');
        setArchived(next);
        setVersion(v => v + 1);
    }
    useEffect(() => {
        let current = true;
        listSpools(archived).then(result => { if (current)
            setData(result); })
            .catch(() => { if (current)
            setFailed(true); });
        return () => { current = false; };
    }, [archived, version]);
    return _jsxs("div", { className: "inventory", children: [_jsxs("div", { className: "flex flex-wrap gap-4 items-center justify-between", children: [_jsx(PageHeader, { title: "Filaments", subtitle: "Track individual spools and remaining filament." }), _jsxs(Button, { className: "save", onClick: () => setPanel({ action: 'add' }), children: [_jsx(Plus, { size: 17 }), "Add spool"] })] }), _jsxs("div", { className: "flex gap-2 my-5", role: "group", "aria-label": "Inventory status", children: [_jsx(Button, { "aria-pressed": !archived, onClick: () => refresh(false), children: "Active" }), _jsx(Button, { "aria-pressed": archived, onClick: () => refresh(true), children: "Archived" })] }), notice && _jsx("p", { role: "status", children: notice }), failed ? _jsxs(Card, { className: "placeholder", children: [_jsx("p", { role: "alert", children: "Could not load inventory." }), _jsx(Button, { onClick: () => refresh(archived), children: "Retry" })] })
                : !data ? _jsx("p", { role: "status", children: "Loading inventory\u2026" })
                    : !data.items.length ? _jsxs(Card, { className: "placeholder", children: [_jsx(Disc3, { size: 42 }), _jsx("h2", { children: archived ? 'No archived spools' : 'No spools yet' }), _jsx("p", { children: archived ? 'Archived spools will appear here.' : 'Add a full or partially used spool to start tracking stock.' })] }) : _jsx(InventoryList, { data: data, archived: archived, open: (action, spool) => setPanel({ action, spool }) }), panel && _jsx(SpoolPanel, { panel: panel, close: () => setPanel(undefined), saved: () => {
                    refresh(false);
                    setNotice(panel.action === 'archive' ? 'Spool archived.' : 'Spool saved.');
                    setPanel(undefined);
                } })] });
}
