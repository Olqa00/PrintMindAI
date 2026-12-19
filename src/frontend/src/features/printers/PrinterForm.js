import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import { useState } from 'react';
import { Button, Input } from '../../components/ui';
const axes = ['widthMm', 'depthMm', 'heightMm'];
const labels = ['Width', 'Depth', 'Height'];
export function PrinterForm({ printer, submit, close, busy }) {
    const [profile, setProfile] = useState('manual');
    const [error, setError] = useState('');
    const mini = profile === 'mini';
    function save(event) {
        event.preventDefault();
        const data = new FormData(event.currentTarget);
        const text = (key) => String(data.get(key) ?? '').trim();
        const name = text('name'), manufacturer = text('manufacturer'), model = text('model');
        if (!name || !manufacturer || !model) {
            setError('Enter a name, manufacturer and model.');
            return;
        }
        const [widthMm, depthMm, heightMm] = axes.map(key => Number(text(key)));
        const power = text('power') ? Number(text('power')) : null;
        if ([widthMm, depthMm, heightMm, power].some(n => n !== null && (!Number.isFinite(n) || n <= 0))) {
            setError('Dimensions and any supplied power must be positive.');
            return;
        }
        setError('');
        submit({ name, manufacturer, model, buildVolume: { widthMm, depthMm, heightMm }, defaultPowerWatts: power });
    }
    return _jsx("form", { onSubmit: save, children: _jsxs("fieldset", { disabled: busy, className: "grid gap-4", children: [!printer && _jsxs("label", { className: "grid gap-2", children: ["Starting profile", _jsxs("select", { value: profile, onChange: e => setProfile(e.target.value), children: [_jsx("option", { value: "manual", children: "Enter manually" }), _jsx("option", { value: "mini", children: "Bambu Lab A1 mini" })] })] }), _jsx(Input, { name: "name", label: "Printer name", required: true, defaultValue: printer?.name, placeholder: "e.g. Studio printer" }), _jsxs("div", { className: "grid gap-4", children: [_jsx(Input, { label: "Manufacturer", name: "manufacturer", required: true, defaultValue: mini ? 'Bambu Lab' : printer?.manufacturer }), _jsx(Input, { label: "Model", name: "model", required: true, defaultValue: mini ? 'A1 mini' : printer?.model }), _jsxs("fieldset", { children: [_jsx("legend", { children: "Build volume (mm)" }), _jsx("div", { className: "grid grid-cols-3 gap-3 mt-2", children: axes.map((axis, i) => _jsx(Input, { type: "number", step: "any", min: "0", required: true, name: axis, label: labels[i], defaultValue: mini ? 180 : printer?.buildVolume[axis] }, axis)) })] })] }, profile), _jsx(Input, { name: "power", type: "number", step: "any", min: "0", label: "Average power (W)", defaultValue: printer?.defaultPowerWatts ?? '', "aria-describedby": "power-hint" }), _jsx("p", { id: "power-hint", children: "Optional. Leave blank if unknown." }), error && _jsx("p", { role: "alert", children: error }), _jsxs("div", { className: "actions", children: [_jsx(Button, { onClick: close, children: "Cancel" }), _jsx(Button, { type: "submit", className: "primary", children: busy ? 'Saving…' : 'Save printer' })] })] }) });
}
