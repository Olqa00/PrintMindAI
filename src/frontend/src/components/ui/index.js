import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import { useId } from 'react';
export function Button(props) {
    return _jsx("button", { type: "button", "data-slot": "button", ...props });
}
export function Card(props) {
    return _jsx("section", { ...props, "data-slot": "card", className: 'card ' + (props.className ?? '') });
}
export function Badge({ children }) {
    return _jsx("span", { "data-slot": "badge", className: "badge", children: children });
}
export function Input({ label, ...props }) {
    const id = useId();
    return _jsxs("label", { className: "grid gap-2", htmlFor: props.id ?? id, children: [label, _jsx("input", { ...props, id: props.id ?? id, "data-slot": "input" })] });
}
