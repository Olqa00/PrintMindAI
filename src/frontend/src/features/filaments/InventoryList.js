import { jsxs as _jsxs, jsx as _jsx, Fragment as _Fragment } from "react/jsx-runtime";
import { useState } from 'react';
import { Button, Card } from '../../components/ui';
import { SpoolCard, stockLabels } from './SpoolCard';
export function InventoryList({ data, archived, open }) {
    const [query, setQuery] = useState('');
    const [material, setMaterial] = useState('');
    const [stock, setStock] = useState('');
    const materials = [...new Set(data.items.map(s => s.details.materialType.toUpperCase()))].sort();
    const terms = query.toLowerCase().trim().split(/\s+/);
    const visible = data.items.filter(s => {
        const d = s.details;
        const text = [d.manufacturer, d.materialType, d.productLine, d.colorName, d.storageLocation,
            d.colorHex, '#' + s.id].join(' ').toLowerCase();
        return (!stock || s.stock === stock) && (!material || d.materialType.toUpperCase() === material)
            && terms.every(term => text.includes(term));
    });
    return _jsxs(_Fragment, { children: [_jsxs("section", { className: "totals", "aria-label": "Inventory totals", children: [_jsxs(Card, { children: [_jsxs("p", { children: [archived ? 'Archived' : 'Active', " spools"] }), _jsx("strong", { children: data.items.length })] }), _jsxs(Card, { children: [_jsx("p", { children: "Remaining" }), _jsxs("strong", { children: [data.remainingGrams, " g"] })] }), _jsxs(Card, { children: [_jsx("p", { children: "Low stock" }), _jsx("strong", { children: data.lowCount })] }), _jsxs(Card, { children: [_jsx("p", { children: "Empty" }), _jsx("strong", { children: data.emptyCount })] })] }), _jsxs("div", { className: "filters", children: [_jsx("input", { type: "search", "aria-label": "Search spools", placeholder: "Search spools, colors or locations", value: query, onChange: event => setQuery(event.target.value) }), _jsxs("select", { "aria-label": "Filter by material", value: material, onChange: event => setMaterial(event.target.value), children: [_jsx("option", { value: "", children: "All materials" }), materials.map(name => _jsx("option", { children: name }, name))] }), _jsxs("select", { "aria-label": "Filter by stock", value: stock, onChange: event => setStock(event.target.value), children: [_jsx("option", { value: "", children: "All stock levels" }), Object.entries(stockLabels).map(([key, label]) => _jsx("option", { value: key, children: label }, key))] })] }), _jsxs("p", { className: "mb-3 text-sm", role: "status", children: ["Showing ", visible.length, " of ", data.items.length, " spools"] }), !visible.length ? _jsxs(Card, { className: "placeholder", children: [_jsx("h2", { children: "No matching spools" }), _jsx(Button, { onClick: () => { setStock(''); setMaterial(''); setQuery(''); }, children: "Clear filters" })] })
                : _jsx("div", { className: "spool-grid", children: visible.map(spool => _jsx(SpoolCard, { spool: spool, open: action => open(action, spool) }, spool.id)) })] });
}
