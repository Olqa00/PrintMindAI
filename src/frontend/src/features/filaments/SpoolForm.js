import { jsx as _jsx, jsxs as _jsxs, Fragment as _Fragment } from "react/jsx-runtime";
import { useState } from 'react';
import { Button, Input } from '../../components/ui';
export function SpoolForm({ spool, save, close, busy }) {
    const d = spool?.details;
    const [hex, setHex] = useState(d?.colorHex ?? '');
    const [error, setError] = useState('');
    function submit(e) {
        e.preventDefault();
        const values = new FormData(e.currentTarget);
        const text = (key) => String(values.get(key) ?? '').trim();
        const manufacturer = text('manufacturer'), materialType = text('material'), colorName = text('color');
        const initial = spool?.initialWeightGrams ?? Number(text('initial'));
        const remaining = spool?.remainingWeightGrams ?? (text('remaining') ? Number(text('remaining')) : initial);
        const threshold = text('threshold') ? Number(text('threshold')) : null;
        if (!manufacturer || !materialType || !colorName)
            return setError('Enter the manufacturer, material and color.');
        if (initial <= 0 || remaining < 0 || remaining > initial)
            return setError('Initial weight must be positive. Remaining weight must be between zero and initial weight.');
        if (threshold !== null && (threshold < 0 || threshold > initial))
            return setError('The threshold must be between zero and initial weight.');
        setError('');
        save({
            initialWeightGrams: initial, remainingWeightGrams: remaining,
            details: {
                manufacturer, materialType, colorName, colorHex: hex || null, productLine: text('line') || null,
                storageLocation: text('location') || null, openedAt: text('opened') || null,
                currency: text('currency'), purchasePrice: text('price') ? Number(text('price')) : null,
                lowStockThresholdGrams: threshold,
            },
        });
    }
    return _jsx("form", { onSubmit: submit, children: _jsxs("fieldset", { disabled: busy, className: "spool-fields", children: [_jsx(Input, { required: true, label: "Manufacturer", name: "manufacturer", list: "makers", defaultValue: d?.manufacturer }), _jsx("datalist", { id: "makers", children: ['Bambu Lab', 'eSUN', 'Polymaker', 'Prusament', 'SUNLU', 'Fiberlogy'].map(x => _jsx("option", { children: x }, x)) }), _jsx(Input, { required: true, label: "Material", name: "material", list: "materials", defaultValue: d?.materialType }), _jsx("datalist", { id: "materials", children: ['PLA', 'PETG', 'TPU', 'ABS', 'ASA', 'PA', 'PC', 'PVA'].map(x => _jsx("option", { children: x }, x)) }), _jsx(Input, { label: "Product line (optional)", name: "line", defaultValue: d?.productLine ?? '', placeholder: "e.g. Matte" }), _jsx(Input, { required: true, label: "Color name", name: "color", defaultValue: d?.colorName }), _jsxs("div", { className: "wide flex items-end gap-3", children: [_jsx(Input, { label: "Color HEX (optional)", placeholder: "#RRGGBB", value: hex, pattern: "#[a-fA-F0-9]{6}", onChange: e => setHex(e.target.value) }), _jsx("input", { "aria-label": "Pick color", type: "color", value: /^#[a-f0-9]{6}$/i.test(hex) ? hex : '#44cbb8', onChange: e => setHex(e.target.value) })] }), spool ? _jsxs("p", { className: "wide", children: ["Net stock: ", spool.remainingWeightGrams, " g of ", spool.initialWeightGrams, " g. Weight cannot be changed here."] }) : _jsxs(_Fragment, { children: [_jsx(Input, { label: "Initial net weight (g)", name: "initial", type: "number", step: "any", min: "0", required: true }), _jsx(Input, { label: "Remaining (g)", name: "remaining", type: "number", step: "any", min: "0", placeholder: "Full spool" })] }), _jsx(Input, { label: "Low stock at (g)", name: "threshold", type: "number", step: "any", min: "0", defaultValue: d?.lowStockThresholdGrams ?? '', placeholder: "20% of initial weight" }), _jsx(Input, { label: "Purchase price (optional)", name: "price", type: "number", min: "0", step: "0.01", defaultValue: d?.purchasePrice ?? '' }), _jsxs("label", { children: ["Currency", _jsx("select", { name: "currency", defaultValue: d?.currency ?? 'PLN', children: ['PLN', 'EUR', 'USD'].map(code => _jsx("option", { children: code }, code)) })] }), _jsx(Input, { label: "Opened on (optional)", name: "opened", type: "date", defaultValue: d?.openedAt ?? '' }), _jsx(Input, { label: "Storage location (optional)", name: "location", defaultValue: d?.storageLocation ?? '' }), _jsx("p", { className: "wide", children: "Use filament mass only, excluding the reel. Blank threshold uses 20% of initial weight." }), error && _jsx("p", { className: "wide", role: "alert", children: error }), _jsxs("div", { className: "wide spool-actions", children: [_jsx(Button, { onClick: close, children: "Cancel" }), _jsx(Button, { type: "submit", className: "save", children: busy ? 'Saving…' : 'Save spool' })] })] }) });
}
