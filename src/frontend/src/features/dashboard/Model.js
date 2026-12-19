import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
// Stack a series of fluted perimeters to illustrate a twisted vase on a build plate.
function perimeter(t) {
    const radius = 45 + 26 * Math.sin(t * Math.PI) ** 2 + 9 * t;
    return Array.from({ length: 192 }, (_, i) => {
        const angle = i * Math.PI / 96;
        const r = radius * (1 + .095 * Math.cos(12 * angle - 12 * t));
        return [(205 + r * Math.cos(angle)).toFixed(1), (174 - 136 * t + .31 * r * Math.sin(angle)).toFixed(1)].join(',');
    }).join(' ');
}
const layers = Array.from({ length: 85 }, (_, i) => perimeter(i / 84));
export function Model() {
    return _jsxs("svg", { className: "model", viewBox: "0 0 400 240", "aria-hidden": "true", children: [_jsxs("defs", { children: [_jsxs("linearGradient", { id: "filament", children: [_jsx("stop", { stopColor: "#0d726f" }), _jsx("stop", { offset: ".25", stopColor: "#53f9da" }), _jsx("stop", { offset: ".55", stopColor: "#1cbaa9" }), _jsx("stop", { offset: "1", stopColor: "#064450" })] }), _jsx("pattern", { id: "grid", width: "22", height: "22", patternUnits: "userSpaceOnUse", patternTransform: "matrix(1 .4 -1 .4 0 0)", children: _jsx("path", { d: "M22 0H0V22", stroke: "#52dbcd", fill: "none", strokeOpacity: ".36" }) })] }), _jsx("path", { d: "M65 177L205 121L345 177V185L205 241L65 185Z", fill: "#0b363f", stroke: "#297276" }), _jsx("path", { d: "M65 177L205 121L345 177L205 233Z", fill: "url(#grid)", stroke: "#5dd8c6" }), _jsx("path", { d: "M65 169V71L205 15L345 71V169M65 71L205 127L345 71M205 127V225", stroke: "#6feadb", strokeDasharray: "3 6", opacity: ".34", fill: "none" }), layers.map((points, i) => _jsx("polygon", { points: points, fill: i === 84 ? '#08565b' : 'url(#filament)', stroke: i === 84 ? '#9dffea' : '#9dffea99', strokeWidth: i === 84 ? 3 : .65 }, i))] });
}
