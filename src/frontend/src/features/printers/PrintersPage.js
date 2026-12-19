import { jsx as _jsx, jsxs as _jsxs, Fragment as _Fragment } from "react/jsx-runtime";
import { useEffect, useRef, useState } from 'react';
import { Archive, Box, Plus, Printer as PrinterIcon, X, Zap } from 'lucide-react';
import { Button, Card } from '../../components/ui';
import { PageHeader } from '../../components/shared/States';
import { archivePrinter, listPrinters, savePrinter } from './printersApi';
import { PrinterForm } from './PrinterForm';
import './printers.css';
function Facts({ printer }) {
    const { widthMm, depthMm, heightMm } = printer.buildVolume;
    return _jsxs("dl", { children: [_jsxs("dt", { children: [_jsx(Box, { size: 16 }), " Build volume"] }), _jsxs("dd", { children: [widthMm, " \u00D7 ", depthMm, " \u00D7 ", heightMm, " mm"] }), _jsxs("dt", { children: [_jsx(Zap, { size: 16 }), " Average power"] }), _jsx("dd", { children: printer.defaultPowerWatts === null ? 'Not specified' : printer.defaultPowerWatts + ' W' })] });
}
function PrinterPanel({ panel, close, saved }) {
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
                'Could not confirm the change. Check your printer list before retrying.');
            setBusy(false);
        }
    }
    const p = panel.printer;
    const titles = { add: 'Add printer', edit: 'Edit printer', archive: 'Archive printer?', details: 'Printer details' };
    return _jsxs("dialog", { ref: ref, "aria-labelledby": "panel-title", className: "printer-panel", onCancel: event => { event.preventDefault(); if (!busy)
            close(); }, children: [_jsxs("div", { className: "flex items-center justify-between mb-4", children: [_jsx("h2", { id: "panel-title", children: titles[panel.mode] }), _jsx(Button, { "aria-label": "Close", disabled: busy, onClick: close, children: _jsx(X, { size: 20 }) })] }), panel.mode === 'details' ? _jsxs(_Fragment, { children: [_jsx("h3", { children: panel.printer.name }), _jsxs("p", { children: [panel.printer.manufacturer, " \u00B7 ", panel.printer.model] }), _jsx(Facts, { printer: panel.printer }), _jsxs("p", { children: ["Added ", new Date(panel.printer.createdAtUtc).toLocaleDateString('en-GB')] }), panel.printer.archivedAtUtc && _jsxs("p", { children: ["Archived ", new Date(panel.printer.archivedAtUtc).toLocaleDateString('en-GB')] })] }) : panel.mode === 'archive' ? _jsxs(_Fragment, { children: [_jsxs("p", { children: ["Move ", _jsx("strong", { children: panel.printer.name }), " to Archived? Its history will remain available. Archived printers are read-only."] }), _jsxs("div", { className: "actions", children: [_jsx(Button, { disabled: busy, onClick: close, children: "Cancel" }), _jsx(Button, { className: "primary", disabled: busy, onClick: () => run(() => archivePrinter(panel.printer.id)), children: busy ? 'Archiving…' : 'Archive printer' })] })] }) : _jsx(PrinterForm, { printer: p, submit: input => run(() => savePrinter(input, p?.id)), close: close, busy: busy }), error && _jsx("p", { role: "alert", children: error })] });
}
export function PrintersPage() {
    const [archived, setArchived] = useState(false);
    const [version, setVersion] = useState(0);
    const [items, setItems] = useState();
    const [failed, setFailed] = useState(false);
    const [panel, setPanel] = useState();
    const [notice, setNotice] = useState('');
    function refresh(next = archived) {
        setArchived(next);
        setItems(undefined);
        setFailed(false);
        setNotice('');
        setVersion(v => v + 1);
    }
    useEffect(() => {
        let current = true;
        listPrinters(archived).then(data => { if (current)
            setItems(data); })
            .catch(() => { if (current)
            setFailed(true); });
        return () => { current = false; };
    }, [archived, version]);
    return _jsxs("div", { className: "printers", children: [_jsxs("div", { className: "flex flex-wrap gap-4 items-center justify-between", children: [_jsx(PageHeader, { title: "Printers", subtitle: "Manage your printers and build volumes." }), _jsxs(Button, { className: "primary", onClick: () => setPanel({ mode: 'add' }), children: [_jsx(Plus, { size: 18 }), " Add printer"] })] }), _jsxs("div", { className: "printer-tabs", role: "group", "aria-label": "Printer status", children: [_jsx(Button, { "aria-pressed": !archived, onClick: () => refresh(false), children: "Active" }), _jsx(Button, { "aria-pressed": archived, onClick: () => refresh(true), children: "Archived" })] }), notice && _jsx("p", { role: "status", children: notice }), failed ? _jsxs(Card, { className: "placeholder", children: [_jsx("p", { role: "alert", children: "Could not load printers." }), _jsx(Button, { onClick: () => refresh(), children: "Retry" })] })
                : !items ? _jsx("p", { role: "status", children: "Loading printers\u2026" })
                    : !items.length ? _jsxs(Card, { className: "placeholder", children: [_jsx(PrinterIcon, { size: 42 }), _jsx("h2", { children: archived ? 'No archived printers' : 'No printers yet' }), _jsx("p", { children: archived ? 'Archived printers will remain here for reference.' : 'Add a printer manually or start with the Bambu Lab A1 mini profile.' })] }) : _jsx("div", { className: "printer-grid", children: items.map(printer => _jsxs(Card, { children: [_jsx("div", { className: "printer-art", children: _jsx(PrinterIcon, { size: 56, strokeWidth: 1.4 }) }), _jsx("h2", { children: printer.name }), _jsxs("p", { children: [printer.manufacturer, " \u00B7 ", printer.model] }), _jsx(Facts, { printer: printer }), _jsxs("div", { className: "actions", children: [_jsx(Button, { onClick: () => setPanel({ mode: 'details', printer }), children: "View details" }), !printer.isArchived && _jsxs(_Fragment, { children: [_jsx(Button, { onClick: () => setPanel({ mode: 'edit', printer }), children: "Edit" }), _jsx(Button, { "aria-label": 'Archive ' + printer.name, title: "Archive", onClick: () => setPanel({ mode: 'archive', printer }), children: _jsx(Archive, { size: 18 }) })] })] })] }, printer.id)) }), panel && _jsx(PrinterPanel, { panel: panel, close: () => setPanel(undefined), saved: () => {
                    refresh(false);
                    setNotice(panel.mode === 'archive' ? 'Printer archived.' : 'Printer saved.');
                    setPanel(undefined);
                } })] });
}
